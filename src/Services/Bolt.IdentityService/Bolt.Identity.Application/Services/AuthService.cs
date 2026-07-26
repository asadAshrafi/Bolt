using Bolt.Identity.Application.Common;
using Bolt.Identity.Application.DTOs;
using Bolt.Identity.Application.Email;
using Bolt.Identity.Application.Interfaces;
using Bolt.Identity.Application.Security;
using Bolt.Identity.Domain.Entities;
using System.Net;

namespace Bolt.Identity.Application.Services
{
    public class AuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IRefreshTokenRepository _refreshTokenRepository;
        private readonly IEmailVerificationTokenRepository _verificationTokenRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPasswordHasher _passwordHasher;
        private readonly ITokenService _tokenService;
        private readonly IEmailSender _emailSender;

        private const int MaxActiveSessionsPerUser = 5;
        private const int StaleTokenRetentionDays = 30;
        private const int EmailVerificationTokenExpiryHours = 24;

        public AuthService(
            IUserRepository userRepository,
            IRefreshTokenRepository refreshTokenRepository,
            IEmailVerificationTokenRepository verificationTokenRepository,
            IUnitOfWork unitOfWork,
            IPasswordHasher passwordHasher,
            ITokenService tokenService,
            IEmailSender emailSender)
        {
            _userRepository = userRepository;
            _refreshTokenRepository = refreshTokenRepository;
            _verificationTokenRepository = verificationTokenRepository;
            _unitOfWork = unitOfWork;
            _passwordHasher = passwordHasher;
            _tokenService = tokenService;
            _emailSender = emailSender;
        }

        // ---------------------------------------------------------------
        // REGISTER
        // ---------------------------------------------------------------
        public async Task RegisterAsync(RegisterRequestDto request)
        {
            var normalizedEmail = request.Email.Trim().ToLowerInvariant();

            var existingUser = await _userRepository.GetByEmailAsync(normalizedEmail);
            if (existingUser != null)
                throw new ApiException(ErrorCodes.EmailAlreadyExists, (int)HttpStatusCode.Conflict);

            var user = new User
            {
                Email = normalizedEmail,
                PasswordHash = _passwordHasher.Hash(request.Password),
                FirstName = request.FirstName.Trim(),
                LastName = request.LastName.Trim(),
                IsEmailVerified = false
            };

            await _userRepository.AddAsync(user);

            var rawToken = _tokenService.GenerateRawRefreshToken();
            var verificationToken = new EmailVerificationToken
            {
                UserId = user.Id,
                User = user,
                TokenHash = _tokenService.HashToken(rawToken),
                ExpiresAt = DateTime.UtcNow.AddHours(EmailVerificationTokenExpiryHours)
            };

            await _verificationTokenRepository.AddAsync(verificationToken);

            await _unitOfWork.SaveChangesAsync();

            var verificationLink = $"https://localhost:4200/verify-email?token={rawToken}";
            await _emailSender.SendEmailVerificationAsync(user.Email, verificationLink);
        }

        // ---------------------------------------------------------------
        // VERIFY EMAIL
        // ---------------------------------------------------------------
        public async Task VerifyEmailAsync(string rawToken)
        {
            var tokenHash = _tokenService.HashToken(rawToken);

            var verificationToken = await _verificationTokenRepository.GetByTokenHashAsync(tokenHash);

            if (verificationToken == null || !verificationToken.IsValid)
                throw new ApiException(ErrorCodes.InvalidOrExpiredVerificationLink, (int)HttpStatusCode.BadRequest);


            verificationToken.UsedAt = DateTime.UtcNow;
            verificationToken.User.IsEmailVerified = true;

            await _unitOfWork.SaveChangesAsync();
        }

        // ---------------------------------------------------------------
        // LOGIN
        // ---------------------------------------------------------------
        public async Task<AuthResultDto> LoginAsync(LoginRequestDto request)
        {
            var normalizedEmail = request.Email.Trim().ToLowerInvariant();

            var user = await _userRepository.GetByEmailAsync(normalizedEmail);

            if (user == null || user.PasswordHash == null)
                throw new ApiException(ErrorCodes.InvalidCredentials, (int)HttpStatusCode.Unauthorized);



            if (user.LockedOutUntil.HasValue && user.LockedOutUntil > DateTime.UtcNow)
                throw new ApiException(ErrorCodes.AccountLockedOut, (int)HttpStatusCode.Locked);


            var isValid = _passwordHasher.Verify(user.PasswordHash, request.Password, out var needsRehash);

            if (!isValid)
            {
                user.FailedLoginAttempts++;
                if (user.FailedLoginAttempts >= 5)
                {
                    user.LockedOutUntil = DateTime.UtcNow.AddMinutes(15);
                }
                await _unitOfWork.SaveChangesAsync();
                throw new ApiException(ErrorCodes.InvalidCredentials, (int)HttpStatusCode.Unauthorized);

            }

            if (!user.IsEmailVerified)
                throw new ApiException(ErrorCodes.EmailNotVerified, (int)HttpStatusCode.Forbidden);


            user.FailedLoginAttempts = 0;
            user.LockedOutUntil = null;

            if (needsRehash)
                user.PasswordHash = _passwordHasher.Hash(request.Password);

            await EnforceSessionCapAsync(user.Id);
            await CleanupStaleTokensAsync(user.Id);

            var (result, _) = await IssueTokensAsync(user, request.DeviceInfo, request.IpAddress);

            await _unitOfWork.SaveChangesAsync();

            return result;
        }

        // ---------------------------------------------------------------
        // REFRESH TOKEN (rotation + theft detection)
        // ---------------------------------------------------------------
        public async Task<AuthResultDto> RefreshTokenAsync(RefreshTokenRequestDto request)
        {
            var tokenHash = _tokenService.HashToken(request.RefreshToken);

            var existingToken = await _refreshTokenRepository.GetByTokenHashAsync(tokenHash);

            if (existingToken == null)
                throw new ApiException(ErrorCodes.InvalidRefreshToken, (int)HttpStatusCode.Unauthorized);


            if (!existingToken.IsActive)
            {
                await RevokeAllActiveTokensAsync(existingToken.UserId);
                await _unitOfWork.SaveChangesAsync();
                throw new ApiException(ErrorCodes.RefreshTokenReuseDetected, (int)HttpStatusCode.Unauthorized);
            }

            existingToken.RevokedAt = DateTime.UtcNow;

            existingToken.RevokedAt = DateTime.UtcNow;

            var (result, newTokenEntity) = await IssueTokensAsync(existingToken.User, request.DeviceInfo, request.IpAddress);

            existingToken.ReplacedByTokenId = newTokenEntity.Id;

            await _unitOfWork.SaveChangesAsync();

            return result;
        }

        public async Task<UserProfileDto> GetCurrentUserAsync(Guid userId)
        {
            var user = await _userRepository.GetByIdAsync(userId);

            if (user == null)
                throw new ApiException(ErrorCodes.InvalidCredentials, (int)HttpStatusCode.Unauthorized);

            return new UserProfileDto
            {
                Id = user.Id,
                Email = user.Email,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Role = user.Role.ToString(),
                IsEmailVerified = user.IsEmailVerified
            };
        }

        // ---------------------------------------------------------------
        // LOGOUT
        // ---------------------------------------------------------------
        public async Task LogoutAsync(string rawRefreshToken)
        {
            var tokenHash = _tokenService.HashToken(rawRefreshToken);

            var token = await _refreshTokenRepository.GetByTokenHashAsync(tokenHash);

            if (token != null && token.IsActive)
            {
                token.RevokedAt = DateTime.UtcNow;
                await _unitOfWork.SaveChangesAsync();
            }
        }

        // ---------------------------------------------------------------
        // Private helpers
        // ---------------------------------------------------------------
        private async Task<(AuthResultDto Result, RefreshToken Entity)> IssueTokensAsync(
    User user, string? deviceInfo, string? ipAddress)
        {
            var accessToken = _tokenService.GenerateAccessToken(user);
            var rawRefreshToken = _tokenService.GenerateRawRefreshToken();

            var refreshToken = new RefreshToken
            {
                UserId = user.Id,
                TokenHash = _tokenService.HashToken(rawRefreshToken),
                ExpiresAt = DateTime.UtcNow.AddDays(30),
                DeviceInfo = deviceInfo,
                IpAddress = ipAddress
            };

            await _refreshTokenRepository.AddAsync(refreshToken);

            var result = new AuthResultDto
            {
                AccessToken = accessToken,
                RefreshToken = rawRefreshToken,
                AccessTokenExpiresAt = _tokenService.GetAccessTokenExpiry()
            };

            return (result, refreshToken);
        }

        private async Task EnforceSessionCapAsync(Guid userId)
        {
            var activeTokens = await _refreshTokenRepository.GetActiveTokensForUserAsync(userId);

            if (activeTokens.Count >= MaxActiveSessionsPerUser)
            {
                var excessCount = activeTokens.Count - MaxActiveSessionsPerUser + 1;
                foreach (var token in activeTokens.Take(excessCount))
                {
                    token.RevokedAt = DateTime.UtcNow;
                }
            }
        }

        private async Task RevokeAllActiveTokensAsync(Guid userId)
        {
            var activeTokens = await _refreshTokenRepository.GetActiveTokensForUserAsync(userId);
            foreach (var token in activeTokens)
            {
                token.RevokedAt = DateTime.UtcNow;
            }
        }

        private async Task CleanupStaleTokensAsync(Guid userId)
        {
            var cutoff = DateTime.UtcNow.AddDays(-StaleTokenRetentionDays);
            var staleTokens = await _refreshTokenRepository.GetStaleTokensForUserAsync(userId, cutoff);

            if (staleTokens.Count > 0)
            {
                _refreshTokenRepository.RemoveRange(staleTokens);
            }
        }
    }
}

using Bolt.Identity.Application.Common;
using Bolt.Identity.Application.DTOs;
using Bolt.Identity.Application.Interfaces;
using Bolt.Identity.Domain.Constants;
using Bolt.Identity.Domain.Entities;
using System.Net;

namespace Bolt.Identity.Application.Services
{
    public class AuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordService _passwordService;
        private readonly IJwtService _jwtService;

        public AuthService(
            IUserRepository userRepository,
            IPasswordService passwordService,
            IJwtService jwtService)
        {
            _userRepository = userRepository;
            _passwordService = passwordService;
            _jwtService = jwtService;
        }

        public async Task<string> RegisterAsync(RegisterDto dto)
        {
            dto.Email = dto.Email.Trim().ToLower();

            if (await _userRepository.ExistsAsync(dto.Email))
                throw new ApiException(
                message: "User already exists",
                errorCode: ErrorCodes.UserAlreadyExists,
                errors: null
            );

            var hash = _passwordService.Hash(dto.Password);

            var user = new User(dto.Email, hash, Roles.Customer);

            await _userRepository.AddAsync(user);

            return _jwtService.GenerateToken(
                user.Id,
                user.Email,
                user.Role
            );
        }

        public async Task<string> LoginAsync(LoginDto dto)
        {
            dto.Email = dto.Email.Trim().ToLower();

            var user = await _userRepository.GetByEmailAsync(dto.Email);

            if (user == null)
                throw new ApiException(
                message: "User not found",
                statusCode: (int)HttpStatusCode.NotFound,
                errorCode: ErrorCodes.UserNotFound,
                errors: null
            );

            var valid = _passwordService.Verify(user.PasswordHash, dto.Password);

            if (!valid)
                throw new ApiException(
                message: "Invalid Password",
                statusCode: (int)HttpStatusCode.NotFound,
                errorCode: ErrorCodes.InvalidPassword,
                errors: null
            );

            return _jwtService.GenerateToken(
                user.Id,
                user.Email,
                user.Role
            );
        }
    }
}

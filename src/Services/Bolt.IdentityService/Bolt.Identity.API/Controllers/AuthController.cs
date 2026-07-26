using Bolt.Identity.API.Common;
using Bolt.Identity.Application.DTOs;
using Bolt.Identity.Application.Services;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Bolt.Identity.API.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _authService;
        private readonly IValidator<RegisterRequestDto> _registerValidator;
        private readonly IValidator<LoginRequestDto> _loginValidator;

        private const string RefreshTokenCookieName = "refreshToken";
        private const string RefreshTokenCookiePath = "/api/auth";

        public AuthController(
            AuthService authService,
            IValidator<RegisterRequestDto> registerValidator,
            IValidator<LoginRequestDto> loginValidator)
        {
            _authService = authService;
            _registerValidator = registerValidator;
            _loginValidator = loginValidator;
        }

        [HttpPost("register")]
        public async Task<ActionResult<ApiResponse<object>>> Register([FromBody] RegisterRequestDto request)
        {
            await _registerValidator.ValidateAndThrowAsync(request);

            await _authService.RegisterAsync(request);
            return Ok(ApiResponse<object>.SuccessResponse(
                new { }, "Registration successful. Please check your email to verify your account."));
        }

        [HttpGet("verify-email")]
        public async Task<ActionResult<ApiResponse<object>>> VerifyEmail([FromQuery] string token)
        {
            await _authService.VerifyEmailAsync(token);
            return Ok(ApiResponse<object>.SuccessResponse(new { }, "Email verified successfully."));
        }

        [HttpPost("login")]
        public async Task<ActionResult<ApiResponse<LoginResponseDto>>> Login([FromBody] LoginRequestDto request)
        {
            await _loginValidator.ValidateAndThrowAsync(request);

            request.DeviceInfo = Request.Headers.UserAgent.ToString();
            request.IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString();

            var result = await _authService.LoginAsync(request);

            SetRefreshTokenCookie(result.RefreshToken);

            var response = new LoginResponseDto
            {
                AccessToken = result.AccessToken,
                AccessTokenExpiresAt = result.AccessTokenExpiresAt
            };

            return Ok(ApiResponse<LoginResponseDto>.SuccessResponse(response, "Login successful."));
        }

        [HttpPost("refresh")]
        public async Task<ActionResult<ApiResponse<LoginResponseDto>>> Refresh()
        {
            var rawRefreshToken = Request.Cookies[RefreshTokenCookieName];

            if (string.IsNullOrEmpty(rawRefreshToken))
                return Unauthorized(ApiResponse<object>.FailureResponse("No refresh token provided.", statusCode: 401));

            var request = new RefreshTokenRequestDto
            {
                RefreshToken = rawRefreshToken,
                DeviceInfo = Request.Headers.UserAgent.ToString(),
                IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString()
            };

            var result = await _authService.RefreshTokenAsync(request);

            SetRefreshTokenCookie(result.RefreshToken);

            var response = new LoginResponseDto
            {
                AccessToken = result.AccessToken,
                AccessTokenExpiresAt = result.AccessTokenExpiresAt
            };

            return Ok(ApiResponse<LoginResponseDto>.SuccessResponse(response, "Token refreshed."));
        }

        [HttpPost("logout")]
        public async Task<ActionResult<ApiResponse<object>>> Logout()
        {
            var rawRefreshToken = Request.Cookies[RefreshTokenCookieName];

            if (!string.IsNullOrEmpty(rawRefreshToken))
            {
                await _authService.LogoutAsync(rawRefreshToken);
            }

            Response.Cookies.Delete(RefreshTokenCookieName, new CookieOptions { Path = RefreshTokenCookiePath });

            return Ok(ApiResponse<object>.SuccessResponse(new { }, "Logged out successfully."));
        }

        [HttpGet("me")]
        [Authorize]
        public async Task<ActionResult<ApiResponse<UserProfileDto>>> GetCurrentUser()
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);

            if (userIdClaim == null || !Guid.TryParse(userIdClaim, out var userId))
                return Unauthorized(ApiResponse<object>.FailureResponse("Invalid or missing token.", statusCode: 401));

            var profile = await _authService.GetCurrentUserAsync(userId);

            return Ok(ApiResponse<UserProfileDto>.SuccessResponse(profile, "User profile retrieved."));
        }

        private void SetRefreshTokenCookie(string rawRefreshToken)
        {
            Response.Cookies.Append(RefreshTokenCookieName, rawRefreshToken, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Lax,
                Path = RefreshTokenCookiePath,
                Expires = DateTimeOffset.UtcNow.AddDays(30)
            });
        }
    }
}
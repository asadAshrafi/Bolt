using Bolt.Identity.API.Common;
using Bolt.Identity.Application.DTOs;
using Bolt.Identity.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Bolt.Identity.API.Controllers
{
    [ApiController]
    [Route("auth")]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _authService;

        public AuthController(AuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            var token = await _authService.RegisterAsync(dto);
            return Ok(ApiResponse<string>.SuccessResponse(token));
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var token = await _authService.LoginAsync(dto);
            return Ok(ApiResponse<string>.SuccessResponse(token));
        }
    }
}

using Microsoft.AspNetCore.Mvc;
using Capstone_dotnet.Services;
using Capstone_dotnet.DTOs;
using Capstone_dotnet.Models;

namespace Capstone_dotnet.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> RegisterUser([FromBody] RegisterUserDto registerDto)
        {
            var traceId = Guid.NewGuid().ToString();
            
            try
            {
                var result = await _authService.RegisterUserAsync(registerDto, "User");
                var response = new ApiResponse<AuthResponseDto>(traceId, result);
                return Ok(response);
            }
            catch (Exception ex)
            {
                var errorResponse = new ApiResponse<string>(traceId, ex.Message);
                return BadRequest(errorResponse);
            }
        }

        [HttpPost("admin/register")]
        public async Task<IActionResult> RegisterAdmin([FromBody] RegisterUserDto registerDto)
        {
            var traceId = Guid.NewGuid().ToString();
            
            try
            {
                var result = await _authService.RegisterUserAsync(registerDto, "Admin");
                var response = new ApiResponse<AuthResponseDto>(traceId, result);
                return Ok(response);
            }
            catch (Exception ex)
            {
                var errorResponse = new ApiResponse<string>(traceId, ex.Message);
                return BadRequest(errorResponse);
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
        {
            var traceId = Guid.NewGuid().ToString();
            
            try
            {
                var result = await _authService.LoginAsync(loginDto);
                var response = new ApiResponse<AuthResponseDto>(traceId, result);
                return Ok(response);
            }
            catch (Exception ex)
            {
                var errorResponse = new ApiResponse<string>(traceId, ex.Message);
                return Unauthorized(errorResponse);
            }
        }
    }
}

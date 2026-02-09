using Microsoft.AspNetCore.Mvc;
using Capstone_dotnet.Services;
using Capstone_dotnet.DTOs;
using Capstone_dotnet.Models;
using Capstone_dotnet.Logging;

namespace Capstone_dotnet.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly ILoggerService _logger;

        public AuthController(IAuthService authService, ILoggerService logger)
        {
            _authService = authService;
            _logger = logger;
        }

        [HttpPost("register")]
        public async Task<IActionResult> RegisterUser([FromBody] RegisterUserDto registerDto)
        {
            var traceId = Guid.NewGuid().ToString();
            
            _logger.LogInformation("User registration started", new { Email = registerDto.Email, UserType = "User" });
            
            try
            {
                var result = await _authService.RegisterUserAsync(registerDto, "User");
                
                _logger.LogInformation("User registration successful", new { 
                    Email = registerDto.Email, 
                    UserType = "User" 
                });
                
                var response = new ApiResponse<AuthResponseDto>(traceId, result);
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "User registration failed", new { Email = registerDto.Email });
                
                var errorResponse = new ApiResponse<string>(traceId, ex.Message);
                return BadRequest(errorResponse);
            }
        }

        [HttpPost("admin/register")]
        public async Task<IActionResult> RegisterAdmin([FromBody] RegisterUserDto registerDto)
        {
            var traceId = Guid.NewGuid().ToString();
            
            _logger.LogInformation("Admin registration started", new { Email = registerDto.Email, UserType = "Admin" });
            
            try
            {
                var result = await _authService.RegisterUserAsync(registerDto, "Admin");
                
                _logger.LogInformation("Admin registration successful", new { 
                    Email = registerDto.Email, 
                    UserType = "Admin" 
                });
                
                var response = new ApiResponse<AuthResponseDto>(traceId, result);
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Admin registration failed", new { Email = registerDto.Email });
                
                var errorResponse = new ApiResponse<string>(traceId, ex.Message);
                return BadRequest(errorResponse);
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
        {
            var traceId = Guid.NewGuid().ToString();
            
            _logger.LogInformation("User login attempt started", new { Email = loginDto.Email });
            
            try
            {
                var result = await _authService.LoginAsync(loginDto);
                
                _logger.LogInformation("User login successful", new { 
                    Email = loginDto.Email
                });
                
                var response = new ApiResponse<AuthResponseDto>(traceId, result);
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogWarning("User login failed", new { Email = loginDto.Email, Reason = ex.Message });
                
                var errorResponse = new ApiResponse<string>(traceId, ex.Message);
                return Unauthorized(errorResponse);
            }
        }
    }
}

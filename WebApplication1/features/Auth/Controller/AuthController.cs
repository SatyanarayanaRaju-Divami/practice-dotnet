using System.Runtime.Versioning;
using System.Threading.Tasks;
using System.Linq;
using WebApplication1.Features.Auth;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.features.User.Entites;

namespace WebApplication1.features.Auth.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _service;

    public AuthController(IAuthService service)
    {
        _service = service;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody]RegisterUserDto dto)
    {
        var user = await _service.RegisterUserAsync(dto);
        if (user == null) return BadRequest("User already exists");

        return Ok(new UserDto
        {
            Id = user.Id,
            Username = user.Username,
            Email = user.Email
        });
    }

    // [HttpPost("login")]
    // public async Task<IActionResult> Login([FromBody]LoginDto dto)
    // {
    //     var token = await _service.LoginAsync(dto);
    //     if (token == null) return Unauthorized();

    //     return Ok(new { Token = token });
    // }
}
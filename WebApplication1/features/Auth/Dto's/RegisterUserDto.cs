using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Features.Auth;

public class RegisterUserDto
{
    public string Username { get; set; }
    [Required]
    [EmailAddress]
    public string Email { get; set; }

    [Required]
    [MinLength(8)]
    public string Password { get; set; }
}

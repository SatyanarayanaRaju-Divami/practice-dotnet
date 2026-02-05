using Microsoft.EntityFrameworkCore;
using WebApplication1.features.User.Entites;

namespace WebApplication1.Features.Auth;

public class AuthService : IAuthService
{
    private readonly AppDbContext _context;

    public AuthService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<User> RegisterUserAsync(RegisterUserDto request)
    {
        var user = new User { Username = request.Username, Email = request.Email, PasswordHash = request.Password };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        return user;
    }
}
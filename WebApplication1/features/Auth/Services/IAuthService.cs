using WebApplication1.features.User.Entites;

namespace WebApplication1.Features.Auth;

public interface IAuthService
{
    Task<User> RegisterUserAsync(RegisterUserDto request);
}
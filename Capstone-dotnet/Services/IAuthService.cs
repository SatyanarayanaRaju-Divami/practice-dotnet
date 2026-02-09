using Capstone_dotnet.DTOs;
using Capstone_dotnet.Entities;

namespace Capstone_dotnet.Services
{
    public interface IAuthService
    {
        Task<AuthResponseDto> RegisterUserAsync(RegisterUserDto registerDto, string role);
        Task<AuthResponseDto> LoginAsync(LoginDto loginDto);
    }
}

using SmartStore.API.Models.DTOs;

namespace SmartStore.API.Interfaces
{
    public interface IAuthService
    {
        Task<string> RegisterAsync(RegisterDto dto);

        Task<AuthResponseDto?> LoginAsync(LoginDto dto);

        Task<string> CreateManagerAsync(CreateManagerDto dto);
    }
}
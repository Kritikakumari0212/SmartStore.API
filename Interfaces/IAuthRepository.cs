using SmartStore.API.Models.Entities;

namespace SmartStore.API.Interfaces
{
    public interface IAuthRepository
    {
        Task<User?> GetUserByEmailAsync(string email);

        Task AddUserAsync(User user);
    }
}
using SmartStore.API.Models.Entities;

namespace SmartStore.API.Interfaces
{
    public interface IStoreRepository
    {
        Task<List<Store>> GetAllAsync();

        Task<Store?> GetByIdAsync(int id);

        Task AddAsync(Store store);

        Task UpdateAsync(Store store);

        Task DeactivateAsync(int id);
    }
}
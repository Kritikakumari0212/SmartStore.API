using SmartStore.API.Models.DTOs;
using SmartStore.API.Models.Entities;

namespace SmartStore.API.Interfaces
{
    public interface IStoreService
    {
        Task<List<Store>> GetAllAsync();

        Task<Store?> GetByIdAsync(int id);

        Task AddAsync(StoreCreateDto dto);

        Task UpdateAsync(StoreUpdateDto dto);

        Task DeactivateAsync(int id);
    }
}
using SmartStore.API.Interfaces;
using SmartStore.API.Models.DTOs;
using SmartStore.API.Models.Entities;

namespace SmartStore.API.Services
{
    public class StoreService : IStoreService
    {
        private readonly IStoreRepository _repository;

        public StoreService(IStoreRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<Store>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<Store?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task AddAsync(StoreCreateDto dto)
        {
            var store = new Store
            {
                StoreName = dto.StoreName,
                Address = dto.Address,
                Phone = dto.Phone,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            await _repository.AddAsync(store);
        }

        public async Task UpdateAsync(StoreUpdateDto dto)
        {
            var store = new Store
            {
                StoreId = dto.StoreId,
                StoreName = dto.StoreName,
                Address = dto.Address,
                Phone = dto.Phone,
                IsActive = dto.IsActive
            };

            await _repository.UpdateAsync(store);
        }

        public async Task DeactivateAsync(int id)
        {
            await _repository.DeactivateAsync(id);
        }
    }
}
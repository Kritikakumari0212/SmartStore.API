
using SmartStore.API.Models.DTOs;
using SmartStore.API.Models.Entities;

namespace SmartStore.API.Interfaces
{
    public interface IInventoryService
    {
        Task<List<Inventory>> GetAllAsync();

        Task<Inventory?> GetByIdAsync(int id);

        Task<List<Inventory>> GetByStoreAsync(int storeId);

        Task<List<Inventory>> GetLowStockAsync(int? storeId);

        Task AddAsync(InventoryCreateDto dto);

        Task UpdateAsync(InventoryUpdateDto dto);

        Task RestockAsync(InventoryRestockDto dto);

        Task<PagedResponseDto<InventoryPagedResult>>
            GetPagedAsync(InventorySearchDto dto);
    }
}

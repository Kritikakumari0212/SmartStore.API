
using SmartStore.API.Models.Entities;
using SmartStore.API.Models.DTOs;

namespace SmartStore.API.Interfaces
{
    public interface IInventoryRepository
    {
        Task<List<Inventory>> GetAllAsync();

        Task<Inventory?> GetByIdAsync(int id);

        Task<List<Inventory>> GetByStoreAsync(int storeId);

        Task<List<Inventory>> GetLowStockAsync(int? storeId);

        Task AddAsync(Inventory inventory);

        Task UpdateAsync(Inventory inventory);

        Task RestockAsync(int id, int quantity);

        Task<(List<InventoryPagedResult> Data, int TotalRecords)>
        GetPagedAsync(InventorySearchDto dto);
    }
}

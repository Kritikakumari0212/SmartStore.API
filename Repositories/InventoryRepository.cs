
using Microsoft.EntityFrameworkCore;
using SmartStore.API.Data;
using SmartStore.API.Interfaces;
using SmartStore.API.Models.Entities;
using SmartStore.API.Models.DTOs;

namespace SmartStore.API.Repositories
{
    public class InventoryRepository : IInventoryRepository
    {
        private readonly AppDbContext _context;

        public InventoryRepository(AppDbContext context)
        {
            _context = context;
        }

        public Task<List<Inventory>> GetAllAsync()
        {
            return _context.Inventories
                .FromSqlRaw("EXEC dbo.Kritika_Inventory_GetAll")
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Inventory?> GetByIdAsync(int id)
        {
            var result = await _context.Inventories
                .FromSqlInterpolated(
                    $"EXEC dbo.Kritika_Inventory_GetById @InventoryId={id}")
                .AsNoTracking()
                .ToListAsync();

            return result.FirstOrDefault();
        }

        public Task<List<Inventory>> GetByStoreAsync(int storeId)
        {
            return _context.Inventories
                .FromSqlInterpolated(
                    $"EXEC dbo.Kritika_Inventory_GetByStore @StoreId={storeId}")
                .AsNoTracking()
                .ToListAsync();
        }

        public Task<List<Inventory>> GetLowStockAsync(int? storeId)
        {
            return _context.Inventories
                .FromSqlInterpolated(
                    $"EXEC dbo.Kritika_Inventory_GetLowStock @StoreId={storeId}")
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task AddAsync(Inventory inventory)
        {
            await _context.Database.ExecuteSqlInterpolatedAsync(
                $@"EXEC dbo.Kritika_Inventory_Insert
                    @StoreId={inventory.StoreId},
                    @ProductId={inventory.ProductId},
                    @Quantity={inventory.Quantity},
                    @LowStockThreshold={inventory.LowStockThreshold}");
        }

        public async Task UpdateAsync(Inventory inventory)
        {
            await _context.Database.ExecuteSqlInterpolatedAsync(
                $@"EXEC dbo.Kritika_Inventory_Update
                    @InventoryId={inventory.InventoryId},
                    @Quantity={inventory.Quantity},
                    @LowStockThreshold={inventory.LowStockThreshold}");
        }

        public async Task RestockAsync(int id, int quantity)
        {
            await _context.Database.ExecuteSqlInterpolatedAsync(
                $@"EXEC dbo.Kritika_Inventory_Restock
                    @InventoryId={id},
                    @QuantityToAdd={quantity}");
        }

        public async Task<(List<InventoryPagedResult> Data, int TotalRecords)>
            GetPagedAsync(InventorySearchDto dto)
        {
            var result = await _context.InventoryPagedResults
                .FromSqlInterpolated(
                    $@"EXEC dbo.Kritika_Inventory_GetAll
                @SearchTerm={dto.SearchTerm},
                @PageNumber={dto.PageNumber},
                @PageSize={dto.PageSize},
                @SortBy={dto.SortBy},
                @SortOrder={dto.SortOrder}"
                )
                .ToListAsync();

            int totalRecords = result.FirstOrDefault()?.TotalRecords ?? 0;

            return (result, totalRecords);
        }

    }
}

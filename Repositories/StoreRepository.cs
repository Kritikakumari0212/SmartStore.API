using Microsoft.EntityFrameworkCore;
using SmartStore.API.Data;
using SmartStore.API.Interfaces;
using SmartStore.API.Models.Entities;

namespace SmartStore.API.Repositories
{
    public class StoreRepository : IStoreRepository
    {
        private readonly AppDbContext _context;

        public StoreRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Store>> GetAllAsync()
        {
            return await _context.Stores
                .FromSqlRaw("EXEC Kritika_Store_GetAll")
                .ToListAsync();
        }

        public async Task<Store?> GetByIdAsync(int id)
        {
            var stores = await _context.Stores
                .FromSqlInterpolated(
                    $"EXEC Kritika_Store_GetById @StoreId={id}"
                )
                .ToListAsync();

            return stores.FirstOrDefault();
        }

        public async Task AddAsync(Store store)
        {
            await _context.Database.ExecuteSqlInterpolatedAsync(
                $@"EXEC Kritika_Store_Insert
                    @StoreName={store.StoreName},
                    @Address={store.Address},
                    @Phone={store.Phone}"
            );
        }

        public async Task UpdateAsync(Store store)
        {
            await _context.Database.ExecuteSqlInterpolatedAsync(
                $@"EXEC Kritika_Store_Update
                    @StoreId={store.StoreId},
                    @StoreName={store.StoreName},
                    @Address={store.Address},
                    @Phone={store.Phone},
                    @IsActive={store.IsActive}"
            );
        }

        public async Task DeactivateAsync(int id)
        {
            await _context.Database.ExecuteSqlInterpolatedAsync(
                $"EXEC Kritika_Store_Deactivate @StoreId={id}"
            );
        }
    }
}
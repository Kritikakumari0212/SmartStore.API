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
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Store?> GetByIdAsync(int id)
        {
            return await _context.Stores
                .AsNoTracking()
                .FirstOrDefaultAsync(store => store.StoreId == id);
        }

        public async Task AddAsync(Store store)
        {
            await _context.Stores.AddAsync(store);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Store store)
        {
            var existingStore = await _context.Stores
                .FirstOrDefaultAsync(existing => existing.StoreId == store.StoreId);

            if (existingStore == null)
                return;

            existingStore.StoreName = store.StoreName;
            existingStore.Address = store.Address;
            existingStore.Phone = store.Phone;
            existingStore.IsActive = store.IsActive;

            _context.Stores.Update(existingStore);
            await _context.SaveChangesAsync();
        }

        public async Task DeactivateAsync(int id)
        {
            var store = await _context.Stores
                .FirstOrDefaultAsync(existing => existing.StoreId == id);

            if (store == null)
                return;

            store.IsActive = false;
            await _context.SaveChangesAsync();
        }
    }
}
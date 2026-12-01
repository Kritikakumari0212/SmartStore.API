using Microsoft.EntityFrameworkCore;
using SmartStore.API.Data;
using SmartStore.API.Interfaces;
using SmartStore.API.Models.Entities;

namespace SmartStore.API.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly AppDbContext _context;

        public ProductRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Product>> GetAllAsync()
        {
            return await _context.Products
                .FromSqlRaw("EXEC Kritika_Product_GetAll")
                .ToListAsync();
        }

        public async Task<Product?> GetByIdAsync(int id)
        {
            var products = await _context.Products
                .FromSqlInterpolated(
                    $"EXEC Kritika_Product_GetById @ProductId={id}"
                )
                .ToListAsync();

            return products.FirstOrDefault();
        }

        public async Task AddAsync(Product product)
        {
            await _context.Database.ExecuteSqlInterpolatedAsync(
                $@"EXEC Kritika_Product_Insert
                    @ProductName={product.ProductName},
                    @Description={product.Description},
                    @Category={product.Category},
                    @Price={product.Price},
                    @ImageUrl={product.ImageUrl}"
            );
        }

        public async Task UpdateAsync(Product product)
        {
            await _context.Database.ExecuteSqlInterpolatedAsync(
                $@"EXEC Kritika_Product_Update
                    @ProductId={product.ProductId},
                    @ProductName={product.ProductName},
                    @Description={product.Description},
                    @Category={product.Category},
                    @Price={product.Price},
                    @ImageUrl={product.ImageUrl},
                    @IsActive={product.IsActive}"
            );
        }

        public async Task DeactivateAsync(int id)
        {
            await _context.Database.ExecuteSqlInterpolatedAsync(
                $"EXEC Kritika_Product_Deactivate @ProductId={id}"
            );
        }
    }
}
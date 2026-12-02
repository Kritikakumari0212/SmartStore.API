
using Microsoft.EntityFrameworkCore;
using SmartStore.API.Data;
using SmartStore.API.Interfaces;
using SmartStore.API.Models.DTOs;
using SmartStore.API.Models.Entities;

namespace SmartStore.API.Repositories
{
    public class POSBillingRepository : IPOSBillingRepository
    {
        private readonly AppDbContext _context;

        public POSBillingRepository(AppDbContext context)
        {
            _context = context;
        }

        public Task<Cart?> GetActiveCartAsync(int storeId, int userId)
        {
            return _context.Carts
                .AsNoTracking()
                .Include(cart => cart.CartItems)
                    .ThenInclude(item => item.Product)
                .FirstOrDefaultAsync(cart =>
                    cart.StoreId == storeId &&
                    cart.UserId == userId &&
                    cart.Status == "Active");
        }

        public Task<Cart?> GetCartAsync(int cartId, int userId)
        {
            return _context.Carts
                .AsNoTracking()
                .Include(cart => cart.CartItems)
                    .ThenInclude(item => item.Product)
                .FirstOrDefaultAsync(cart =>
                    cart.CartId == cartId &&
                    cart.UserId == userId &&
                    cart.Status == "Active");
        }

        public async Task<Cart?> CreateCartAsync(int storeId, int userId)
        {
            var storeExists = await _context.Stores
                .AnyAsync(store => store.StoreId == storeId);

            if (!storeExists)
                return null;

            var activeCartExists = await _context.Carts
                .AnyAsync(cart =>
                    cart.StoreId == storeId &&
                    cart.UserId == userId &&
                    cart.Status == "Active");

            if (activeCartExists)
                throw new InvalidOperationException(
                    "An active cart already exists for this store.");

            var cart = new Cart
            {
                StoreId = storeId,
                UserId = userId,
                Status = "Active",
                CreatedAt = DateTime.UtcNow
            };

            await _context.Carts.AddAsync(cart);
            await _context.SaveChangesAsync();

            return await GetActiveCartAsync(storeId, userId);
        }

        public async Task<Cart?> AddCartItemAsync(
            int cartId,
            int userId,
            int productId,
            int quantity)
        {
            var cart = await _context.Carts
                .Include(existing => existing.CartItems)
                    .ThenInclude(item => item.Product)
                .FirstOrDefaultAsync(existing =>
                    existing.CartId == cartId &&
                    existing.UserId == userId &&
                    existing.Status == "Active");

            if (cart == null)
                return null;

            var product = await _context.Products
                .FirstOrDefaultAsync(existing =>
                    existing.ProductId == productId &&
                    existing.IsActive);

            if (product == null)
                throw new KeyNotFoundException("Active product not found.");

            var cartItem = cart.CartItems
                .FirstOrDefault(item => item.ProductId == productId);

            if (cartItem == null)
            {
                cart.CartItems.Add(new CartItem
                {
                    ProductId = productId,
                    Quantity = quantity,

                    // Cart display ke liye price save hota hai.
                    // Final checkout price Stored Procedure calculate karegi.
                    UnitPrice = product.Price,

                    Product = product
                });
            }
            else
            {
                cartItem.Quantity += quantity;
            }

            cart.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return await GetActiveCartAsync(cart.StoreId, userId);
        }

        public async Task<Cart?> UpdateCartItemAsync(
            int cartId,
            int userId,
            int productId,
            int quantity)
        {
            var cart = await _context.Carts
                .Include(existing => existing.CartItems)
                    .ThenInclude(item => item.Product)
                .FirstOrDefaultAsync(existing =>
                    existing.CartId == cartId &&
                    existing.UserId == userId &&
                    existing.Status == "Active");

            var cartItem = cart?.CartItems
                .FirstOrDefault(item => item.ProductId == productId);

            if (cart == null || cartItem == null)
                return null;

            cartItem.Quantity = quantity;
            cart.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return await GetActiveCartAsync(cart.StoreId, userId);
        }

        public async Task<bool> RemoveCartItemAsync(
            int cartId,
            int userId,
            int productId)
        {
            var cart = await _context.Carts
                .Include(existing => existing.CartItems)
                .FirstOrDefaultAsync(existing =>
                    existing.CartId == cartId &&
                    existing.UserId == userId &&
                    existing.Status == "Active");

            var cartItem = cart?.CartItems
                .FirstOrDefault(item => item.ProductId == productId);

            if (cart == null || cartItem == null)
                return false;

            _context.CartItems.Remove(cartItem);
            cart.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteCartAsync(int cartId, int userId)
        {
            var cart = await _context.Carts
                .FirstOrDefaultAsync(existing =>
                    existing.CartId == cartId &&
                    existing.UserId == userId &&
                    existing.Status == "Active");

            if (cart == null)
                return false;

            _context.Carts.Remove(cart);
            await _context.SaveChangesAsync();

            return true;
        }

        // Checkout price is calculated by SQL Stored Procedure
        // using the current price from Kritika_Products.
        public async Task<CheckoutResponseDto?> CheckoutAsync(
            int cartId,
            int userId,
            string paymentMethod,
            decimal taxAmount,
            decimal discountAmount)
        {
            var result = await _context.Database
                .SqlQuery<CheckoutResponseDto>(
                    $"EXEC dbo.Kritika_POS_Checkout @CartId={cartId}, @UserId={userId}, @PaymentMethod={paymentMethod}, @TaxAmount={taxAmount}, @DiscountAmount={discountAmount}")
                .ToListAsync();

            return result.FirstOrDefault();
        }

        public Task<List<Bill>> GetBillingHistoryAsync(int? storeId)
        {
            var query = _context.Bills.AsNoTracking();

            if (storeId.HasValue)
                query = query.Where(bill => bill.StoreId == storeId.Value);

            return query
                .OrderByDescending(bill => bill.CreatedAt)
                .ToListAsync();
        }

        public Task<Bill?> GetInvoiceAsync(int billId)
        {
            return _context.Bills
                .AsNoTracking()
                .Include(bill => bill.BillItems)
                .FirstOrDefaultAsync(bill => bill.BillId == billId);
        }
    }
}

using SmartStore.API.Models.DTOs;
using SmartStore.API.Models.Entities;

namespace SmartStore.API.Interfaces
{
    public interface IPOSBillingRepository
    {
        Task<Cart?> GetActiveCartAsync(int storeId, int userId);

        Task<Cart?> GetCartAsync(int cartId, int userId);

        Task<Cart?> CreateCartAsync(int storeId, int userId);

        Task<Cart?> AddCartItemAsync(int cartId, int userId, int productId, int quantity);

        Task<Cart?> UpdateCartItemAsync(int cartId, int userId, int productId, int quantity);

        Task<bool> RemoveCartItemAsync(int cartId, int userId, int productId);

        Task<bool> DeleteCartAsync(int cartId, int userId);

        Task<CheckoutResponseDto?> CheckoutAsync(
            int cartId, int userId, string paymentMethod, decimal taxAmount, decimal discountAmount);

        Task<List<Bill>> GetBillingHistoryAsync(int? storeId);

        Task<Bill?> GetInvoiceAsync(int billId);
    }
}

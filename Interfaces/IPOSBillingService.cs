using SmartStore.API.Models.DTOs;

namespace SmartStore.API.Interfaces
{
    public interface IPOSBillingService
    {
        Task<CartResponseDto?> GetActiveCartAsync(int storeId, int userId);

        Task<CartResponseDto?> GetCartAsync(int cartId, int userId);

        Task<CartResponseDto?> CreateCartAsync(int storeId, int userId);

        Task<CartResponseDto?> AddCartItemAsync(int cartId, int userId, AddCartItemDto dto);

        Task<CartResponseDto?> UpdateCartItemAsync(
            int cartId, int userId, int productId, UpdateCartItemDto dto);

        Task<bool> RemoveCartItemAsync(int cartId, int userId, int productId);

        Task<bool> DeleteCartAsync(int cartId, int userId);

        Task<CheckoutResponseDto> CheckoutAsync(int cartId, int userId, CheckoutRequestDto dto);

        Task<List<BillHistoryResponseDto>> GetBillingHistoryAsync(int? storeId);

        Task<InvoiceResponseDto?> GetInvoiceAsync(int billId);
    }
}

using SmartStore.API.Interfaces;
using SmartStore.API.Models.DTOs;
using SmartStore.API.Models.Entities;

namespace SmartStore.API.Services
{
    public class POSBillingService : IPOSBillingService
    {
        private readonly IPOSBillingRepository _repository;

        public POSBillingService(IPOSBillingRepository repository)
        {
            _repository = repository;
        }

        public async Task<CartResponseDto?> GetActiveCartAsync(
            int storeId,
            int userId)
        {
            var cart = await _repository.GetActiveCartAsync(storeId, userId);
            return cart == null ? null : MapCart(cart);
        }

        public async Task<CartResponseDto?> GetCartAsync(int cartId, int userId)
        {
            var cart = await _repository.GetCartAsync(cartId, userId);
            return cart == null ? null : MapCart(cart);
        }

        public async Task<CartResponseDto?> CreateCartAsync(
            int storeId,
            int userId)
        {
            if (storeId <= 0 || userId <= 0)
                throw new ArgumentException("Valid StoreId and UserId are required.");

            var cart = await _repository.CreateCartAsync(storeId, userId);
            return cart == null ? null : MapCart(cart);
        }

        public async Task<CartResponseDto?> AddCartItemAsync(
            int cartId,
            int userId,
            AddCartItemDto dto)
        {
            if (cartId <= 0 || userId <= 0 || dto.ProductId <= 0 ||
                dto.Quantity <= 0)
            {
                throw new ArgumentException(
                    "Valid cart, user, product, and quantity values are required.");
            }

            var cart = await _repository.AddCartItemAsync(
                cartId, userId, dto.ProductId, dto.Quantity);

            return cart == null ? null : MapCart(cart);
        }

        public async Task<CartResponseDto?> UpdateCartItemAsync(
            int cartId,
            int userId,
            int productId,
            UpdateCartItemDto dto)
        {
            if (cartId <= 0 || userId <= 0 || productId <= 0 ||
                dto.Quantity <= 0)
            {
                throw new ArgumentException(
                    "Valid cart, user, product, and quantity values are required.");
            }

            var cart = await _repository.UpdateCartItemAsync(
                cartId, userId, productId, dto.Quantity);

            return cart == null ? null : MapCart(cart);
        }

        public Task<bool> RemoveCartItemAsync(
            int cartId,
            int userId,
            int productId)
        {
            if (cartId <= 0 || userId <= 0 || productId <= 0)
                throw new ArgumentException("Valid cart, user, and product IDs are required.");

            return _repository.RemoveCartItemAsync(cartId, userId, productId);
        }

        public Task<bool> DeleteCartAsync(int cartId, int userId)
        {
            if (cartId <= 0 || userId <= 0)
                throw new ArgumentException("Valid cart and user IDs are required.");

            return _repository.DeleteCartAsync(cartId, userId);
        }

        public async Task<CheckoutResponseDto> CheckoutAsync(
            int cartId,
            int userId,
            CheckoutRequestDto dto)
        {
            if (cartId <= 0 || userId <= 0)
                throw new ArgumentException("Valid cart and user IDs are required.");

            if (dto.TaxAmount < 0 || dto.DiscountAmount < 0)
                throw new ArgumentException(
                    "Tax and discount amounts cannot be negative.");
if (string.IsNullOrWhiteSpace(dto.PaymentMethod))
{
    throw new ArgumentException("Payment method is required.");
}

            var paymentMethod = dto.PaymentMethod.Trim();

            if (paymentMethod.Equals("Cash", StringComparison.OrdinalIgnoreCase))
                paymentMethod = "Cash";
            else if (paymentMethod.Equals("Card", StringComparison.OrdinalIgnoreCase))
                paymentMethod = "Card";
            else if (paymentMethod.Equals("UPI", StringComparison.OrdinalIgnoreCase))
                paymentMethod = "UPI";
            else
                throw new ArgumentException(
                    "Payment method must be Cash, Card, or UPI.");

            var invoice = await _repository.CheckoutAsync(
                cartId,
                userId,
                paymentMethod,
                dto.TaxAmount,
                dto.DiscountAmount);

            if (invoice == null)
                throw new InvalidOperationException(
                    "Checkout did not return invoice details.");

            return invoice;
        }

        public async Task<List<BillHistoryResponseDto>> GetBillingHistoryAsync(
            int? storeId)
        {
            if (storeId.HasValue && storeId.Value <= 0)
                throw new ArgumentException("Invalid StoreId.");

            var bills = await _repository.GetBillingHistoryAsync(storeId);

            return bills.Select(bill => new BillHistoryResponseDto
            {
                BillId = bill.BillId,
                InvoiceNumber = bill.InvoiceNumber,
                StoreId = bill.StoreId,
                UserId = bill.UserId,
                GrandTotal = bill.GrandTotal,
                PaymentMethod = bill.PaymentMethod,
                CreatedAt = bill.CreatedAt
            }).ToList();
        }

        public async Task<InvoiceResponseDto?> GetInvoiceAsync(int billId)
        {
            if (billId <= 0)
                throw new ArgumentException("Invalid BillId.");

            var bill = await _repository.GetInvoiceAsync(billId);
            if (bill == null)
                return null;

            return new InvoiceResponseDto
            {
                BillId = bill.BillId,
                InvoiceNumber = bill.InvoiceNumber,
                StoreId = bill.StoreId,
                UserId = bill.UserId,
                SubTotal = bill.SubTotal,
                TaxAmount = bill.TaxAmount,
                DiscountAmount = bill.DiscountAmount,
                GrandTotal = bill.GrandTotal,
                PaymentMethod = bill.PaymentMethod,
                CreatedAt = bill.CreatedAt,
                Items = bill.BillItems.Select(item => new InvoiceItemResponseDto
                {
                    BillItemId = item.BillItemId,
                    ProductId = item.ProductId,
                    ProductName = item.ProductName,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice,
                    TotalPrice = item.TotalPrice
                }).ToList()
            };
        }

        private static CartResponseDto MapCart(Cart cart)
        {
            var items = new List<CartItemResponseDto>();

            foreach (var item in cart.CartItems)
            {
                if (item.Product == null)
                    throw new InvalidOperationException(
                        "Cart item product details were not available.");

                items.Add(new CartItemResponseDto
                {
                    CartItemId = item.CartItemId,
                    ProductId = item.ProductId,
                    ProductName = item.Product.ProductName,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice,
                    TotalPrice = item.UnitPrice * item.Quantity
                });
            }

            return new CartResponseDto
            {
                CartId = cart.CartId,
                StoreId = cart.StoreId,
                UserId = cart.UserId,
                Status = cart.Status,
                CreatedAt = cart.CreatedAt,
                UpdatedAt = cart.UpdatedAt,
                SubTotal = items.Sum(item => item.TotalPrice),
                Items = items
            };
        }
    }
}

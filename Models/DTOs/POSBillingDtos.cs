namespace SmartStore.API.Models.DTOs
{
    public class AddCartItemDto
    {
        public int ProductId { get; set; }

        public int Quantity { get; set; }
    }

    public class UpdateCartItemDto
    {
        public int Quantity { get; set; }
    }

    public class CheckoutRequestDto
    {
        public string PaymentMethod { get; set; } = string.Empty;

        public decimal TaxAmount { get; set; } = 0m;

        public decimal DiscountAmount { get; set; } = 0m;
    }

    public class CartResponseDto
    {
        public int CartId { get; set; }

        public int StoreId { get; set; }

        public int UserId { get; set; }

        public string Status { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public decimal SubTotal { get; set; }

        public List<CartItemResponseDto> Items { get; set; } = new();
    }

    public class CartItemResponseDto
    {
        public int CartItemId { get; set; }

        public int ProductId { get; set; }

        public string ProductName { get; set; } = string.Empty;

        public int Quantity { get; set; }

        public decimal UnitPrice { get; set; }

        public decimal TotalPrice { get; set; }
    }

    public class CheckoutResponseDto
    {
        public int BillId { get; set; }

        public string InvoiceNumber { get; set; } = string.Empty;

        public int StoreId { get; set; }

        public decimal SubTotal { get; set; }

        public decimal TaxAmount { get; set; }

        public decimal DiscountAmount { get; set; }

        public decimal GrandTotal { get; set; }

        public string PaymentMethod { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }
    }

    public class BillHistoryResponseDto
    {
        public int BillId { get; set; }

        public string InvoiceNumber { get; set; } = string.Empty;

        public int StoreId { get; set; }

        public int UserId { get; set; }

        public decimal GrandTotal { get; set; }

        public string PaymentMethod { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }
    }

    public class InvoiceResponseDto
    {
        public int BillId { get; set; }

        public string InvoiceNumber { get; set; } = string.Empty;

        public int StoreId { get; set; }

        public int UserId { get; set; }

        public decimal SubTotal { get; set; }

        public decimal TaxAmount { get; set; }

        public decimal DiscountAmount { get; set; }

        public decimal GrandTotal { get; set; }

        public string PaymentMethod { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }

        public List<InvoiceItemResponseDto> Items { get; set; } = new();
    }

    public class InvoiceItemResponseDto
    {
        public int BillItemId { get; set; }

        public int ProductId { get; set; }

        public string ProductName { get; set; } = string.Empty;

        public int Quantity { get; set; }

        public decimal UnitPrice { get; set; }

        public decimal TotalPrice { get; set; }
    }
}

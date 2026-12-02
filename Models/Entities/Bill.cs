namespace SmartStore.API.Models.Entities
{
    public class Bill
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

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation Properties
        public Store? Store { get; set; }

        public User? User { get; set; }

        public ICollection<BillItem> BillItems { get; set; }
            = new List<BillItem>();
    }
}
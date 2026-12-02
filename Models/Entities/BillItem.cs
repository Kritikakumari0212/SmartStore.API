namespace SmartStore.API.Models.Entities
{
    public class BillItem
    {
        public int BillItemId { get; set; }

        public int BillId { get; set; }

        public int ProductId { get; set; }

        public string ProductName { get; set; } = string.Empty;

        public int Quantity { get; set; }

        public decimal UnitPrice { get; set; }

        public decimal TotalPrice { get; set; }

        // Navigation Properties
        public Bill? Bill { get; set; }

        public Product? Product { get; set; }
    }
}
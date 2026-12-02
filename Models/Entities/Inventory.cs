
namespace SmartStore.API.Models.Entities
{
    public class Inventory
    {
        public int InventoryId { get; set; }

        public int StoreId { get; set; }

        public int ProductId { get; set; }

        public int Quantity { get; set; }

        public int LowStockThreshold { get; set; } = 5;

        public DateTime UpdatedAt { get; set; }
    }
}


namespace SmartStore.API.Models.Entities
{
    public class InventoryPagedResult
    {
        public int InventoryId { get; set; }

        public int StoreId { get; set; }

        public int ProductId { get; set; }

        public int Quantity { get; set; }

        public int LowStockThreshold { get; set; }

        public DateTime UpdatedAt { get; set; }

        public int TotalRecords { get; set; }
    }
}

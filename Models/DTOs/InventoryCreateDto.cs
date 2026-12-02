
using System.ComponentModel.DataAnnotations;

namespace SmartStore.API.Models.DTOs
{
    public class InventoryCreateDto
    {
        [Range(1, int.MaxValue)]
        public int StoreId { get; set; }

        [Range(1, int.MaxValue)]
        public int ProductId { get; set; }

        [Range(0, int.MaxValue)]
        public int Quantity { get; set; }

        [Range(1, int.MaxValue)]
        public int LowStockThreshold { get; set; } = 5;
    }
}


using System.ComponentModel.DataAnnotations;

namespace SmartStore.API.Models.DTOs
{
    public class InventoryUpdateDto
    {
        [Range(1, int.MaxValue)]
        public int InventoryId { get; set; }

        [Range(0, int.MaxValue)]
        public int Quantity { get; set; }

        [Range(1, int.MaxValue)]
        public int LowStockThreshold { get; set; }
    }
}

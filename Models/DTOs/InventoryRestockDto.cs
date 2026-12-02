
using System.ComponentModel.DataAnnotations;

namespace SmartStore.API.Models.DTOs
{
    public class InventoryRestockDto
    {
        [Range(1, int.MaxValue)]
        public int InventoryId { get; set; }

        [Range(1, int.MaxValue)]
        public int QuantityToAdd { get; set; }
    }
}

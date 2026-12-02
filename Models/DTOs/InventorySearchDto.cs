
namespace SmartStore.API.Models.DTOs
{
    public class InventorySearchDto
    {
        public string? SearchTerm { get; set; }

        public int PageNumber { get; set; } = 1;

        public int PageSize { get; set; } = 10;

        public string SortBy { get; set; } = "InventoryId";

        public string SortOrder { get; set; } = "ASC";
    }
}

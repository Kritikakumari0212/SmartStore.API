namespace SmartStore.API.Models.DTOs
{
    public class StoreUpdateDto
    {
        public int StoreId { get; set; }

        public string StoreName { get; set; } = string.Empty;

        public string Address { get; set; } = string.Empty;

        public string Phone { get; set; } = string.Empty;

        public bool IsActive { get; set; }
    }
}
namespace SmartStore.API.Models.DTOs
{
    public class StoreCreateDto
    {
        public string StoreName { get; set; } = string.Empty;

        public string Address { get; set; } = string.Empty;

        public string Phone { get; set; } = string.Empty;
    }
}
namespace SmartStore.API.Models.Entities
{
    public class Store
    {
        public int StoreId { get; set; }

        public string StoreName { get; set; } = string.Empty;

        public string Address { get; set; } = string.Empty;

        public string Phone { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation Property
        public ICollection<StoreManager> StoreManagers { get; set; }
            = new List<StoreManager>();
    }
}
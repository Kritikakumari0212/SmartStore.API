namespace SmartStore.API.Models.Entities
{
    public class StoreManager
    {
        public int UserId { get; set; }

        public int StoreId { get; set; }

        // Navigation Properties
        public User? User { get; set; }

        public Store? Store { get; set; }
    }
}
namespace SmartStore.API.Models.Entities
{
    public class Cart
    {
        public int CartId { get; set; }

        public int StoreId { get; set; }

        public int UserId { get; set; }

        public string Status { get; set; } = "Active";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }

        // Navigation Properties
        public Store? Store { get; set; }

        public User? User { get; set; }

        public ICollection<CartItem> CartItems { get; set; }
            = new List<CartItem>();
    }
}
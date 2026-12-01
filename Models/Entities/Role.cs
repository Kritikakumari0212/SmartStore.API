namespace SmartStore.API.Models.Entities
{
    public class Role
    {
        public int RoleId { get; set; }

        public string RoleName { get; set; } = string.Empty;

        // One Role can have multiple Users
        public ICollection<User> Users { get; set; } = new List<User>();
    }
}
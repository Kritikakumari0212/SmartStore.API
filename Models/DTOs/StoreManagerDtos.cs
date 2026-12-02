
namespace SmartStore.API.Models.DTOs;

public class StoreManagerAssignmentDto
{
    public int UserId { get; set; }
    public int StoreId { get; set; }
}

public class StoreManagerUpdateDto
{
    public int UserId { get; set; }
    public int OldStoreId { get; set; }
    public int NewStoreId { get; set; }
}

public class StoreManagerAssignmentResponseDto
{
    public int UserId { get; set; }
    public string ManagerName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int StoreId { get; set; }
    public string StoreName { get; set; } = string.Empty;
}


using SmartStore.API.Models.DTOs;
using SmartStore.API.Models.Entities;

namespace SmartStore.API.Interfaces;

public interface IStoreManagerRepository
{
    Task<List<User>> GetManagersAsync();

    Task<List<StoreManagerAssignmentResponseDto>> GetAllAssignmentsAsync();

    Task AssignManagerAsync(int userId, int storeId);

    Task UpdateAssignmentAsync(int userId, int oldStoreId, int newStoreId);

    Task RemoveAssignmentAsync(int userId, int storeId);

    Task<List<Store>> GetAssignedStoresAsync(int userId);

    Task<bool> HasStoreAccessAsync(int userId, int storeId);
}

using SmartStore.API.Interfaces;
using SmartStore.API.Models.DTOs;
using SmartStore.API.Models.Entities;

namespace SmartStore.API.Services;

public class StoreManagerService : IStoreManagerService
{
    private readonly IStoreManagerRepository _repository;

    public StoreManagerService(IStoreManagerRepository repository)
    {
        _repository = repository;
    }

    public Task<List<User>> GetManagersAsync()
        => _repository.GetManagersAsync();

    public Task<List<StoreManagerAssignmentResponseDto>> GetAllAssignmentsAsync()
        => _repository.GetAllAssignmentsAsync();

    public Task AssignManagerAsync(int userId, int storeId)
        => _repository.AssignManagerAsync(userId, storeId);

    public Task UpdateAssignmentAsync(int userId, int oldStoreId, int newStoreId)
        => _repository.UpdateAssignmentAsync(userId, oldStoreId, newStoreId);

    public Task RemoveAssignmentAsync(int userId, int storeId)
        => _repository.RemoveAssignmentAsync(userId, storeId);

    public Task<List<Store>> GetAssignedStoresAsync(int userId)
        => _repository.GetAssignedStoresAsync(userId);

    public Task<bool> HasStoreAccessAsync(int userId, int storeId)
        => _repository.HasStoreAccessAsync(userId, storeId);
}
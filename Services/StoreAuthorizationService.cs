
using System.Security.Claims;
using SmartStore.API.Interfaces;

namespace SmartStore.API.Services;

public class StoreAuthorizationService
{
    private readonly IStoreManagerService _service;

    public StoreAuthorizationService(IStoreManagerService service)
    {
        _service = service;
    }

    public async Task<bool> HasAccessAsync(
        ClaimsPrincipal user,
        int storeId)
    {
        if (user.IsInRole("Admin"))
            return true;

        if (!user.IsInRole("Store Manager"))
            return false;

        var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(userId, out var id))
            return false;

        return await _service.HasStoreAccessAsync(id, storeId);
    }
}

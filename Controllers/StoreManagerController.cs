
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartStore.API.Interfaces;
using SmartStore.API.Models.DTOs;

namespace SmartStore.API.Controllers;

[ApiController]
[Route("api/store-manager")]
[Authorize]
public class StoreManagerController : ControllerBase
{
    private readonly IStoreManagerService _service;

    public StoreManagerController(IStoreManagerService service)
    {
        _service = service;
    }

    private int CurrentUserId =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    // ADMIN: Get all managers
    [HttpGet("managers")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetManagers()
    {
        var managers = await _service.GetManagersAsync();

        var result = managers.Select(m => new
        {
            m.UserId,
            m.FullName,
            m.Email,
            m.IsActive
        });

        return Ok(result);
    }

    // ADMIN: View all assignments
    [HttpGet("assignments")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAllAssignments()
    {
        return Ok(await _service.GetAllAssignmentsAsync());
    }

    // ADMIN: Assign manager to store
    [HttpPost("assign")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> AssignManager(
        StoreManagerAssignmentDto dto)
    {
        await _service.AssignManagerAsync(dto.UserId, dto.StoreId);

        return Ok(new
        {
            message = "Manager assigned successfully."
        });
    }

    // ADMIN: Update assignment
    [HttpPut("update-assignment")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateAssignment(
        StoreManagerUpdateDto dto)
    {
        await _service.UpdateAssignmentAsync(
            dto.UserId,
            dto.OldStoreId,
            dto.NewStoreId);

        return Ok(new
        {
            message = "Manager assignment updated successfully."
        });
    }

    // ADMIN: Remove assignment
    [HttpDelete("unassign")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> RemoveAssignment(
        [FromQuery] int userId,
        [FromQuery] int storeId)
    {
        await _service.RemoveAssignmentAsync(userId, storeId);

        return Ok(new
        {
            message = "Manager assignment removed successfully."
        });
    }

    // MANAGER: View only assigned stores
    [HttpGet("my-stores")]
    [Authorize(Roles = "Store Manager")]
    public async Task<IActionResult> GetMyStores()
    {
        var stores = await _service.GetAssignedStoresAsync(CurrentUserId);

        var result = stores.Select(s => new
        {
            s.StoreId,
            s.StoreName,
            s.Address,
            s.Phone,
            s.IsActive
        });

        return Ok(result);
    }
}

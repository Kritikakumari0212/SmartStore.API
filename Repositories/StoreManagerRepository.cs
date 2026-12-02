
using Microsoft.EntityFrameworkCore;
using SmartStore.API.Data;
using SmartStore.API.Interfaces;
using SmartStore.API.Models.DTOs;
using SmartStore.API.Models.Entities;

namespace SmartStore.API.Repositories;

public class StoreManagerRepository : IStoreManagerRepository
{
    private readonly AppDbContext _context;

    public StoreManagerRepository(AppDbContext context)
    {
        _context = context;
    }

    // Get all users whose role is Store Manager
    public async Task<List<User>> GetManagersAsync()
    {
        return await _context.Users
            .Where(u => u.RoleId == 2)
            .AsNoTracking()
            .ToListAsync();
    }

    // Admin: View all manager-store assignments
    public async Task<List<StoreManagerAssignmentResponseDto>> GetAllAssignmentsAsync()
    {
        return await _context.StoreManagers
            .AsNoTracking()
            .Select(sm => new StoreManagerAssignmentResponseDto
            {
                UserId = sm.UserId,
                ManagerName = sm.User!.FullName,
                Email = sm.User.Email,
                StoreId = sm.StoreId,
                StoreName = sm.Store!.StoreName
            })
            .ToListAsync();
    }

    // Admin: Assign manager to a store
    public async Task AssignManagerAsync(int userId, int storeId)
    {
        var manager = await _context.Users
            .FirstOrDefaultAsync(u => u.UserId == userId &&
                                      u.RoleId == 2 &&
                                      u.IsActive);

        if (manager == null)
            throw new Exception("Active Store Manager not found.");

        var storeExists = await _context.Stores
            .AnyAsync(s => s.StoreId == storeId && s.IsActive);

        if (!storeExists)
            throw new Exception("Active store not found.");

        var alreadyAssigned = await _context.StoreManagers
            .AnyAsync(sm => sm.UserId == userId &&
                            sm.StoreId == storeId);

        if (alreadyAssigned)
            throw new Exception("Manager is already assigned to this store.");

        var assignment = new StoreManager
        {
            UserId = userId,
            StoreId = storeId
        };

        await _context.StoreManagers.AddAsync(assignment);
        await _context.SaveChangesAsync();
    }

    // Admin: Move manager from old store to new store
    public async Task UpdateAssignmentAsync(int userId, int oldStoreId, int newStoreId)
    {
        var assignment = await _context.StoreManagers
            .FirstOrDefaultAsync(sm => sm.UserId == userId &&
                                       sm.StoreId == oldStoreId);

        if (assignment == null)
            throw new Exception("Existing assignment not found.");

        var newStoreExists = await _context.Stores
            .AnyAsync(s => s.StoreId == newStoreId && s.IsActive);

        if (!newStoreExists)
            throw new Exception("New store not found.");

        var duplicate = await _context.StoreManagers
            .AnyAsync(sm => sm.UserId == userId &&
                            sm.StoreId == newStoreId);

        if (duplicate)
            throw new Exception("Manager is already assigned to the new store.");

        // Change the store in the existing assignment
        _context.StoreManagers.Remove(assignment);

        await _context.StoreManagers.AddAsync(new StoreManager
        {
            UserId = userId,
            StoreId = newStoreId
        });

        await _context.SaveChangesAsync();
    }

    // Admin: Remove assignment
    public async Task RemoveAssignmentAsync(int userId, int storeId)
    {
        var assignment = await _context.StoreManagers
            .FirstOrDefaultAsync(sm => sm.UserId == userId &&
                                       sm.StoreId == storeId);

        if (assignment == null)
            throw new Exception("Manager assignment not found.");

        _context.StoreManagers.Remove(assignment);

        await _context.SaveChangesAsync();
    }

    // Manager: Get only assigned stores
    public async Task<List<Store>> GetAssignedStoresAsync(int userId)
    {
        return await _context.StoreManagers
            .Where(sm => sm.UserId == userId && sm.Store!.IsActive)
            .Select(sm => sm.Store!)
            .AsNoTracking()
            .ToListAsync();
    }

    // Check whether manager has access to requested store
    public async Task<bool> HasStoreAccessAsync(int userId, int storeId)
    {
        return await _context.StoreManagers
            .AnyAsync(sm => sm.UserId == userId &&
                            sm.StoreId == storeId &&
                            sm.Store!.IsActive);
    }
}

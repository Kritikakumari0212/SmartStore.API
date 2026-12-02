
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartStore.API.Interfaces;
using SmartStore.API.Models.DTOs;
using SmartStore.API.Services;

namespace SmartStore.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class InventoryController : ControllerBase
    {
        private readonly IInventoryService _service;
        private readonly StoreAuthorizationService _storeAuthorization;

        public InventoryController(
            IInventoryService service,
            StoreAuthorizationService storeAuthorization)
        {
            _service = service;
            _storeAuthorization = storeAuthorization;
        }

        // ADMIN: Get all inventory
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _service.GetAllAsync());
        }

        // ADMIN: Get inventory by ID
        [HttpGet("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id);

            if (result == null)
                return NotFound(new { message = "Inventory not found." });

            return Ok(result);
        }

        // ADMIN: Get inventory by store
        [HttpGet("store/{storeId:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetByStore(int storeId)
        {
            return Ok(await _service.GetByStoreAsync(storeId));
        }

        // ADMIN: Get low stock
        [HttpGet("low-stock")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetLowStock(
            [FromQuery] int? storeId)
        {
            return Ok(await _service.GetLowStockAsync(storeId));
        }

        // ADMIN: Add inventory
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Add(InventoryCreateDto dto)
        {
            await _service.AddAsync(dto);

            return Ok(new
            {
                message = "Inventory added successfully."
            });
        }

        // ADMIN: Update inventory
        [HttpPut]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(InventoryUpdateDto dto)
        {
            await _service.UpdateAsync(dto);

            return Ok(new
            {
                message = "Inventory updated successfully."
            });
        }

        // ADMIN: Restock inventory
        [HttpPatch("restock")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Restock(InventoryRestockDto dto)
        {
            await _service.RestockAsync(dto);

            return Ok(new
            {
                message = "Stock restocked successfully."
            });
        }

        // ADMIN: Search and pagination
        [HttpGet("search")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Search(
            [FromQuery] InventorySearchDto dto)
        {
            var result = await _service.GetPagedAsync(dto);

            return Ok(result);
        }

        // MANAGER: View inventory of assigned store only
        [HttpGet("manager/store/{storeId:int}")]
        [Authorize(Roles = "Store Manager")]
        public async Task<IActionResult> GetManagerStoreInventory(int storeId)
        {
            var hasAccess = await _storeAuthorization.HasAccessAsync(
                User, storeId);

            if (!hasAccess)
            {
                return Forbid();
            }

            var inventory = await _service.GetByStoreAsync(storeId);

            return Ok(inventory);
        }

        // MANAGER: View low stock of assigned store only
        [HttpGet("manager/store/{storeId:int}/low-stock")]
        [Authorize(Roles = "Store Manager")]
        public async Task<IActionResult> GetManagerLowStock(int storeId)
        {
            var hasAccess = await _storeAuthorization.HasAccessAsync(
                User, storeId);

            if (!hasAccess)
            {
                return Forbid();
            }

            var inventory = await _service.GetLowStockAsync(storeId);

            return Ok(inventory);
        }
    }
}

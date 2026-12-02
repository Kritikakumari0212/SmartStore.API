
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartStore.API.Interfaces;
using SmartStore.API.Models.DTOs;

namespace SmartStore.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class InventoryController : ControllerBase
    {
        private readonly IInventoryService _service;

        public InventoryController(IInventoryService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _service.GetAllAsync());
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id);

            if (result == null)
                return NotFound(new { message = "Inventory not found." });

            return Ok(result);
        }

        [HttpGet("store/{storeId:int}")]
        public async Task<IActionResult> GetByStore(int storeId)
        {
            return Ok(await _service.GetByStoreAsync(storeId));
        }

        [HttpGet("low-stock")]
        public async Task<IActionResult> GetLowStock(
            [FromQuery] int? storeId)
        {
            return Ok(await _service.GetLowStockAsync(storeId));
        }

        [HttpPost]
        public async Task<IActionResult> Add(InventoryCreateDto dto)
        {
            await _service.AddAsync(dto);

            return Ok(new
            {
                message = "Inventory added successfully."
            });
        }

        [HttpPut]
        public async Task<IActionResult> Update(InventoryUpdateDto dto)
        {
            await _service.UpdateAsync(dto);

            return Ok(new
            {
                message = "Inventory updated successfully."
            });
        }

        [HttpPatch("restock")]
        public async Task<IActionResult> Restock(InventoryRestockDto dto)
        {
            await _service.RestockAsync(dto);

            return Ok(new
            {
                message = "Stock restocked successfully."
            });
        }
        [HttpGet("search")]
        public async Task<IActionResult> Search(
    [FromQuery] InventorySearchDto dto)
        {
            var result = await _service.GetPagedAsync(dto);

            return Ok(result);
        }
    }
}

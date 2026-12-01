using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartStore.API.Interfaces;
using SmartStore.API.Models.DTOs;

namespace SmartStore.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class StoreController : ControllerBase
    {
        private readonly IStoreService _service;

        public StoreController(IStoreService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var stores = await _service.GetAllAsync();

            return Ok(stores);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var store = await _service.GetByIdAsync(id);

            if (store == null)
            {
                return NotFound(new
                {
                    message = "Store not found."
                });
            }

            return Ok(store);
        }

        [HttpPost]
        public async Task<IActionResult> Add(StoreCreateDto dto)
        {
            await _service.AddAsync(dto);

            return Ok(new
            {
                message = "Store added successfully."
            });
        }

        [HttpPut]
        public async Task<IActionResult> Update(StoreUpdateDto dto)
        {
            var existingStore =
                await _service.GetByIdAsync(dto.StoreId);

            if (existingStore == null)
            {
                return NotFound(new
                {
                    message = "Store not found."
                });
            }

            await _service.UpdateAsync(dto);

            return Ok(new
            {
                message = "Store updated successfully."
            });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Deactivate(int id)
        {
            var existingStore = await _service.GetByIdAsync(id);

            if (existingStore == null)
            {
                return NotFound(new
                {
                    message = "Store not found."
                });
            }

            await _service.DeactivateAsync(id);

            return Ok(new
            {
                message = "Store deactivated successfully."
            });
        }
    }
}
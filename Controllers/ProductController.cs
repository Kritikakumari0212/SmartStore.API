using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartStore.API.Interfaces;
using SmartStore.API.Models.DTOs;

namespace SmartStore.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _service;

        public ProductController(IProductService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var products = await _service.GetAllAsync();

            return Ok(products);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var product = await _service.GetByIdAsync(id);

            if (product == null)
                return NotFound(new { message = "Product not found." });

            return Ok(product);
        }

        [HttpPost]
        public async Task<IActionResult> Add(ProductCreateDto dto)
        {
            await _service.AddAsync(dto);

            return Ok(new { message = "Product added successfully." });
        }

        [HttpPut]
        public async Task<IActionResult> Update(ProductUpdateDto dto)
        {
            var existingProduct = await _service.GetByIdAsync(dto.ProductId);

            if (existingProduct == null)
                return NotFound(new { message = "Product not found." });

            await _service.UpdateAsync(dto);

            return Ok(new { message = "Product updated successfully." });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Deactivate(int id)
        {
            var existingProduct = await _service.GetByIdAsync(id);

            if (existingProduct == null)
                return NotFound(new { message = "Product not found." });

            await _service.DeactivateAsync(id);

            return Ok(new { message = "Product deactivated successfully." });
        }
    }
}
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartStore.API.Interfaces;
using SmartStore.API.Models.DTOs;
using SmartStore.API.Services;

namespace SmartStore.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin,Store Manager")]
    public class POSBillingController : ControllerBase
    {
        private readonly IPOSBillingService _service;
        private readonly StoreAuthorizationService _storeAuthorization;

        public POSBillingController(
            IPOSBillingService service,
            StoreAuthorizationService storeAuthorization)
        {
            _service = service;
            _storeAuthorization = storeAuthorization;
        }

        [HttpGet("stores/{storeId:int}/cart")]
        public async Task<IActionResult> GetCartByStore(int storeId)
        {
            var userId = GetUserId();
            if (userId == null)
                return Unauthorized();

            if (storeId <= 0)
                return BadRequest(new { message = "Invalid StoreId." });

            if (!await _storeAuthorization.HasAccessAsync(User, storeId))
                return Forbid();

            var cart = await _service.GetActiveCartAsync(storeId, userId.Value);
            if (cart == null)
                return NotFound(new { message = "Active cart not found." });

            return Ok(cart);
        }

        [HttpPost("stores/{storeId:int}/cart")]
        public async Task<IActionResult> CreateCart(int storeId)
        {
            var userId = GetUserId();
            if (userId == null)
                return Unauthorized();

            if (storeId <= 0)
                return BadRequest(new { message = "Invalid StoreId." });

            if (!await _storeAuthorization.HasAccessAsync(User, storeId))
                return Forbid();

            var cart = await _service.CreateCartAsync(storeId, userId.Value);
            if (cart == null)
                return NotFound(new { message = "Store not found." });

            return CreatedAtAction(
                nameof(GetCartByStore),
                new { storeId },
                cart);
        }

        [HttpGet("carts/{cartId:int}")]
        public async Task<IActionResult> GetCart(int cartId)
        {
            var userId = GetUserId();
            if (userId == null)
                return Unauthorized();

            var cart = await _service.GetCartAsync(cartId, userId.Value);
            if (cart == null)
                return NotFound(new { message = "Active cart not found." });

            if (!await _storeAuthorization.HasAccessAsync(User, cart.StoreId))
                return Forbid();

            return Ok(cart);
        }

        [HttpPost("carts/{cartId:int}/items")]
        public async Task<IActionResult> AddCartItem(
            int cartId,
            AddCartItemDto dto)
        {
            var userId = GetUserId();
            if (userId == null)
                return Unauthorized();

            var cart = await _service.GetCartAsync(cartId, userId.Value);
            if (cart == null)
                return NotFound(new { message = "Active cart not found." });

            if (!await _storeAuthorization.HasAccessAsync(User, cart.StoreId))
                return Forbid();

            var updatedCart = await _service.AddCartItemAsync(
                cartId, userId.Value, dto);

            if (updatedCart == null)
                return NotFound(new { message = "Active cart not found." });

            return Ok(updatedCart);
        }

        [HttpPut("carts/{cartId:int}/items/{productId:int}")]
        public async Task<IActionResult> UpdateCartItem(
            int cartId,
            int productId,
            UpdateCartItemDto dto)
        {
            var userId = GetUserId();
            if (userId == null)
                return Unauthorized();

            var cart = await _service.GetCartAsync(cartId, userId.Value);
            if (cart == null)
                return NotFound(new { message = "Active cart not found." });

            if (!await _storeAuthorization.HasAccessAsync(User, cart.StoreId))
                return Forbid();

            var updatedCart = await _service.UpdateCartItemAsync(
                cartId, userId.Value, productId, dto);

            if (updatedCart == null)
                return NotFound(new { message = "Cart item not found." });

            return Ok(updatedCart);
        }

        [HttpDelete("carts/{cartId:int}/items/{productId:int}")]
        public async Task<IActionResult> RemoveCartItem(
            int cartId,
            int productId)
        {
            var userId = GetUserId();
            if (userId == null)
                return Unauthorized();

            var cart = await _service.GetCartAsync(cartId, userId.Value);
            if (cart == null)
                return NotFound(new { message = "Active cart not found." });

            if (!await _storeAuthorization.HasAccessAsync(User, cart.StoreId))
                return Forbid();

            var removed = await _service.RemoveCartItemAsync(
                cartId, userId.Value, productId);

            if (!removed)
                return NotFound(new { message = "Cart item not found." });

            return NoContent();
        }

        [HttpDelete("carts/{cartId:int}")]
        public async Task<IActionResult> DeleteCart(int cartId)
        {
            var userId = GetUserId();
            if (userId == null)
                return Unauthorized();

            var cart = await _service.GetCartAsync(cartId, userId.Value);
            if (cart == null)
                return NotFound(new { message = "Active cart not found." });

            if (!await _storeAuthorization.HasAccessAsync(User, cart.StoreId))
                return Forbid();

            var deleted = await _service.DeleteCartAsync(cartId, userId.Value);

            if (!deleted)
                return NotFound(new { message = "Active cart not found." });

            return NoContent();
        }

        [HttpPost("carts/{cartId:int}/checkout")]
        public async Task<IActionResult> Checkout(
            int cartId,
            CheckoutRequestDto dto)
        {
            var userId = GetUserId();
            if (userId == null)
                return Unauthorized();

            var cart = await _service.GetCartAsync(cartId, userId.Value);
            if (cart == null)
                return NotFound(new { message = "Active cart not found." });

            if (!await _storeAuthorization.HasAccessAsync(User, cart.StoreId))
                return Forbid();

            var invoice = await _service.CheckoutAsync(
                cartId, userId.Value, dto);

            return Ok(invoice);
        }

        [HttpGet("history")]
        public async Task<IActionResult> GetBillingHistory(
            [FromQuery] int? storeId)
        {
            if (storeId.HasValue && storeId.Value <= 0)
                return BadRequest(new { message = "Invalid StoreId." });

            if (!storeId.HasValue && !User.IsInRole("Admin"))
            {
                return BadRequest(new
                {
                    message = "StoreId is required for Store Managers."
                });
            }

            if (storeId.HasValue &&
                !await _storeAuthorization.HasAccessAsync(User, storeId.Value))
                return Forbid();

            return Ok(await _service.GetBillingHistoryAsync(storeId));
        }

        [HttpGet("invoices/{billId:int}")]
        public async Task<IActionResult> GetInvoice(int billId)
        {
            var invoice = await _service.GetInvoiceAsync(billId);
            if (invoice == null)
                return NotFound(new { message = "Invoice not found." });

            if (!await _storeAuthorization.HasAccessAsync(User, invoice.StoreId))
                return Forbid();

            return Ok(invoice);
        }

        private int? GetUserId()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(userId, out var id) ? id : null;
        }
    }
}

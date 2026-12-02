using Microsoft.AspNetCore.Mvc;
using SmartStore.API.Interfaces;
using SmartStore.API.Models.DTOs;
using Microsoft.AspNetCore.Authorization;

namespace SmartStore.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            var result = await _authService.RegisterAsync(dto);

            if (result == "Email already registered.")
            {
                return BadRequest(new { message = result });
            }

            return Ok(new { message = result });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var result = await _authService.LoginAsync(dto);

            if (result == null)
            {
                return Unauthorized(new
                {
                    message = "Invalid email or password."
                });
            }

            return Ok(result);
        }
        [HttpPost("create-manager")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateManager(CreateManagerDto dto)
        {
            var result = await _authService.CreateManagerAsync(dto);

            if (result == "Email already registered.")
            {
                return BadRequest(new { message = result });
            }

            return Ok(new { message = result });
        }
    }
}
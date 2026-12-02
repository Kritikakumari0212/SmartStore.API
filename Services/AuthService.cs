using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using SmartStore.API.Interfaces;
using SmartStore.API.Models.DTOs;
using SmartStore.API.Models.Entities;

namespace SmartStore.API.Services
{
    public class AuthService : IAuthService
    {
        private readonly IAuthRepository _repository;
        private readonly IConfiguration _configuration;
        private readonly PasswordHasher<User> _passwordHasher;

        public AuthService(
            IAuthRepository repository,
            IConfiguration configuration)
        {
            _repository = repository;
            _configuration = configuration;
            _passwordHasher = new PasswordHasher<User>();
        }

        public async Task<string> RegisterAsync(RegisterDto dto)
        {
            var existingUser =
                await _repository.GetUserByEmailAsync(dto.Email);

            if (existingUser != null)
            {
                return "Email already registered.";
            }

            var user = new User
            {
                FullName = dto.FullName,
                Email = dto.Email,
                RoleId = 3, // Customer
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            user.PasswordHash = _passwordHasher.HashPassword(
                user,
                dto.Password
            );

            await _repository.AddUserAsync(user);

            return "Registration successful.";
        }
        public async Task<string> CreateManagerAsync(CreateManagerDto dto)
        {
            var existingUser =
                await _repository.GetUserByEmailAsync(dto.Email);

            if (existingUser != null)
            {
                return "Email already registered.";
            }

            var manager = new User
            {
                FullName = dto.FullName,
                Email = dto.Email,
                RoleId = 2, // Store Manager
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            manager.PasswordHash = _passwordHasher.HashPassword(
                manager,
                dto.Password
            );

            await _repository.AddUserAsync(manager);

            return "Store Manager created successfully.";
        }

        public async Task<AuthResponseDto?> LoginAsync(LoginDto dto)
        {
            var user =
                await _repository.GetUserByEmailAsync(dto.Email);

            if (user == null || !user.IsActive || user.Role == null)
            {
                return null;
            }

            var result = _passwordHasher.VerifyHashedPassword(
                user,
                user.PasswordHash,
                dto.Password
            );

            if (result == PasswordVerificationResult.Failed)
            {
                return null;
            }

            string token = GenerateToken(user);

            return new AuthResponseDto
            {
                Token = token,
                FullName = user.FullName,
                Email = user.Email,
                Role = user.Role.RoleName
            };
        }

        private string GenerateToken(User user)
        {
            var claims = new[]
            {
                new Claim(
                    ClaimTypes.NameIdentifier,
                    user.UserId.ToString()
                ),
                new Claim(ClaimTypes.Name, user.FullName),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role!.RoleName)
            };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(
                    _configuration["Jwt:Key"]!
                )
            );

            var credentials = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256
            );

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(2),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
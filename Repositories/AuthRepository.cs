using Microsoft.EntityFrameworkCore;
using SmartStore.API.Data;
using SmartStore.API.Interfaces;
using SmartStore.API.Models.Entities;

namespace SmartStore.API.Repositories
{
    public class AuthRepository : IAuthRepository
    {
        private readonly AppDbContext _context;

        public AuthRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<User?> GetUserByEmailAsync(string email)
        {
            var users = await _context.Users
                .FromSqlInterpolated(
                    $"EXEC Kritika_Auth_GetUserByEmail @Email={email}"
                )
                .ToListAsync();

            var user = users.FirstOrDefault();

            if (user == null)
            {
                return null;
            }

            var roles = await _context.Roles
                .FromSqlInterpolated(
                    $"EXEC Kritika_Role_GetById @RoleId={user.RoleId}"
                )
                .ToListAsync();

            user.Role = roles.FirstOrDefault();

            return user;
        }

        public async Task AddUserAsync(User user)
        {
            await _context.Database.ExecuteSqlInterpolatedAsync(
                $@"EXEC Kritika_Auth_RegisterUser
                    @FullName = {user.FullName},
                    @Email = {user.Email},
                    @PasswordHash = {user.PasswordHash},
                    @RoleId = {user.RoleId}"
            );
        }
    }
}
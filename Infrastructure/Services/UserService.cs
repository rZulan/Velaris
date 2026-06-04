using Application.Common.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services
{
    public class UserService : IUserService
    {
        private readonly AppDbContext _context;

        public UserService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<string>> GetUserPermissionsAsync(int userId)
        {
            var user = await _context.Users
                .Include(u => u.UserRoles!)
                    .ThenInclude(ur => ur.Role)
                        .ThenInclude(r => r.RolePermissions!)
                            .ThenInclude(rp => rp.Permission)
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null)
                return [];

            var permissions = user.UserRoles!
                .SelectMany(ur => ur.Role.RolePermissions!)
                .Select(rp => rp.Permission.Name)
                .Distinct()
                .ToList();

            return permissions;
        }
    }
}

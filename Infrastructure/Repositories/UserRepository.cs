using Application.Common.Interfaces;
using Application.Common.MiscModels;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;
        public UserRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<User>> GetAllAsync(PaginationParams paginationParams, ActiveParams activeParams, SearchParams searchParams, bool includePermissions)
        {
            IQueryable<User> query = _context.Users.AsQueryable();

            if (includePermissions)
            {
                query = query
                    .Include(u => u.UserRoles!)
                        .ThenInclude(ur => ur.Role)
                            .ThenInclude(r => r.RolePermissions!)
                                .ThenInclude(rp => rp.Permission);
            }
            else
            {
                query = query
                    .Include(u => u.UserRoles!)
                        .ThenInclude(ur => ur.Role);
            }

            if (activeParams.IsActive is not null)
            {
                query = query.Where(r => r.IsActive == activeParams.IsActive);
            }

            if (!string.IsNullOrWhiteSpace(searchParams.SearchTerm))
            {
                string searchTerm = searchParams.SearchTerm.Trim().ToLower();
                query = query.Where(r =>
                    r.Username.ToLower().Contains(searchTerm) ||
                    r.EmployeeId.ToLower().Contains(searchTerm) ||
                    r.FirstName.ToLower().Contains(searchTerm) ||
                    r.MiddleName!.ToLower().Contains(searchTerm) ||
                    r.LastName.ToLower().Contains(searchTerm)
                );
            }

            if (paginationParams.UsePagination)
            {
                query = query
                    .Skip((paginationParams.PageNumber - 1) * paginationParams.PageSize)
                    .Take(paginationParams.PageSize);
            }

            return await query.ToListAsync();
        }


        public async Task<int> GetTotalCountAsync(ActiveParams activeParams, SearchParams searchParams)
        {
            IQueryable<User> query = _context.Users.AsQueryable();

            if (activeParams.IsActive is not null)
            {
                query = query.Where(r => r.IsActive == activeParams.IsActive);
            }

            if (!string.IsNullOrWhiteSpace(searchParams.SearchTerm))
            {
                string searchTerm = searchParams.SearchTerm.Trim().ToLower();
                query = query.Where(r =>
                    r.Username.ToLower().Contains(searchTerm)
                );
            }

            return await query.CountAsync();
        }

        public Task<User?> GetByIdAsync(int id, bool includePermissions)
        {
            IQueryable<User> query = _context.Users.AsQueryable();

            if (includePermissions)
            {
                query = query
                    .Include(u => u.UserRoles!)
                        .ThenInclude(ur => ur.Role)
                            .ThenInclude(r => r.RolePermissions!)
                                .ThenInclude(rp => rp.Permission);
            }
            else
            {
                query = query
                    .Include(u => u.UserRoles!)
                        .ThenInclude(ur => ur.Role);
            }

            return query
                .FirstOrDefaultAsync(u => u.Id == id);
        }

        public Task<User?> GetByUsernameAsync(string username, bool includePermissions)
        {
            IQueryable<User> query = _context.Users.AsQueryable();

            if (includePermissions)
            {
                query = query
                    .Include(u => u.UserRoles!)
                        .ThenInclude(ur => ur.Role)
                            .ThenInclude(r => r.RolePermissions!)
                                .ThenInclude(rp => rp.Permission);
            }
            else
            {
                query = query
                    .Include(u => u.UserRoles!)
                        .ThenInclude(ur => ur.Role);
            }

            return query
                .FirstOrDefaultAsync(u => u.Username == username);
        }

        public Task<User?> GetByEmployeeIdAsync(string employeePrefix, string employeeId, bool includePermissions)
        {
            IQueryable<User> query = _context.Users.AsQueryable();

            if (includePermissions)
            {
                query = query
                    .Include(u => u.UserRoles!)
                        .ThenInclude(ur => ur.Role)
                            .ThenInclude(r => r.RolePermissions!)
                                .ThenInclude(rp => rp.Permission);
            }
            else
            {
                query = query
                    .Include(u => u.UserRoles!)
                        .ThenInclude(ur => ur.Role);
            }

            return query
                .FirstOrDefaultAsync(u => u.EmployeePrefix == employeePrefix && u.EmployeeId == employeeId);
        }

        public async Task AddAsync(User permission)
        {
            await _context.Users.AddAsync(permission);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(User permission)
        {
            _context.Users.Update(permission);
            await _context.SaveChangesAsync();
        }

        public async Task<List<User>> GetAllConsolidatorsForCategory(int categoryId)
        {
            var category = await _context.Categories
                .FirstOrDefaultAsync(c => c.Id == categoryId);

            if (category == null)
            {
                return [];
            }

            string permissionName = $"{category.Name}";

            var users = await _context.Users
                .Where(u => u.UserRoles!
                    .Any(ur => ur.Role.RolePermissions!
                        .Any(rp => rp.Permission.Name == permissionName)))
                .ToListAsync();

            return users;
        }

        public async Task<UserDuplicateParams> CheckDuplicateAsync(int id, string username, string employeePrefix, string employeeId)
        {
            var duplicateParams = new UserDuplicateParams
            {
                UsernameDuplicate = await _context.Users.AnyAsync(u => u.Username == username && u.Id != id),
                EmployeeIdDuplicate = await _context.Users.AnyAsync(u => u.EmployeeId == employeeId && u.EmployeePrefix == employeePrefix && u.Id != id),
            };

            return duplicateParams;
        }
    }
}

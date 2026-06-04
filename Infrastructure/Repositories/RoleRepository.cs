using Application.Common.Interfaces;
using Application.Common.MiscModels;
using Domain.Entities.Setup;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class RoleRepository : IRoleRepository
    {
        private readonly AppDbContext _context;
        public RoleRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Role>> GetAllAsync(PaginationParams paginationParams, ActiveParams activeParams, SearchParams searchParams)
        {
            IQueryable<Role> query = _context.Roles
                .Include(r => r.RolePermissions!)
                    .ThenInclude(rp => rp.Permission)
                .AsQueryable();

            if (activeParams.IsActive != null)
            {
                query = query.Where(r => r.IsActive == activeParams.IsActive);
            }

            if (!string.IsNullOrWhiteSpace(searchParams.SearchTerm))
            {
                string searchTerm = searchParams.SearchTerm.Trim().ToLower();
                query = query.Where(r =>
                    r.Name.ToLower().Contains(searchTerm) ||
                    r.Code.ToLower().Contains(searchTerm)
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
            IQueryable<Role> query = _context.Roles
                .Include(r => r.RolePermissions!)
                    .ThenInclude(rp => rp.Permission)
                .AsQueryable();

            if (activeParams.IsActive is not null)
            {
                query = query.Where(r => r.IsActive == activeParams.IsActive);
            }

            if (!string.IsNullOrWhiteSpace(searchParams.SearchTerm))
            {
                string searchTerm = searchParams.SearchTerm.Trim().ToLower();
                query = query.Where(r =>
                    r.Name.ToLower().Contains(searchTerm) ||
                    r.Code.ToLower().Contains(searchTerm)
                );
            }

            return await query.CountAsync();
        }

        public Task<Role?> GetByIdAsync(int id)
        {
            return _context.Roles
                .Include(r => r.RolePermissions!)
                    .ThenInclude(rp => rp.Permission)
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task AddAsync(Role role)
        {
            await _context.Roles.AddAsync(role);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Role role)
        {
            _context.Roles.Update(role);
            await _context.SaveChangesAsync();
        }

        public async Task<SetupDuplicateParams> CheckDuplicateAsync(int id, string code, string name)
        {
            var duplicateParams = new SetupDuplicateParams
            {
                CodeDuplicate = await _context.Roles.AnyAsync(r => r.Code.ToLower() == code.ToLower() && r.Id != id),
                NameDuplicate = await _context.Roles.AnyAsync(r => r.Name.ToLower() == name.ToLower() && r.Id != id)
            };

            return duplicateParams;
        }
    }
}

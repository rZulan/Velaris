using Application.Common.Interfaces;
using Application.Common.MiscModels;
using Domain.Entities.Setup;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class PermissionRepository : IPermissionRepository
    {
        private readonly AppDbContext _context;
        public PermissionRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Permission>> GetAllAsync(PaginationParams paginationParams, ActiveParams activeParams, SearchParams searchParams)
        {
            IQueryable<Permission> query = _context.Permissions.AsQueryable();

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
            IQueryable<Permission> query = _context.Permissions.AsQueryable();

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

        public Task<Permission?> GetByIdAsync(int id)
        {
            return _context.Permissions.FindAsync(id).AsTask();
        }

        public async Task AddAsync(Permission permission)
        {
            await _context.Permissions.AddAsync(permission);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Permission permission)
        {
            _context.Permissions.Update(permission);
            await _context.SaveChangesAsync();
        }

        public async Task<PermissionDuplicateParams> CheckDuplicateAsync(int id, string code, string name)
        {
            var existingParams = new PermissionDuplicateParams
            {
                CodeDuplicate = await _context.Permissions.AnyAsync(p => p.Code == code && p.Id != id),
                NameDuplicate = await _context.Permissions.AnyAsync(p => p.Name == name && p.Id != id)
            };

            return existingParams;
        }
    }
}

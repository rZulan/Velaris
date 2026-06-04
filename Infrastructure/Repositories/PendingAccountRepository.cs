using Application.Common.Interfaces;
using Application.Common.MiscModels;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class PendingAccountRepository : IPendingAccountRepository
    {
        private readonly AppDbContext _context;
        public PendingAccountRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<PendingAccount>> GetAllAsync(PaginationParams paginationParams, ActiveParams activeParams, SearchParams searchParams)
        {
            IQueryable<PendingAccount> query = _context.PendingAccounts.AsQueryable();

            if (activeParams.IsActive != null)
            {
                query = query.Where(r => r.IsActive == activeParams.IsActive);
            }

            if (!string.IsNullOrWhiteSpace(searchParams.SearchTerm))
            {
                string searchTerm = searchParams.SearchTerm.Trim().ToLower();
                query = query.Where(r =>
                    r.Username.ToLower().Contains(searchTerm) ||
                    r.EmployeePrefix.ToLower().Contains(searchTerm) ||
                    r.EmployeeId.ToLower().Contains(searchTerm)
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
            IQueryable<PendingAccount> query = _context.PendingAccounts.AsQueryable();

            if (activeParams.IsActive is not null)
            {
                query = query.Where(r => r.IsActive == activeParams.IsActive);
            }

            if (!string.IsNullOrWhiteSpace(searchParams.SearchTerm))
            {
                string searchTerm = searchParams.SearchTerm.Trim().ToLower();
                query = query.Where(r =>
                    r.Username.ToLower().Contains(searchTerm) ||
                    r.EmployeePrefix.ToLower().Contains(searchTerm) ||
                    r.EmployeeId.ToLower().Contains(searchTerm)
                );
            }

            return await query.CountAsync();
        }

        public Task<PendingAccount?> GetByIdAsync(int id)
        {
            return _context.PendingAccounts.FindAsync(id).AsTask();
        }

        public Task<PendingAccount?> GetByEmployeeIdAsync(string employeePrefix, string employeeId)
        {
            IQueryable<PendingAccount> query = _context.PendingAccounts.AsQueryable();

            return query
                .FirstOrDefaultAsync(u => u.EmployeePrefix == employeePrefix && u.EmployeeId == employeeId);
        }

        public async Task AddAsync(PendingAccount pendingAccount)
        {
            await _context.PendingAccounts.AddAsync(pendingAccount);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(PendingAccount pendingAccount)
        {
            _context.PendingAccounts.Update(pendingAccount);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(PendingAccount pendingAccount)
        {
            _context.PendingAccounts.Remove(pendingAccount);
            await _context.SaveChangesAsync();
        }

        public async Task<PendingAccountDuplicateParams> CheckDuplicateAsync(int id, string username, string employeePrefix, string employeeId)
        {
            var existingParams = new PendingAccountDuplicateParams
            {
                UsernameDuplicate = await _context.PendingAccounts.AnyAsync(p => p.Username == username && p.Id != id),
                EmployeeIdDuplicate = await _context.PendingAccounts.AnyAsync(p => p.EmployeePrefix == employeePrefix && p.EmployeeId == employeeId && p.Id != id)
            };

            return existingParams;
        }
    }
}

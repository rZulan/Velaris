using Application.Common.Interfaces;
using Application.Common.MiscModels;
using Domain.Entities.Syncs;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class SedarApiRepository : ISedarApiRepository
    {
        private readonly AppDbContext _context;
        public SedarApiRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Sedar>> GetAllAsync(PaginationParams paginationParams, SearchParams searchParams)
        {
            IQueryable<Sedar> query = _context.Sedars.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchParams.SearchTerm))
            {
                string searchTerm = searchParams.SearchTerm.Trim().ToLower();
                query = query.Where(r =>
                    r.FirstName.ToLower().Contains(searchTerm) ||
                    r.MiddleName.ToLower().Contains(searchTerm) ||
                    r.LastName.ToLower().Contains(searchTerm) ||
                    r.Suffix.ToLower().Contains(searchTerm) ||
                    r.Position.ToLower().Contains(searchTerm) ||
                    r.DepartmentName.ToLower().Contains(searchTerm) ||
                    r.CompanyName.ToLower().Contains(searchTerm) ||
                    r.PayGroup.ToLower().Contains(searchTerm)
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


        public async Task<int> GetTotalCountAsync(SearchParams searchParams)
        {
            IQueryable<Sedar> query = _context.Sedars.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchParams.SearchTerm))
            {
                string searchTerm = searchParams.SearchTerm.Trim().ToLower();
                query = query.Where(r =>
                    r.FirstName.ToLower().Contains(searchTerm) ||
                    r.MiddleName.ToLower().Contains(searchTerm) ||
                    r.LastName.ToLower().Contains(searchTerm) ||
                    r.Suffix.ToLower().Contains(searchTerm) ||
                    r.Position.ToLower().Contains(searchTerm) ||
                    r.DepartmentName.ToLower().Contains(searchTerm) ||
                    r.CompanyName.ToLower().Contains(searchTerm) ||
                    r.PayGroup.ToLower().Contains(searchTerm)
                );
            }

            return await query.CountAsync();
        }

        public Task<Sedar?> GetByIdAsync(int id)
        {
            return _context.Sedars.FindAsync(id).AsTask();
        }

        public Task<Sedar?> GetByEmployeeIdAsync(string employeePrefix, string employeeId)
        {
            return _context.Sedars
                .FirstOrDefaultAsync(s => s.EmployeePrefix == employeePrefix && s.EmployeeId == employeeId);
        }

        public async Task SyncAsync(IEnumerable<Sedar> sedars)
        {
            await _context.Database.ExecuteSqlRawAsync("TRUNCATE TABLE Sedars");
            _context.ChangeTracker.Clear();

            await _context.Sedars.AddRangeAsync(sedars);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Sedar sedar)
        {
            _context.Sedars.Update(sedar);
            await _context.SaveChangesAsync();
        }
    }
}

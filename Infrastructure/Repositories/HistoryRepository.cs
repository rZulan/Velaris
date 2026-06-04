using Application.Common.Interfaces;
using Application.Common.MiscModels;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class HistoryRepository : IHistoryRepository
    {
        private readonly AppDbContext _context;
        public HistoryRepository(AppDbContext context)
        {
            _context = context;
        }

        public IQueryable<History> AsQueryable()
        {
            return _context.Histories.AsQueryable();
        }

        public async Task<IEnumerable<History>> GetAllAsync(PaginationParams paginationParams, ActiveParams activeParams, SearchParams searchParams, string? EmployeeIdNumber, int? RecordId, int? DeductionId, int? year, int? month, bool? period)
        {

            IQueryable<History> query = _context.Histories
                    .AsQueryable()
                    .OrderByDescending(h => h.DateCreated);

            if (!string.IsNullOrWhiteSpace(EmployeeIdNumber))
            {
                query = query.Where(r => r.EmployeeIdNumber == EmployeeIdNumber);
            }

            if (RecordId != null)
            {
                query = query.Where(r => r.RecordId == RecordId);
            }

            if (DeductionId != null)
            {
                query = query.Where(r => r.DeductionId == DeductionId);
            }

            if (activeParams.IsActive is not null)
            {
                query = query.Where(r => r.IsActive == activeParams.IsActive);
            }

            if (year != null && month != null && period != null)
            {
                query = query.Where(r => r.Record.RecordList.CutOff.Year == year && r.Record.RecordList.CutOff.Month == month && r.Record.RecordList.CutOff.Period == period);
            }
            else if (year != null && month != null && period == null)
            {
                query = query.Where(r => r.Record.RecordList.CutOff.Year == year && r.Record.RecordList.CutOff.Month == month);
            }

            if (!string.IsNullOrWhiteSpace(searchParams.SearchTerm))
            {
                string searchTerm = searchParams.SearchTerm.Trim().ToLower();
                query = query.Where(h =>
                    h.Action.ToLower().Contains(searchTerm) ||
                    h.UserFullName.ToLower().Contains(searchTerm)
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

        public async Task<int> GetTotalCountAsync(ActiveParams activeParams, SearchParams searchParams, string? EmployeeIdNumber, int? RecordId, int? DeductionId, int? Year, int? Month, bool? Period)
        {
            IQueryable<History> query = _context.Histories
                    .AsQueryable();

            if (!string.IsNullOrWhiteSpace(EmployeeIdNumber))
            {
                query = query.Where(r => r.EmployeeIdNumber == EmployeeIdNumber);
            }

            if (RecordId != null)
            {
                query = query.Where(r => r.RecordId == RecordId);
            }

            if (DeductionId != null)
            {
                query = query.Where(r => r.DeductionId == DeductionId);
            }

            if (activeParams.IsActive != null)
            {
                query = query.Where(r => r.IsActive == activeParams.IsActive);
            }

            if (Year != null && Month != null && Period != null)
            {
                query = query.Where(r => r.Record.RecordList.CutOff.Year == Year && r.Record.RecordList.CutOff.Month == Month && r.Record.RecordList.CutOff.Period == Period);
            }

            if (!string.IsNullOrWhiteSpace(searchParams.SearchTerm))
            {
                string searchTerm = searchParams.SearchTerm.Trim().ToLower();
                query = query.Where(h =>
                    h.Action.ToLower().Contains(searchTerm) ||
                    h.UserFullName.ToLower().Contains(searchTerm)
                );
            }

            return await query.CountAsync();
        }

        public async Task<History?> GetByIdAsync(int id)
        {
            IQueryable<History> query = _context.Histories
                    .AsQueryable();

            return await query.FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task AddAsync(History entity)
        {
            await _context.Histories.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(History entity)
        {
            _context.Histories.Update(entity);
            await _context.SaveChangesAsync();
        }
    }
}

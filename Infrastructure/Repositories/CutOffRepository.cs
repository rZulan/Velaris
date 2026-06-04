using Application.Common.Interfaces;
using Application.Common.MiscModels;
using Domain.Entities.Setup;
using Domain.Helpers;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class CutOffRepository : ICutOffRepository
    {
        private readonly AppDbContext _context;
        public CutOffRepository(AppDbContext context)
        {
            _context = context;
        }

        public IQueryable<CutOff> AsQueryable()
        {
            return _context.CutOffs.AsQueryable();
        }

        public async Task<IEnumerable<CutOff>> GetAllAsync(PaginationParams paginationParams, ActiveParams activeParams, SearchParams searchParams, int year)
        {

            IQueryable<CutOff> query = _context.CutOffs
                    .Include(c => c.RecordLists)
                    .AsQueryable();

            if (year > 0)
            {
                query = query.Where(c => c.Year == year);
            }

            if (activeParams.IsActive != null)
            {
                query = query.Where(r => r.IsActive == activeParams.IsActive);
            }

            if (!string.IsNullOrWhiteSpace(searchParams.SearchTerm))
            {
                string searchTerm = searchParams.SearchTerm.Trim().ToLower();
                query = query.Where(r =>
                    r.Name.ToLower().Contains(searchTerm)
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

        public async Task<int> GetTotalCountAsync(ActiveParams activeParams, SearchParams searchParams, int year)
        {
            IQueryable<CutOff> query = _context.CutOffs
                    .AsQueryable();

            if (year > 0)
            {
                query = query.Where(c => c.Year == year);
            }

            if (activeParams.IsActive is not null)
            {
                query = query.Where(r => r.IsActive == activeParams.IsActive);
            }

            if (!string.IsNullOrWhiteSpace(searchParams.SearchTerm))
            {
                string searchTerm = searchParams.SearchTerm.Trim().ToLower();
                query = query.Where(r =>
                    r.Name.ToLower().Contains(searchTerm)
                );
            }

            return await query.CountAsync();
        }

        public async Task<CutOff?> GetByIdAsync(int id)
        {
            IQueryable<CutOff> query = _context.CutOffs
                    .Include(c => c.RecordLists)
                    .AsQueryable();

            return await query.FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<bool> CanEditAsync(int cutOffId)
        {
            var cutOff = await _context.CutOffs
                    .FirstOrDefaultAsync(c => c.Id == cutOffId);

            if (cutOff == null)
            {
                return false;
            }

            var now = TimeHelper.NowGmt8;

            var prevYear = now.Year;
            var prevMonth = now.Month;
            var prevPeriod = now.Day > 15;

            if (prevPeriod)
            {
                prevPeriod = false;
            }
            else
            {
                prevPeriod = true;
                prevMonth--;

                if (prevMonth == 0)
                {
                    prevMonth = 12;
                    prevYear--;
                }
            }

            int GetCutoffValue(int year, int month, bool? period)
            {
                int periodNumber = period == true ? 1 : 0;
                return year * 1000 + month * 10 + periodNumber;
            }

            var requested = GetCutoffValue(cutOff.Year, cutOff.Month, cutOff.Period);
            var immediatePrevious = GetCutoffValue(prevYear, prevMonth, prevPeriod);

            if (requested < immediatePrevious)
            {
                return false;
            }

            return true;
        }

        public async Task<CutOff?> GetByDateAsync(int year, int month, bool? period)
        {
            IQueryable<CutOff> query = _context.CutOffs
                    .Include(c => c.RecordLists)
                    .AsQueryable();

            return await query.FirstOrDefaultAsync(c => c.Year == year && c.Month == month && c.Period == period);
        }

        public async Task<List<CutOff>> GetByYearAsync(int year)
        {
            IQueryable<CutOff> query = _context.CutOffs
                    .Where(c => c.IsActive && c.Year == year)
                    .AsNoTracking()
                    .AsQueryable();

            return await query.ToListAsync();
        }

        public async Task AddAsync(CutOff entity)
        {
            await _context.CutOffs.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(CutOff entity)
        {
            _context.CutOffs.Update(entity);
            await _context.SaveChangesAsync();
        }

        public async Task<SetupDuplicateParams> CheckDuplicateAsync(int id, string name)
        {
            var existingParams = new SetupDuplicateParams
            {
                NameDuplicate = await _context.CutOffs.AnyAsync(c => c.Name.ToLower() == name.ToLower() && c.Id != id)
            };

            return existingParams;
        }
    }
}

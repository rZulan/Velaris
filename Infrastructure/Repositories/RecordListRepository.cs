using Application.Common.Interfaces;
using Application.Common.MiscModels;
using Domain.Entities;
using Domain.Entities.Setup;
using Domain.Helpers;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class RecordListRepository : IRecordListRepository
    {
        private readonly AppDbContext _context;
        public RecordListRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<RecordList>> GetAllAsync(int categoryId, PaginationParams paginationParams, ActiveParams activeParams, SearchParams searchParams, bool? isUploaded, bool? isDummy)
        {
            IQueryable<RecordList> query = _context.RecordLists
                .Include(rl => rl.Records)
                .Include(rl => rl.Category)
                .Include(rl => rl.CutOff)
                .Include(rl => rl.Consolidator)
                .AsQueryable();

            if (categoryId > 0)
            {
                query = query.Where(rl => rl.CategoryId == categoryId);
            }

            if (activeParams.IsActive != null)
            {
                query = query.Where(r => r.IsActive == activeParams.IsActive);
            }

            if (isUploaded != null)
            {
                if (isUploaded == true)
                {
                    query = query.Where(rl => rl.Records.Any(r => r.Deductions.Any(d => d.IsActive)) == true);
                }
                else if (isUploaded == false)
                {
                    query = query.Where(rl => rl.Records.Any(r => r.Deductions.Any(d => d.IsActive)) == false);
                }
            }

            if (isDummy != null)
            {
                query = query.Where(r => r.IsDummy == isDummy);
            }

            if (!string.IsNullOrWhiteSpace(searchParams.SearchTerm))
            {
                string searchTerm = searchParams.SearchTerm.Trim().ToLower();
                query = query.Where(r =>
                    r.FileName.ToLower().Contains(searchTerm)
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

        public async Task<int> GetTotalCountAsync(int categoryId, ActiveParams activeParams, SearchParams searchParams, bool? isUploaded, bool? isDummy)
        {
            IQueryable<RecordList> query = _context.RecordLists
                .Include(rl => rl.Records)
                .Include(rl => rl.Category)
                .Include(rl => rl.CutOff)
                .Include(rl => rl.Consolidator)
                .AsQueryable();

            if (categoryId > 0)
            {
                query = query.Where(rl => rl.CategoryId == categoryId);
            }

            if (activeParams.IsActive != null)
            {
                query = query.Where(r => r.IsActive == activeParams.IsActive);
            }

            if (isUploaded != null)
            {
                if (isUploaded == true)
                {
                    query = query.Where(rl => rl.Records.Any(r => r.Deductions.Any(d => d.IsActive)) == true);
                }
                else if (isUploaded == false)
                {
                    query = query.Where(rl => rl.Records.Any(r => r.Deductions.Any(d => d.IsActive)) == false);
                }
            }

            if (isDummy != null)
            {
                query = query.Where(r => r.IsDummy == isDummy);
            }

            if (!string.IsNullOrWhiteSpace(searchParams.SearchTerm))
            {
                string searchTerm = searchParams.SearchTerm.Trim().ToLower();
                query = query.Where(r =>
                    r.FileName.ToLower().Contains(searchTerm)
                );
            }

            return await query.CountAsync();
        }

        public Task<RecordList?> GetByIdAsync(int id)
        {
            return _context.RecordLists
                .Include(rl => rl.Records)
                .Include(rl => rl.Category)
                .Include(rl => rl.CutOff)
                .Include(rl => rl.Consolidator)
                .FirstOrDefaultAsync(rl => rl.Id == id);
        }

        public Task<RecordList?> GetLatestByCategoryId(int categoryId)
        {
            return _context.RecordLists
                .Include(rl => rl.Records)
                .Where(rl => rl.IsActive && rl.CategoryId == categoryId)
                .OrderByDescending(rl => rl.DateUploaded)
                .FirstOrDefaultAsync();
        }

        public Task<RecordList?> GetLatestByCategoryIdAndCutOff(int categoryId, CutOff cutOff)
        {
            return _context.RecordLists
                .Include(rl => rl.Records)
                .Where(rl => rl.IsActive && rl.CategoryId == categoryId && rl.CutOffId == cutOff.Id)
                .OrderByDescending(rl => rl.DateUploaded)
                .FirstOrDefaultAsync();
        }

        public async Task<List<RecordList>> GetLatestByYearCategoryAndConsolidatorAsync(int year, int categoryId, int consolidatorId)
        {
            return await _context.RecordLists
                .Include(rl => rl.Records)
                    .ThenInclude(r => r.Deductions)
                .Where(rl =>
                    rl.IsActive &&
                    rl.CategoryId == categoryId &&
                    rl.ConsolidatorId == consolidatorId &&
                    rl.CutOff.Year == year)
                .GroupBy(rl => rl.CutOffId)
                .Select(g => g
                    .OrderByDescending(x => x.DateUploaded)
                    .First())
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<bool> CanUploadAsync(int categoryId)
        {
            var now = TimeHelper.NowGmt8;

            var Year = now.Year;
            var Month = now.Month;
            var Period = false;

            if (now.Day > 15)
            {
                Period = false;
            }
            else
            {
                Period = true;
                Month--;

                if (Month == 0)
                {
                    Month = 12;
                    Year--;
                }
            }

            var currentCutOff = await _context.CutOffs
                .Where(c => c.IsActive == true && c.Month == Month && c.Year == Year && c.Period == Period)
                .FirstOrDefaultAsync();

            if (currentCutOff == null)
            {
                return false;
            }

            if (currentCutOff.IsExported)
            {
                return false;
            }

            bool isInUploadWindow = currentCutOff.Period switch
            {
                false => now.Month == currentCutOff.Month && now.Day > 15 && now.Day <= 15 + currentCutOff.UploadWindow,
                true => now.Month == currentCutOff.Month + 1 && now.Day >= 1 && now.Day < 1 + currentCutOff.UploadWindow,
                _ => false
            };

            if (!isInUploadWindow)
            {
                return false;
            }

            var exists = await _context.RecordLists.AnyAsync(rl => rl.IsActive == true && rl.CategoryId == categoryId && rl.CutOffId == currentCutOff.Id);

            return !exists;
        }

        public async Task AddAsync(RecordList permission)
        {
            await _context.RecordLists.AddAsync(permission);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(RecordList permission)
        {
            _context.RecordLists.Update(permission);
            await _context.SaveChangesAsync();
        }
    }
}

using Application.Common.Interfaces;
using Application.Common.MiscModels;
using Domain.Entities;
using Domain.Entities.Setup;
using Domain.Helpers;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class DeductionRepository : IDeductionRepository
    {
        private readonly AppDbContext _context;
        public DeductionRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Deduction>> GetAllAsync(PaginationParams paginationParams, ActiveParams activeParams, SearchParams searchParams, CutOff? cutOff)
        {
            IQueryable<Deduction> query = _context.Deductions
                .Include(d => d.Record)
                    .ThenInclude(r => r.Deductions)
                .Include(d => d.CutOff)
                .AsQueryable();

            if (activeParams.IsActive != null)
            {
                query = query.Where(r => r.IsActive == activeParams.IsActive);
            }

            if (cutOff != null)
            {
                query = query.Where(r => r.CutOff == cutOff);
            }

            if (!string.IsNullOrWhiteSpace(searchParams.SearchTerm))
            {
                string searchTerm = searchParams.SearchTerm.Trim().ToLower();
                query = query.Where(d =>
                    d.Amount.ToString().ToLower().Contains(searchTerm) ||
                    d.PendingRemarks.ToLower().Contains(searchTerm) ||
                    d.PendingReason.ToLower().Contains(searchTerm) ||
                    d.Record.IDNumber.ToLower().Contains(searchTerm) ||
                    d.Record.Name.ToLower().Contains(searchTerm)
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


        public async Task<int> GetTotalCountAsync(ActiveParams activeParams, SearchParams searchParams, CutOff? cutOff)
        {
            IQueryable<Deduction> query = _context.Deductions.AsQueryable();

            if (activeParams.IsActive != null)
            {
                query = query.Where(r => r.IsActive == activeParams.IsActive);
            }

            if (cutOff != null)
            {
                query = query.Where(r => r.CutOff == cutOff);
            }

            if (!string.IsNullOrWhiteSpace(searchParams.SearchTerm))
            {
                string searchTerm = searchParams.SearchTerm.Trim().ToLower();
                query = query.Where(d =>
                    d.Amount.ToString().ToLower().Contains(searchTerm) ||
                    d.PendingRemarks.ToLower().Contains(searchTerm) ||
                    d.PendingReason.ToLower().Contains(searchTerm) ||
                    d.Record.IDNumber.ToLower().Contains(searchTerm) ||
                    d.Record.Name.ToLower().Contains(searchTerm)
                );
            }

            return await query.CountAsync();
        }

        public Task<Deduction?> GetByIdAsync(int id)
        {
            IQueryable<Deduction> query = _context.Deductions
                .Include(d => d.Record)
                    .ThenInclude(r => r.Deductions)
                        .ThenInclude(d => d.CutOff)
                .Include(d => d.Record)
                    .ThenInclude(r => r.RecordList)
                        .ThenInclude(rl => rl.Records)
                            .ThenInclude(r => r.Deductions)
                                .ThenInclude(d => d.CutOff)
                .Include(d => d.CutOff)
                .AsQueryable();

            return query.FirstOrDefaultAsync(d => d.Id == id);
        }

        public Task<Deduction?> GetByRecordIdAsync(int recordId)
        {
            return _context.Deductions.FirstOrDefaultAsync(d => d.RecordId == recordId);
        }

        public Task<IEnumerable<Deduction>> GetAllByRecordIdAsync(int recordId)
        {
            return Task.FromResult(_context.Deductions.Where(d => d.RecordId == recordId).AsEnumerable());
        }

        public async Task AddAsync(Deduction permission)
        {
            await _context.Deductions.AddAsync(permission);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Deduction permission)
        {
            _context.Deductions.Update(permission);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> CanRollbackAsync(int deductionId)
        {
            var deduction = await _context.Deductions
                .Include(d => d.Record)
                    .ThenInclude(r => r.RecordList)
                        .ThenInclude(rl => rl.Records)
                            .ThenInclude(r => r.Deductions)
                                .ThenInclude(d => d.CutOff)
                .FirstOrDefaultAsync(d => d.Id == deductionId);

            if (deduction == null)
            {
                return false;
            }

            var relatedDeductions = deduction.Record.RecordList.Records
                .SelectMany(r => r.Deductions)
                .Where(d => d.CutOff != null && d.CutOff.IsExported)
                .ToList();

            if (relatedDeductions.Count != 0)
            {
                return false;
            }

            return true;
        }

        public async Task<bool> CanDeductAndExportAsync(int year, int month, bool period)
        {
            var cutOff = await _context.CutOffs
                .Include(c => c.RecordLists)
                .FirstOrDefaultAsync(c => c.Year == year && c.Month == month && c.Period == period);

            if (cutOff == null)
            {
                return false;
            }

            var now = TimeHelper.NowGmt8;

            var Year = now.Year;
            var Month = now.Month;
            var Period = now.Day > 15;

            if (Period == true)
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

            int requestedValue = (cutOff.Year * 100 + cutOff.Month) * 10 + (cutOff.Period == true ? 1 : 0);
            int previousValue = (Year * 100 + Month) * 10 + (Period == true ? 1 : 0);

            if (requestedValue > previousValue)
            {
                return false;
            }

            bool previousCutOffsWithoutExport = await _context.CutOffs
                .Where(c => (c.Year * 100 + c.Month) * 10 + (c.Period == true ? 1 : 0) < requestedValue)
                .AnyAsync(c => c.IsExported == false);

            if (previousCutOffsWithoutExport)
            {
                return false;
            }

            if (cutOff.IsExported)
            {
                return false;
            }

            if (cutOff.RecordLists == null || !cutOff.RecordLists.Any(rl => rl.IsActive))
            {
                return true;
            }

            var latestRecordList = cutOff.RecordLists
                .Where(rl => rl.IsActive)
                .OrderByDescending(rl => rl.DateCreated)
                .FirstOrDefault();

            if (latestRecordList == null)
            {
                return true;
            }

            var hasRecordWithoutDeduction = latestRecordList.Records
                .Where(r => r.IsActive)
                .Any(r => !r.Deductions.Any(d => d.IsActive));

            if (hasRecordWithoutDeduction)
            {
                return false;
            }

            return true;
        }

        public async Task<bool> CanExportAsync(int year, int month, bool period)
        {
            var cutOff = await _context.CutOffs
                .Include(c => c.RecordLists)
                .FirstOrDefaultAsync(c => c.Year == year && c.Month == month && c.Period == period);

            if (cutOff == null)
            {
                return false;
            }

            if (cutOff.IsExported)
            {
                return true;
            }

            return false;
        }

        public async Task<bool> CanMoveAsync(int deductionId)
        {
            var deduction = await _context.Deductions
                .Include(d => d.CutOff)
                .AsQueryable()
                .FirstOrDefaultAsync(d => d.Id == deductionId);

            if (deduction == null)
            {
                return false;
            }

            if (deduction.CutOff == null)
            {
                return false;
            }

            if (deduction.CutOff != null && deduction.CutOff.IsExported)
            {
                return false;
            }

            return true;
        }
    }
}

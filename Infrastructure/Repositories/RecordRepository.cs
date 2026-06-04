using Application.Common.Interfaces;
using Application.Common.MiscModels;
using Application.Features.Employee.DTOs;
using Application.Features.Users.Queries;
using Domain.Entities;
using Domain.Entities.Setup;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class RecordRepository : IRecordRepository
    {
        private readonly AppDbContext _context;
        public RecordRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Record>> GetAllAsync(PaginationParams paginationParams, ActiveParams activeParams, SearchParams searchParams, CutOff cutOff, bool? includeWithDeductions, string? employeePrefix, string? employeeId)
        {
            IQueryable<Record> query = _context.Records
                .Include(r => r.RecordList)
                    .ThenInclude(rl => rl.CutOff)
                .Include(r => r.Deductions)
                    .ThenInclude(d => d.CutOff)
                .Where(r => r.RecordList.IsActive == true)
                .AsQueryable();

            if (cutOff != null)
            {
                query = query.Where(r => r.RecordList.CutOffId == cutOff.Id);
            }

            if (includeWithDeductions == null || includeWithDeductions == false)
            {
                query = query.Where(r => !r.Deductions.Any(d => d.IsActive == true));
            }

            if (activeParams.IsActive != null)
            {
                query = query.Where(r => r.IsActive == activeParams.IsActive);
            }

            if (!string.IsNullOrEmpty(employeePrefix) && !string.IsNullOrEmpty(employeeId))
            {
                query = query.Where(r => r.IDNumber == string.Concat(employeePrefix, "-", employeeId));
            }

            if (!string.IsNullOrWhiteSpace(searchParams.SearchTerm))
            {
                string searchTerm = searchParams.SearchTerm.Trim().ToLower();
                query = query.Where(r =>
                    r.Name.ToLower().Contains(searchTerm) ||
                    r.IDNumber.ToLower().Contains(searchTerm) ||
                    r.StoreName.ToLower().Contains(searchTerm) ||
                    r.Remarks.ToLower().Contains(searchTerm) ||
                    r.Category.ToLower().Contains(searchTerm)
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

        public async Task<List<Record>> GetAllForExportAsync(CutOff cutOff)
        {
            IQueryable<Record> query = _context.Records
                .Include(r => r.RecordList)
                    .ThenInclude(r => r.CutOff)
                .Where(r => r.IsActive == true && r.RecordList.IsActive == true)
                .AsQueryable();

            query = query.Where(r => r.RecordList.CutOffId == cutOff.Id);

            return await query.ToListAsync();
        }


        public async Task<int> GetTotalCountAsync(ActiveParams activeParams, SearchParams searchParams, CutOff cutOff, bool? includeWithDeductions, string? employeePrefix, string? employeeId)
        {
            IQueryable<Record> query = _context.Records
                .Where(r => r.RecordList.IsActive == true)
                .AsQueryable();

            if (cutOff != null)
            {
                query = query.Where(r => r.RecordList.CutOffId == cutOff.Id);
            }

            if (includeWithDeductions == null || includeWithDeductions == false)
            {
                query = query.Where(r => !r.Deductions.Any(d => d.IsActive == true));
            }

            if (activeParams.IsActive is not null)
            {
                query = query.Where(r => r.IsActive == activeParams.IsActive);
            }

            if (!string.IsNullOrEmpty(employeePrefix) && !string.IsNullOrEmpty(employeeId))
            {
                query = query.Where(r => r.IDNumber == string.Concat(employeePrefix, "-", employeeId));
            }

            if (!string.IsNullOrWhiteSpace(searchParams.SearchTerm))
            {
                string searchTerm = searchParams.SearchTerm.Trim().ToLower();

                query = query.Where(r =>
                    r.Name.ToLower().Contains(searchTerm) ||
                    r.IDNumber.ToLower().Contains(searchTerm) ||
                    r.StoreName.ToLower().Contains(searchTerm) ||
                    r.Remarks.ToLower().Contains(searchTerm) ||
                    r.Category.ToLower().Contains(searchTerm)
                );
            }

            return await query.CountAsync();
        }

        public async Task<int> GetTotalEmployeeCountAsync(ActiveParams activeParams, SearchParams searchParams)
        {
            IQueryable<Record> query = _context.Records
                .Where(r => r.RecordList.IsActive == true)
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
                    r.IDNumber.ToLower().Contains(searchTerm) ||
                    r.StoreName.ToLower().Contains(searchTerm) ||
                    r.Remarks.ToLower().Contains(searchTerm) ||
                    r.Category.ToLower().Contains(searchTerm)
                );
            }
            return await query.Select(r => r.IDNumber).Distinct().CountAsync();
        }

        public async Task<Record?> GetByIdAsync(int id)
        {
            IQueryable<Record> query = _context.Records
                .Include(r => r.RecordList)
                    .ThenInclude(rl => rl.CutOff)
                .Include(r => r.Deductions)
                .AsQueryable();

            var record = await query.FirstOrDefaultAsync(r => r.Id == id);

            return record;
        }

        public Task<Record?> GetByEmployeeIdAsync(string employeePrefix, string employeeId)
        {
            return _context.Records
                .FirstOrDefaultAsync(r => r.IDNumber == string.Concat(employeePrefix, "-", employeeId));
        }

        public async Task AddAsync(Record record)
        {
            await _context.Records.AddAsync(record);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Record record)
        {
            _context.Records.Update(record);
            await _context.SaveChangesAsync();
        }

        public async Task<List<RecordsCount>> GetRecordsCountForMonthsInAYear(int year, bool? includeWithDeductions)
        {
            IQueryable<Record> query = _context.Records
                .Include(r => r.RecordList)
                    .ThenInclude(rl => rl.CutOff)
                .Where(r => r.IsActive == true && r.RecordList.IsActive == true)
                .AsQueryable();

            if (includeWithDeductions == null || includeWithDeductions == false)
            {
                query = query.Where(r => !r.Deductions.Any(d => d.IsActive == true));
            }

            var recordsCount = await query
                .Where(r => r.RecordList.CutOff.Year == year)
                .GroupBy(r => r.RecordList.CutOff.Month)
                .Select(g => new RecordsCount
                {
                    Month = g.Key,
                    Count = g.Count()
                })
                .ToListAsync();

            return recordsCount;
        }

        public async Task<int> GetCutOffCountFromAsync(CutOff cutOff)
        {
            return await _context.CutOffs
                .Where(c =>
                    c.Year > cutOff.Year
                    || (c.Year == cutOff.Year && c.Month > cutOff.Month)
                    || (c.Year == cutOff.Year && c.Month == cutOff.Month && c.Period == cutOff.Period)
                )
                .CountAsync();
        }

        public async Task<UserDashboardDTO> GetEmployeeDashboardAsync(string employeePrefix, string employeeId, int year, int month)
        {
            IQueryable<Record> baseQuery = _context.Records
                .Include(r => r.RecordList)
                    .ThenInclude(rl => rl.CutOff)
                .Include(r => r.Deductions)
                    .ThenInclude(d => d.CutOff)
                .Where(r => r.RecordList.IsActive == true)
                .Where(r => r.IDNumber == string.Concat(employeePrefix, "-", employeeId))
                .Where(r => r.RecordList.CutOff.Year == year && r.RecordList.CutOff.Month == month)
                .AsQueryable();

            IQueryable<IGrouping<string, Record>> groupedQuery = baseQuery
                .GroupBy(r => r.IDNumber);

            IQueryable<UserDashboardDTO> query = groupedQuery
                .Select(g => new UserDashboardDTO
                {
                    EmployeeIdNumber = g.Key,
                    EmployeeName = g.Select(r => r.Name).FirstOrDefault()!,
                    TotalAdvances = g.Where(r => r.RecordList.IsActive).Sum(r => r.Amount),
                    TotalDeducted = g.Where(r => r.RecordList.IsActive && r.Deductions.Any(d => d.IsActive)).Sum(r => r.Deductions.Where(d => d.IsActive && d.CutOff.IsExported).Sum(d => d.Amount)),
                    TotalPending = g.Where(r => r.RecordList.IsActive).Sum(r => r.Amount) - g.Where(r => r.RecordList.IsActive && r.Deductions.Any(d => d.IsActive)).Sum(r => r.Deductions.Where(d => d.IsActive && d.CutOff.IsExported).Sum(d => d.Amount)),
                    Records = g.Select(r => new UserDashboardRecordsDTO
                    {
                        Date = r.Date,
                        Amount = r.Amount,
                        //Status = (r.Deductions != null && (r.Deductions.Count(d => d.IsActive == true && d.CutOff.IsExported) == r.Deductions.Count(d => d.IsActive == true)))
                        //    ? "Deducted"
                        //    : "In Progress",
                        Status = (r.Deductions.Count(d => d.IsActive == true && d.CutOff != null && d.CutOff.IsExported)) == (r.Deductions.Count(d => d.IsActive && d.CutOff != null))
                            ? ((r.Deductions.Count(d => d.IsActive)) == 0 ? "Pending" : "Deducted")
                            : "In Progress",
                        ProgressDeducted = r.Deductions != null ? r.Deductions.Count(d => d.IsActive == true && d.CutOff != null && d.CutOff.IsExported) : 0,
                        ProgressTotal = r.Deductions != null ? r.Deductions.Count(d => d.IsActive == true && d.CutOff != null) : 0,
                        CutOffNames = r.Deductions != null
                            ? r.Deductions.Where(d => d.IsActive == true).Select(d => $"{new DateTime(d.CutOff.Year, d.CutOff.Month, 1):MMM} {(d.CutOff.Period == null || d.CutOff.Period == true ? "2nd" : "1st")}, {d.CutOff.Year}").ToList()
                            : new List<string>()
                    }).ToList()
                })
                .AsQueryable();

            return await query.FirstOrDefaultAsync() ?? new UserDashboardDTO { EmployeeIdNumber = "-", EmployeeName = "-" };
        }

        public async Task<List<EmployeeMonitoringDTO>> GetEmployeeMonitoringAsync(PaginationParams paginationParams, ActiveParams activeParams, SearchParams searchParams, bool? status)
        {
            IQueryable<Record> baseQuery = _context.Records
                .Include(r => r.RecordList)
                    .ThenInclude(rl => rl.CutOff)
                .Include(r => r.Deductions)
                    .ThenInclude(d => d.CutOff)
                .Where(r => r.RecordList.IsActive == true)
                .AsQueryable();

            if (activeParams.IsActive is not null)
            {
                baseQuery = baseQuery.Where(r => r.IsActive == activeParams.IsActive);
            }

            if (!string.IsNullOrWhiteSpace(searchParams.SearchTerm))
            {
                string searchTerm = searchParams.SearchTerm.Trim().ToLower();
                baseQuery = baseQuery.Where(r =>
                    r.Name.ToLower().Contains(searchTerm) ||
                    r.IDNumber.ToLower().Contains(searchTerm)
                );
            }


            IQueryable<IGrouping<string, Record>> groupedQuery = baseQuery
                .GroupBy(r => r.IDNumber);

            if (status is not null)
            {
                groupedQuery = status == true
                    ? groupedQuery.Where(g => g.Any(r => r.Deductions.Count(d => d.IsActive == true) == 0 || (r.Deductions.Count(d => d.IsActive == true && d.CutOff.IsExported) != r.Deductions.Count(d => d.IsActive == true))) == true ? false : true)
                    : groupedQuery.Where(g => g.Any(r => r.Deductions.Count(d => d.IsActive == true) == 0 || (r.Deductions.Count(d => d.IsActive == true && d.CutOff.IsExported) != r.Deductions.Count(d => d.IsActive == true))));
            }

            IQueryable<EmployeeMonitoringDTO> query = groupedQuery
                .Select(g => new EmployeeMonitoringDTO
                {
                    EmployeeIdNumber = g.Key,
                    EmployeeName = g.Select(r => r.Name).FirstOrDefault()!,
                    TotalAdvances = g.Where(r => r.RecordList.IsActive).Sum(r => r.Amount),
                    TotalDeducted = g.Where(r => r.RecordList.IsActive && r.Deductions.Any(d => d.IsActive)).Sum(r => r.Deductions.Where(d => d.IsActive && d.CutOff.IsExported).Sum(d => d.Amount)),
                    TotalPending = g.Where(r => r.RecordList.IsActive).Sum(r => r.Amount) - g.Where(r => r.RecordList.IsActive && r.Deductions.Any(d => d.IsActive)).Sum(r => r.Deductions.Where(d => d.IsActive && d.CutOff.IsExported).Sum(d => d.Amount)),
                    Records = g.Select(r => new EmployeeMonitoringRecordsDTO
                    {
                        Date = r.Date,
                        Amount = r.Amount,
                        //Status = (r.Deductions != null && (r.Deductions.Count(d => d.IsActive == true && d.CutOff.IsExported) == r.Deductions.Count(d => d.IsActive == true)))
                        //    ? "Deducted"
                        //    : "In Progress",
                        Status = (r.Deductions.Count(d => d.IsActive == true && d.CutOff != null && d.CutOff.IsExported)) == (r.Deductions.Count(d => d.IsActive && d.CutOff != null))
                            ? ((r.Deductions.Count(d => d.IsActive)) == 0 ? "Pending" : "Deducted")
                            : "In Progress",
                        ProgressDeducted = r.Deductions != null ? r.Deductions.Count(d => d.IsActive == true && d.CutOff != null && d.CutOff.IsExported) : 0,
                        ProgressTotal = r.Deductions != null ? r.Deductions.Count(d => d.IsActive == true && d.CutOff != null) : 0,
                        CutOffNames = r.Deductions != null
                            ? r.Deductions.Where(d => d.IsActive == true).Select(d => $"{new DateTime(d.CutOff.Year, d.CutOff.Month, 1):MMM} {(d.CutOff.Period == null || d.CutOff.Period == true ? "2nd" : "1st")}, {d.CutOff.Year}").ToList()
                            : new List<string>()
                    }).ToList()
                })
                .AsQueryable();

            if (paginationParams.UsePagination)
            {
                query = query
                    .Skip((paginationParams.PageNumber - 1) * paginationParams.PageSize)
                    .Take(paginationParams.PageSize);
            }

            return await query.ToListAsync();
        }

        public async Task<int> GetEmployeeMonitoringCountAsync(ActiveParams activeParams, SearchParams searchParams, bool? status)
        {
            IQueryable<Record> baseQuery = _context.Records
                .Include(r => r.RecordList)
                    .ThenInclude(rl => rl.CutOff)
                .Include(r => r.Deductions)
                    .ThenInclude(d => d.CutOff)
                .Where(r => r.RecordList.IsActive == true)
                .AsQueryable();

            if (activeParams.IsActive is not null)
            {
                baseQuery = baseQuery.Where(r => r.IsActive == activeParams.IsActive);
            }

            if (!string.IsNullOrWhiteSpace(searchParams.SearchTerm))
            {
                string searchTerm = searchParams.SearchTerm.Trim().ToLower();
                baseQuery = baseQuery.Where(r =>
                    r.Name.ToLower().Contains(searchTerm) ||
                    r.IDNumber.ToLower().Contains(searchTerm)
                );
            }

            IQueryable<IGrouping<string, Record>> groupedQuery = baseQuery
                .GroupBy(r => r.IDNumber);

            if (status is not null)
            {
                groupedQuery = status == true
                    ? groupedQuery.Where(g => g.Any(r => r.Deductions.Count(d => d.IsActive == true) == 0 || (r.Deductions.Count(d => d.IsActive == true && d.CutOff.IsExported) != r.Deductions.Count(d => d.IsActive == true))) == true ? false : true)
                    : groupedQuery.Where(g => g.Any(r => r.Deductions.Count(d => d.IsActive == true) == 0 || (r.Deductions.Count(d => d.IsActive == true && d.CutOff.IsExported) != r.Deductions.Count(d => d.IsActive == true))));
            }

            int count = await groupedQuery
                .CountAsync();
            return count;
        }
    }
}

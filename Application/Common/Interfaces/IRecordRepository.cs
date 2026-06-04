using Application.Common.MiscModels;
using Application.Features.Employee.DTOs;
using Application.Features.Users.Queries;
using Domain.Entities;
using Domain.Entities.Setup;

namespace Application.Common.Interfaces
{
    public class RecordsCount
    {
        public int Month { get; set; }
        public int Count { get; set; }
    }

    public interface IRecordRepository
    {
        Task<List<Record>> GetAllAsync(PaginationParams paginationParams, ActiveParams activeParams, SearchParams searchParams, CutOff cutOff, bool? includeDeductions, string? employeePrefix = null, string? employeeId = null);
        Task<List<Record>> GetAllForExportAsync(CutOff cutOff);
        Task<int> GetTotalCountAsync(ActiveParams activeParams, SearchParams searchParams, CutOff cutOff, bool? includeDeductions, string? employeePrefix, string? employeeId);
        Task<int> GetTotalEmployeeCountAsync(ActiveParams activeParams, SearchParams searchParams);
        Task<Record?> GetByIdAsync(int id);
        Task<Record?> GetByEmployeeIdAsync(string employeePrefix, string employeeId);
        Task AddAsync(Record entity);
        Task UpdateAsync(Record entity);

        Task<List<RecordsCount>> GetRecordsCountForMonthsInAYear(int year, bool? includeWithDeductions);
        Task<int> GetCutOffCountFromAsync(CutOff cutOff);
        Task<List<EmployeeMonitoringDTO>> GetEmployeeMonitoringAsync(PaginationParams paginationParams, ActiveParams activeParams, SearchParams searchParams, bool? status);
        Task<int> GetEmployeeMonitoringCountAsync(ActiveParams activeParams, SearchParams searchParams, bool? status);
        Task<UserDashboardDTO> GetEmployeeDashboardAsync(string employeePrefix, string employeeId, int year, int month);
    }
}

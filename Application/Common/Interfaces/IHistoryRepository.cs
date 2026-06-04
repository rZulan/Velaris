using Application.Common.MiscModels;
using Domain.Entities;

namespace Application.Common.Interfaces
{
    public interface IHistoryRepository
    {
        Task<IEnumerable<History>> GetAllAsync(PaginationParams paginationParams, ActiveParams activeParams, SearchParams searchParams, string? employeeIdNumber, int? recordId, int? deductionId, int? year, int? month, bool? period);
        Task<int> GetTotalCountAsync(ActiveParams activeParams, SearchParams searchParams, string? employeeIdNumber, int? recordId, int? deductionId, int? year, int? month, bool? period);
        Task<History?> GetByIdAsync(int id);
        Task AddAsync(History entity);
        Task UpdateAsync(History entity);
    }
}

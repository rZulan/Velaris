using Application.Common.MiscModels;
using Domain.Entities.Syncs;

namespace Application.Common.Interfaces
{
    public interface ISedarApiRepository
    {
        Task<IEnumerable<Sedar>> GetAllAsync(PaginationParams paginationParams, SearchParams searchParams);
        Task<int> GetTotalCountAsync(SearchParams searchParams);
        Task<Sedar?> GetByIdAsync(int id);
        Task<Sedar?> GetByEmployeeIdAsync(string employeePrefix, string employeeId);
        Task SyncAsync(IEnumerable<Sedar> sedars);
        Task UpdateAsync(Sedar entity);
    }
}

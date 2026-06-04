using Application.Common.MiscModels;
using Domain.Entities.Setup;

namespace Application.Common.Interfaces
{
    public interface IRoleRepository
    {
        Task<IEnumerable<Role>> GetAllAsync(PaginationParams paginationParams, ActiveParams activeParams, SearchParams searchParams);
        Task<int> GetTotalCountAsync(ActiveParams activeParams, SearchParams searchParams);
        Task<Role?> GetByIdAsync(int id);
        Task AddAsync(Role entity);
        Task UpdateAsync(Role entity);

        Task<SetupDuplicateParams> CheckDuplicateAsync(int id, string code, string name);
    }
}

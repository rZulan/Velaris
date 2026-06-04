using Application.Common.MiscModels;
using Domain.Entities.Setup;

namespace Application.Common.Interfaces
{
    public class PermissionDuplicateParams : SetupDuplicateParams
    {
        public bool ModuleDuplicate { get; set; }
    }

    public interface IPermissionRepository
    {
        Task<IEnumerable<Permission>> GetAllAsync(PaginationParams paginationParams, ActiveParams activeParams, SearchParams searchParams);
        Task<int> GetTotalCountAsync(ActiveParams activeParams, SearchParams searchParams);
        Task<Permission?> GetByIdAsync(int id);
        Task AddAsync(Permission entity);
        Task UpdateAsync(Permission entity);
        Task<PermissionDuplicateParams> CheckDuplicateAsync(int id, string code, string name);
    }
}

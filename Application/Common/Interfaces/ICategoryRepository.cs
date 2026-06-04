using Application.Common.MiscModels;
using Domain.Entities.Setup;

namespace Application.Common.Interfaces
{
    public interface ICategoryRepository
    {
        Task<IEnumerable<Category>> GetAllAsync(PaginationParams paginationParams, ActiveParams activeParams, SearchParams searchParams);
        Task<int> GetTotalCountAsync(ActiveParams activeParams, SearchParams searchParams);
        Task<Category?> GetByIdAsync(int id);
        Task AddAsync(Category entity);
        Task UpdateAsync(Category entity);

        Task<SetupDuplicateParams> CheckDuplicateAsync(int id, string code, string name);
    }
}

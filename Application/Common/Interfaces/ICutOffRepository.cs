using Application.Common.MiscModels;
using Domain.Entities.Setup;

namespace Application.Common.Interfaces
{
    public interface ICutOffRepository
    {
        Task<IEnumerable<CutOff>> GetAllAsync(PaginationParams paginationParams, ActiveParams activeParams, SearchParams searchParams, int year);
        Task<int> GetTotalCountAsync(ActiveParams activeParams, SearchParams searchParams, int year);
        Task<CutOff?> GetByIdAsync(int id);
        Task<bool> CanEditAsync(int deductionId);
        Task<CutOff?> GetByDateAsync(int year, int month, bool? period);
        Task<List<CutOff>> GetByYearAsync(int year);
        Task AddAsync(CutOff entity);
        Task UpdateAsync(CutOff entity);

        Task<SetupDuplicateParams> CheckDuplicateAsync(int id, string name);
    }
}

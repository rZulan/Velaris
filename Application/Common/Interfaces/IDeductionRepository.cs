using Application.Common.MiscModels;
using Domain.Entities;
using Domain.Entities.Setup;

namespace Application.Common.Interfaces
{
    public class DeductionDuplicateParams : SetupDuplicateParams
    {
        public bool ModuleDuplicate { get; set; }
    }

    public interface IDeductionRepository
    {
        Task<IEnumerable<Deduction>> GetAllAsync(PaginationParams paginationParams, ActiveParams activeParams, SearchParams searchParams, CutOff? cutOff);
        Task<int> GetTotalCountAsync(ActiveParams activeParams, SearchParams searchParams, CutOff? cutOff);
        Task<Deduction?> GetByIdAsync(int id);
        Task<Deduction?> GetByRecordIdAsync(int recordId);
        Task<IEnumerable<Deduction>> GetAllByRecordIdAsync(int recordId);
        Task AddAsync(Deduction entity);
        Task UpdateAsync(Deduction entity);

        Task<bool> CanRollbackAsync(int deductionId);
        Task<bool> CanDeductAndExportAsync(int year, int month, bool period);
        Task<bool> CanExportAsync(int year, int month, bool period);
        Task<bool> CanMoveAsync(int deductionId);
    }
}

using Application.Common.MiscModels;
using Domain.Entities;

namespace Application.Common.Interfaces
{
    public class PendingAccountDuplicateParams
    {
        public bool UsernameDuplicate { get; set; }
        public bool EmployeeIdDuplicate { get; set; }
    }

    public interface IPendingAccountRepository
    {
        Task<IEnumerable<PendingAccount>> GetAllAsync(PaginationParams paginationParams, ActiveParams activeParams, SearchParams searchParams);
        Task<int> GetTotalCountAsync(ActiveParams activeParams, SearchParams searchParams);
        Task<PendingAccount?> GetByIdAsync(int id);
        Task<PendingAccount?> GetByEmployeeIdAsync(string employeePrefix, string employeeId);
        Task AddAsync(PendingAccount entity);
        Task UpdateAsync(PendingAccount entity);
        Task DeleteAsync(PendingAccount entity);

        Task<PendingAccountDuplicateParams> CheckDuplicateAsync(int id, string username, string employeePrefix, string employeeId);
    }
}

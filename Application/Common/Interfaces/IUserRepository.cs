using Application.Common.MiscModels;
using Domain.Entities;

namespace Application.Common.Interfaces
{
    public class UserDuplicateParams
    {
        public bool UsernameDuplicate { get; set; }
        public bool EmployeeIdDuplicate { get; set; }
    }

    public interface IUserRepository
    {
        Task<IEnumerable<User>> GetAllAsync(PaginationParams paginationParams, ActiveParams activeParams, SearchParams searchParams, bool includePermissions);
        Task<int> GetTotalCountAsync(ActiveParams activeParams, SearchParams searchParams);
        Task<User?> GetByIdAsync(int id, bool includePermissions);
        Task<User?> GetByUsernameAsync(string username, bool includePermissions);
        Task<User?> GetByEmployeeIdAsync(string employeePrefix, string employeeId, bool includePermissions);
        Task AddAsync(User entity);
        Task UpdateAsync(User entity);
        Task<List<User>> GetAllConsolidatorsForCategory(int categoryId);

        Task<UserDuplicateParams> CheckDuplicateAsync(int id, string username, string employeePrefix, string employeeId);
    }
}

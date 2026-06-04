using Application.Common.MiscModels;
using Domain.Entities;
using Domain.Entities.Setup;

namespace Application.Common.Interfaces
{
    public interface IRecordListRepository
    {
        Task<IEnumerable<RecordList>> GetAllAsync(int categoryId, PaginationParams paginationParams, ActiveParams activeParams, SearchParams searchParams, bool? isUploaded, bool? isDummy);
        Task<int> GetTotalCountAsync(int categoryId, ActiveParams activeParams, SearchParams searchParams, bool? isUploaded, bool? isDummy);
        Task<RecordList?> GetByIdAsync(int id);
        Task<RecordList?> GetLatestByCategoryId(int categoryId);
        Task<RecordList?> GetLatestByCategoryIdAndCutOff(int categoryId, CutOff cutOff);
        Task<List<RecordList>> GetLatestByYearCategoryAndConsolidatorAsync(int year, int categoryId, int consolidatorId);
        Task<bool> CanUploadAsync(int categoryId);
        Task AddAsync(RecordList entity);
        Task UpdateAsync(RecordList entity);
    }
}

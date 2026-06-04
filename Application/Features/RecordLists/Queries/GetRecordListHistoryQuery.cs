using Application.Common;
using Application.Common.Interfaces;
using Application.Common.MiscModels;
using Application.Features.RecordLists.DTOs;
using MediatR;

namespace Application.Features.RecordLists.Queries
{
    public record GetRecordListHistoryQuery(int Year, int Month, bool Period) : IRequest<Result<List<RecordListHistoryDTO>>>;
    public class GetRecordListHistoryQueryHandler : IRequestHandler<GetRecordListHistoryQuery, Result<List<RecordListHistoryDTO>>>
    {
        private readonly IRecordListRepository _repository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly ICutOffRepository _cutOffRepository;

        public GetRecordListHistoryQueryHandler(IRecordListRepository repository, ICategoryRepository categoryRepository, ICutOffRepository cutOffRepository)
        {
            _repository = repository;
            _categoryRepository = categoryRepository;
            _cutOffRepository = cutOffRepository;
        }
        public async Task<Result<List<RecordListHistoryDTO>>> Handle(GetRecordListHistoryQuery request, CancellationToken cancellationToken)
        {
            var categories = await _categoryRepository.GetAllAsync(new PaginationParams(), new ActiveParams { IsActive = true }, new SearchParams());
            var cutOff = await _cutOffRepository.GetByDateAsync(request.Year, request.Month, request.Period);

            if (cutOff == null)
            {
                return Result<List<RecordListHistoryDTO>>.Failure("Cut-off not found for the specified date.");
            }

            var recordListHistoryDTO = new List<RecordListHistoryDTO>();

            foreach (var category in categories)
            {
                var recordList = await _repository.GetLatestByCategoryIdAndCutOff(category.Id, cutOff);

                if (recordList != null)
                {
                    recordListHistoryDTO.Add(new RecordListHistoryDTO
                    {
                        CategoryName = category.Name,
                        RecordsCount = recordList.Records.Count,
                        DateUploaded = recordList.DateUploaded,
                        RecordListId = recordList.Id,
                        IsDummy = recordList.IsDummy
                    });
                }
                else
                {
                    recordListHistoryDTO.Add(new RecordListHistoryDTO
                    {
                        CategoryName = category.Name,
                        RecordsCount = 0,
                        DateUploaded = null,
                        RecordListId = null,
                        IsDummy = null
                    });
                }
            }

            return Result<List<RecordListHistoryDTO>>.Success(recordListHistoryDTO);
        }
    }
}

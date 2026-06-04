using Application.Common;
using Application.Common.Interfaces;
using Application.Common.MiscModels;
using Application.Features.Histories.DTOs;
using MediatR;

namespace Application.Features.Histories.Queries
{
    public record GetAllHistoriesQuery(PaginationParams PaginationParams, ActiveParams ActiveParams, SearchParams SearchParams, string? EmployeeIdNumber, int? RecordId, int? DeductionId, int? Year, int? Month, bool? Period) : IRequest<Result<List<HistoryDTO>>>;
    public class GetAllHistoriesQueryHandler : IRequestHandler<GetAllHistoriesQuery, Result<List<HistoryDTO>>>
    {
        private readonly IHistoryRepository _repository;

        public GetAllHistoriesQueryHandler(IHistoryRepository repository)
        {
            _repository = repository;
        }

        public async Task<Result<List<HistoryDTO>>> Handle(GetAllHistoriesQuery request, CancellationToken cancellationToken)
        {
            var histories = await _repository.GetAllAsync(request.PaginationParams, request.ActiveParams, request.SearchParams, request.EmployeeIdNumber, request.RecordId, request.DeductionId, request.Year, request.Month, request.Period);


            var historyDTOs = histories.Select(history => new HistoryDTO
            {
                Id = history.Id,
                Date = history.Timestamp.Date,
                Time = history.Timestamp.TimeOfDay,
                Action = history.Action,
                EmployeeIdNumber = history.EmployeeIdNumber,
                EmployeeName = history.EmployeeName,
                UserFullName = history.UserFullName,
                Status = history.Status,
                RecordId = history.RecordId,
                DeductionId = history.DeductionId
            }).ToList();

            return Result<List<HistoryDTO>>.Success(historyDTOs);
        }
    }
}

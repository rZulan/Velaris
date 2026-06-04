using Application.Common.Interfaces;
using Application.Common.MiscModels;
using MediatR;

namespace Application.Features.Histories.Queries
{
    public record GetAllHistoriesCountQuery(ActiveParams ActiveParams, SearchParams SearchParams, string? EmployeeIdNumber, int? RecordId, int? DeductionId, int? Year, int? Month, bool? Period) : IRequest<int>;
    public class GetAllHistoriesCountQueryHandler : IRequestHandler<GetAllHistoriesCountQuery, int>
    {
        private readonly IHistoryRepository _repository;

        public GetAllHistoriesCountQueryHandler(IHistoryRepository repository)
        {
            _repository = repository;
        }
        public async Task<int> Handle(GetAllHistoriesCountQuery request, CancellationToken cancellationToken)
        {
            var count = await _repository.GetTotalCountAsync(request.ActiveParams, request.SearchParams, request.EmployeeIdNumber, request.RecordId, request.DeductionId, request.Year, request.Month, request.Period);

            return count;
        }
    }
}

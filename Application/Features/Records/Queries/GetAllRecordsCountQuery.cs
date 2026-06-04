using Application.Common.Interfaces;
using Application.Common.MiscModels;
using MediatR;

namespace Application.Features.Records.Queries
{
    public record GetAllRecordsCountQuery(ActiveParams ActiveParams, SearchParams SearchParams, bool? IncludeWithDeductions, int Year, int Month, bool Period, string employeePrefix, string employeeId) : IRequest<int>;
    public class GetAllRecordsCountQueryHandler : IRequestHandler<GetAllRecordsCountQuery, int>
    {
        private readonly IRecordRepository _repository;
        private readonly ICutOffRepository _cutOffRepository;

        public GetAllRecordsCountQueryHandler(IRecordRepository repository, ICutOffRepository cutOffRepository)
        {
            _repository = repository;
            _cutOffRepository = cutOffRepository;
        }
        public async Task<int> Handle(GetAllRecordsCountQuery request, CancellationToken cancellationToken)
        {
            var cutOff = await _cutOffRepository.GetByDateAsync(request.Year, request.Month, request.Period);
            var count = await _repository.GetTotalCountAsync(request.ActiveParams, request.SearchParams, cutOff!, request.IncludeWithDeductions, request.employeePrefix, request.employeeId);

            return count;
        }
    }
}

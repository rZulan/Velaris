using Application.Common;
using Application.Common.Interfaces;
using Application.Common.MiscModels;
using MediatR;

namespace Application.Features.Employee.Queries
{
    public record GetEmployeeMonitoringCountQuery(ActiveParams ActiveParams, SearchParams SearchParams, bool? Status) : IRequest<Result<int>>;
    public class GetEmployeeMonitoringCountQueryHandler : IRequestHandler<GetEmployeeMonitoringCountQuery, Result<int>>
    {
        private readonly IRecordRepository _repository;
        public GetEmployeeMonitoringCountQueryHandler(IRecordRepository repository)
        {
            _repository = repository;
        }

        public async Task<Result<int>> Handle(GetEmployeeMonitoringCountQuery request, CancellationToken cancellationToken)
        {
            var count = await _repository.GetEmployeeMonitoringCountAsync(request.ActiveParams, request.SearchParams, request.Status);

            return Result<int>.Success(count);
        }
    }
}

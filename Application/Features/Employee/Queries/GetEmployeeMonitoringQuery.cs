using Application.Common;
using Application.Common.Interfaces;
using Application.Common.MiscModels;
using Application.Features.Employee.DTOs;
using MediatR;

namespace Application.Features.Employee.Queries
{
    public record GetEmployeeMonitoringQuery(PaginationParams PaginationParams, ActiveParams ActiveParams, SearchParams SearchParams, bool? Status) : IRequest<Result<List<EmployeeMonitoringDTO>>>;
    public class GetEmployeeMonitoringQueryHandler : IRequestHandler<GetEmployeeMonitoringQuery, Result<List<EmployeeMonitoringDTO>>>
    {
        private readonly IRecordRepository _repository;
        public GetEmployeeMonitoringQueryHandler(IRecordRepository repository)
        {
            _repository = repository;
        }

        public async Task<Result<List<EmployeeMonitoringDTO>>> Handle(GetEmployeeMonitoringQuery request, CancellationToken cancellationToken)
        {
            var employees = await _repository.GetEmployeeMonitoringAsync(request.PaginationParams, request.ActiveParams, request.SearchParams, request.Status);

            return Result<List<EmployeeMonitoringDTO>>.Success(employees);
        }
    }
}

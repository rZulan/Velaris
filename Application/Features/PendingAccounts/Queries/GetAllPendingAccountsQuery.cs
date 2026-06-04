using Application.Common;
using Application.Common.Interfaces;
using Application.Common.MiscModels;
using Application.Features.PendingAccounts.DTOs;
using MediatR;

namespace Application.Features.PendingAccounts.Queries
{
    public record GetAllPendingAccountsQuery(PaginationParams PaginationParams, ActiveParams ActiveParams, SearchParams SearchParams) : IRequest<Result<IEnumerable<PendingAccountDTO>>>;
    public class GetAllPendingAccountsQueryHandler : IRequestHandler<GetAllPendingAccountsQuery, Result<IEnumerable<PendingAccountDTO>>>
    {
        private readonly IPendingAccountRepository _repository;
        public GetAllPendingAccountsQueryHandler(IPendingAccountRepository repository)
        {
            _repository = repository;
        }
        public async Task<Result<IEnumerable<PendingAccountDTO>>> Handle(GetAllPendingAccountsQuery request, CancellationToken cancellationToken)
        {
            var pendingAccounts = await _repository.GetAllAsync(request.PaginationParams, request.ActiveParams, request.SearchParams);

            var pendingAccountsDTO = pendingAccounts.Select(pa => new PendingAccountDTO
            {
                Id = pa.Id,
                Username = pa.Username,
                EmployeePrefix = pa.EmployeePrefix,
                EmployeeId = pa.EmployeeId,
                FirstName = pa.FirstName,
                MiddleName = pa.MiddleName,
                LastName = pa.LastName,
                Suffix = pa.Suffix,
                IsActive = pa.IsActive,
            });

            return Result<IEnumerable<PendingAccountDTO>>.Success(pendingAccountsDTO);
        }
    }
}

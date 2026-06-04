using Application.Common.Interfaces;
using Application.Common.MiscModels;
using MediatR;

namespace Application.Features.PendingAccounts.Queries
{
    public record GetAllPendingAccountsCountQuery(ActiveParams ActiveParams, SearchParams SearchParams) : IRequest<int>;
    public class GetAllPendingAccountsCountQueryHandler : IRequestHandler<GetAllPendingAccountsCountQuery, int>
    {
        private readonly IPendingAccountRepository _repository;
        public GetAllPendingAccountsCountQueryHandler(IPendingAccountRepository repository)
        {
            _repository = repository;
        }
        public async Task<int> Handle(GetAllPendingAccountsCountQuery request, CancellationToken cancellationToken)
        {
            var count = await _repository.GetTotalCountAsync(request.ActiveParams, request.SearchParams);

            return count;
        }
    }
}

using Application.Common.Interfaces;
using Application.Common.MiscModels;
using MediatR;

namespace Application.Features.Roles.Queries
{
    public record GetAllRolesCountQuery(ActiveParams ActiveParams, SearchParams SearchParams) : IRequest<int>;
    public class GetAllRolesCountQueryHandler : IRequestHandler<GetAllRolesCountQuery, int>
    {
        private readonly IRoleRepository _repository;
        public GetAllRolesCountQueryHandler(IRoleRepository repository)
        {
            _repository = repository;
        }

        public async Task<int> Handle(GetAllRolesCountQuery request, CancellationToken cancellationToken)
        {
            var count = await _repository.GetTotalCountAsync(request.ActiveParams, request.SearchParams);

            return count;
        }
    }
}

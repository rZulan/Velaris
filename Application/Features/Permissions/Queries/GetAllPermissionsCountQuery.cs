using Application.Common.Interfaces;
using Application.Common.MiscModels;
using MediatR;

namespace Application.Features.Permissions.Queries
{
    public record GetAllPermissionsCountQuery(ActiveParams ActiveParams, SearchParams SearchParams) : IRequest<int>;
    public class GetAllPermissionsCountQueryHandler : IRequestHandler<GetAllPermissionsCountQuery, int>
    {
        private readonly IPermissionRepository _repository;
        public GetAllPermissionsCountQueryHandler(IPermissionRepository repository)
        {
            _repository = repository;
        }
        public async Task<int> Handle(GetAllPermissionsCountQuery request, CancellationToken cancellationToken)
        {
            var count = await _repository.GetTotalCountAsync(request.ActiveParams, request.SearchParams);

            return count;
        }
    }
}

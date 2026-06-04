using Application.Common;
using Application.Common.Interfaces;
using Application.Common.MiscModels;
using Application.Features.Permissions.DTOs;
using MediatR;

namespace Application.Features.Permissions.Queries
{
    public record GetAllPermissionsQuery(PaginationParams PaginationParams, ActiveParams ActiveParams, SearchParams SearchParams) : IRequest<Result<IEnumerable<PermissionDTO>>>;
    public class GetAllPermissionsQueryHandler : IRequestHandler<GetAllPermissionsQuery, Result<IEnumerable<PermissionDTO>>>
    {
        private readonly IPermissionRepository _repository;
        public GetAllPermissionsQueryHandler(IPermissionRepository repository)
        {
            _repository = repository;
        }
        public async Task<Result<IEnumerable<PermissionDTO>>> Handle(GetAllPermissionsQuery request, CancellationToken cancellationToken)
        {
            var permissions = await _repository.GetAllAsync(request.PaginationParams, request.ActiveParams, request.SearchParams);

            var permissionsDTO = permissions.Select(p => new PermissionDTO
            {
                Id = p.Id,
                Name = p.Name,
                Code = p.Code,
                Module = p.Module,
                IsActive = p.IsActive,
            });

            return Result<IEnumerable<PermissionDTO>>.Success(permissionsDTO);
        }
    }
}

using Application.Common;
using Application.Common.Interfaces;
using Application.Common.MiscModels;
using Application.Features.Permissions.DTOs;
using Application.Features.Roles.DTOs;
using MediatR;

namespace Application.Features.Roles.Queries
{
    public record GetAllRolesQuery(PaginationParams PaginationParams, ActiveParams ActiveParams, SearchParams SearchParams) : IRequest<Result<IEnumerable<RoleDTO>>>;
    public class GetAllRolesQueryHandler : IRequestHandler<GetAllRolesQuery, Result<IEnumerable<RoleDTO>>>
    {
        private readonly IRoleRepository _repository;
        public GetAllRolesQueryHandler(IRoleRepository repository)
        {
            _repository = repository;
        }

        public async Task<Result<IEnumerable<RoleDTO>>> Handle(GetAllRolesQuery request, CancellationToken cancellationToken)
        {
            var roles = await _repository.GetAllAsync(request.PaginationParams, request.ActiveParams, request.SearchParams);

            var rolesDTO = roles.Select(r => new RoleDTO
            {
                Id = r.Id,
                Name = r.Name,
                Code = r.Code,
                IsActive = r.IsActive,
                Permissions = r.RolePermissions?.Select(rp => new PermissionDTO
                {
                    Id = rp.Permission.Id,
                    Name = rp.Permission.Name,
                    Code = rp.Permission.Code,
                    Module = rp.Permission.Module,
                    IsActive = rp.Permission.IsActive
                })
            });

            return Result<IEnumerable<RoleDTO>>.Success(rolesDTO);
        }
    }
}

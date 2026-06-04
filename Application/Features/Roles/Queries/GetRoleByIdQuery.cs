using Application.Common;
using Application.Common.Interfaces;
using Application.Features.Permissions.DTOs;
using Application.Features.Roles.DTOs;
using MediatR;

namespace Application.Features.Roles.Queries
{
    public record GetRoleByIdQuery(int Id) : IRequest<Result<RoleDTO>?>;
    public class GetRoleByIdQueryHandler : IRequestHandler<GetRoleByIdQuery, Result<RoleDTO>?>
    {
        private readonly IRoleRepository _repository;
        public GetRoleByIdQueryHandler(IRoleRepository repository)
        {
            _repository = repository;
        }

        public async Task<Result<RoleDTO>?> Handle(GetRoleByIdQuery request, CancellationToken cancellationToken)
        {
            var role = await _repository.GetByIdAsync(request.Id);

            if (role == null)
            {
                return Result<RoleDTO>.Failure("Role not found", System.Net.HttpStatusCode.NotFound);
            }

            var roleDTO = new RoleDTO
            {
                Id = role.Id,
                Code = role.Code,
                Name = role.Name,
                IsActive = role.IsActive,
                Permissions = role.RolePermissions?.Select(rp => new PermissionDTO
                {
                    Id = rp.Permission.Id,
                    Name = rp.Permission.Name,
                    Code = rp.Permission.Code,
                    Module = rp.Permission.Module,
                    IsActive = rp.Permission.IsActive
                })
            };

            return Result<RoleDTO>.Success(roleDTO);
        }
    }
}

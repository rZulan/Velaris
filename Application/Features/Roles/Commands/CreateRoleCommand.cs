using Application.Common;
using Application.Common.Interfaces;
using Application.Features.Roles.DTOs;
using Domain.Entities;
using Domain.Entities.Setup;
using MediatR;
using System.Net;

namespace Application.Features.Roles.Commands
{
    public record CreateRoleCommand(CreateRoleDTO CreateRoleDTO) : IRequest<Result<object>>;

    public class CreateProductCommandHandler : IRequestHandler<CreateRoleCommand, Result<object>>
    {
        private readonly IRoleRepository _repository;
        private readonly IPermissionRepository _permissionRepository;

        public CreateProductCommandHandler(IRoleRepository repository, IPermissionRepository permissionRepository)
        {
            _repository = repository;
            _permissionRepository = permissionRepository;
        }

        public async Task<Result<object>> Handle(CreateRoleCommand request, CancellationToken cancellationToken)
        {
            var existing = await _repository.CheckDuplicateAsync(request.CreateRoleDTO.Id, request.CreateRoleDTO.Code, request.CreateRoleDTO.Name);

            if (existing.CodeDuplicate)
            {
                return Result<object>.Failure("Role code already exists.", HttpStatusCode.Conflict);
            }

            if (existing.NameDuplicate)
            {
                return Result<object>.Failure("Role name already exists.", HttpStatusCode.Conflict);
            }

            var duplicateIds = request.CreateRoleDTO.PermissionIds
                .GroupBy(id => id)
                .Where(g => g.Count() > 1)
                .Select(g => g.Key)
                .ToList();

            if (duplicateIds.Count != 0)
            {
                return Result<object>.Failure($"Duplicate Permission Ids found: {string.Join(", ", duplicateIds)}");
            }

            foreach (var permissionId in request.CreateRoleDTO.PermissionIds)
            {
                var permission = await _permissionRepository.GetByIdAsync(permissionId);

                if (permission == null)
                {
                    return Result<object>.Failure($"Permission with Id {permissionId} does not exist.");
                }
            }

            var role = new Role
            {
                Code = request.CreateRoleDTO.Code,
                Name = request.CreateRoleDTO.Name,
                RolePermissions = [.. request.CreateRoleDTO.PermissionIds.Select(pid => new RolePermission { PermissionId = pid })]
            };

            await _repository.AddAsync(role);

            return Result<object>.Success(role.Id, "Role created successfully.");
        }
    }
}

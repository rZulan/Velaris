using Application.Common;
using Application.Common.Interfaces;
using Application.Features.Roles.DTOs;
using Domain.Entities;
using MediatR;
using System.Net;

namespace Application.Features.Roles.Commands
{
    public record PatchRoleCommand(int Id, CreateRoleDTO Role) : IRequest<Result<object>>;
    public class PatchRoleCommandHandler : IRequestHandler<PatchRoleCommand, Result<object>>
    {
        private readonly IRoleRepository _repository;
        private readonly IPermissionRepository _permissionRepository;

        public PatchRoleCommandHandler(IRoleRepository repository, IPermissionRepository permissionRepository)
        {
            _repository = repository;
            _permissionRepository = permissionRepository;
        }

        public async Task<Result<object>> Handle(PatchRoleCommand request, CancellationToken cancellationToken)
        {
            var role = await _repository.GetByIdAsync(request.Id);

            if (role == null)
            {
                return Result<object>.Failure($"Role with Id {request.Id} not found.");
            }

            var existing = await _repository.CheckDuplicateAsync(request.Id, request.Role.Code, request.Role.Name);

            if (!string.IsNullOrEmpty(request.Role.Code))
            {
                if (existing.CodeDuplicate)
                {
                    return Result<object>.Failure("Role code already exists.", HttpStatusCode.Conflict);
                }

                role.Code = request.Role.Code;
            }

            if (!string.IsNullOrEmpty(request.Role.Name))
            {
                if (existing.NameDuplicate)
                {
                    return Result<object>.Failure("Role name already exists.", HttpStatusCode.Conflict);
                }

                role.Name = request.Role.Name;
            }

            var duplicateIds = request.Role.PermissionIds
                .GroupBy(id => id)
                .Where(g => g.Count() > 1)
                .Select(g => g.Key)
                .ToList();

            if (duplicateIds!.Count != 0)
            {
                return Result<object>.Failure($"Duplicate permission Ids found: {string.Join(", ", duplicateIds)}");
            }

            foreach (var permissionId in request.Role.PermissionIds!)
            {
                var permission = await _permissionRepository.GetByIdAsync(permissionId);

                if (permission == null)
                {
                    return Result<object>.Failure($"Permission with Id {permissionId} not found.");
                }
            }

            if (request.Role.PermissionIds != null)
            {
                foreach (var permissionId in request.Role.PermissionIds)
                {
                    var permission = await _permissionRepository.GetByIdAsync(permissionId) ?? throw new KeyNotFoundException($"Permission with Id {permissionId} not found.");
                }

                role.RolePermissions?.Clear();

                role.RolePermissions = [.. request.Role.PermissionIds.Select(pid => new RolePermission
                {
                    PermissionId = pid,
                    RoleId = role.Id
                })];
            }

            await _repository.UpdateAsync(role);

            return Result<object>.Success(null, "Role updated successfully.");
        }
    }
}

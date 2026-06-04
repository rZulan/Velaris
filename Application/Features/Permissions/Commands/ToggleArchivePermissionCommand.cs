using Application.Common;
using Application.Common.Interfaces;
using Application.Features.Permissions.DTOs;
using Domain.Helpers;
using MediatR;
using System.Net;

namespace Application.Features.Permissions.Commands
{
    public record ToggleArchivePermissionCommand(int Id) : IRequest<Result<object>>;
    public class ToggleArchivePermissionCommandHandler : IRequestHandler<ToggleArchivePermissionCommand, Result<object>>
    {
        private readonly IPermissionRepository _repository;
        public ToggleArchivePermissionCommandHandler(IPermissionRepository repository)
        {
            _repository = repository;
        }

        public async Task<Result<object>> Handle(ToggleArchivePermissionCommand request, CancellationToken cancellationToken)
        {
            var permission = await _repository.GetByIdAsync(request.Id);

            if (permission == null)
            {
                return Result<object>.Failure("Permission not found.", HttpStatusCode.NotFound);
            }

            permission.IsActive = !permission.IsActive;
            permission.DateArchived = permission.IsActive ? null : TimeHelper.NowGmt8;

            await _repository.UpdateAsync(permission);

            var updatedPermission = new PermissionDTO
            {
                Id = permission.Id,
                Code = permission.Code,
                Name = permission.Name,
                IsActive = permission.IsActive
            };

            return Result<object>.Success(null, (permission.IsActive ? "Permission restored successfully." : "Permission archived successfully."));
        }
    }
}

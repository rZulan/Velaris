using Application.Common;
using Application.Common.Interfaces;
using Application.Features.Permissions.DTOs;
using MediatR;
using System.Net;

namespace Application.Features.Permissions.Commands
{
    public record PatchPermissionCommand(int Id, CreatePermissionDTO CreatePermissionDTO) : IRequest<Result<object>>;
    public class PatchPermissionCommandHandler : IRequestHandler<PatchPermissionCommand, Result<object>>
    {
        private readonly IPermissionRepository _repository;
        public PatchPermissionCommandHandler(IPermissionRepository repository)
        {
            _repository = repository;
        }

        public async Task<Result<object>> Handle(PatchPermissionCommand request, CancellationToken cancellationToken)
        {
            var permission = await _repository.GetByIdAsync(request.Id);

            if (permission == null)
            {
                return Result<object>.Failure($"Permission with id {request.Id} not found.", HttpStatusCode.NotFound);
            }

            var existing = await _repository.CheckDuplicateAsync(request.Id, request.CreatePermissionDTO.Code, request.CreatePermissionDTO.Name);

            if (!string.IsNullOrEmpty(request.CreatePermissionDTO.Code))
            {
                if (existing.CodeDuplicate)
                {
                    return Result<object>.Failure($"Permission with code {request.CreatePermissionDTO.Code} already exists.", HttpStatusCode.Conflict);
                }

                permission.Code = request.CreatePermissionDTO.Code;
            }

            if (!string.IsNullOrEmpty(request.CreatePermissionDTO.Name))
            {
                if (existing.NameDuplicate)
                {
                    return Result<object>.Failure($"Permission with name {request.CreatePermissionDTO.Name} already exists.", HttpStatusCode.Conflict);
                }

                permission.Name = request.CreatePermissionDTO.Name;
            }

            await _repository.UpdateAsync(permission);

            return Result<object>.Success(null, "Permission updated successfully.");
        }
    }
}

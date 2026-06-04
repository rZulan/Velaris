using Application.Common;
using Application.Common.Interfaces;
using Application.Features.Permissions.DTOs;
using Domain.Entities.Setup;
using MediatR;
using System.Net;

namespace Application.Features.Permissions.Commands
{
    public record CreatePermissionCommand(CreatePermissionDTO CreatePermissionDTO) : IRequest<Result<object>>;
    public class CreatePermissionCommandHandler : IRequestHandler<CreatePermissionCommand, Result<object>>
    {
        private readonly IPermissionRepository _repository;
        public CreatePermissionCommandHandler(IPermissionRepository repository)
        {
            _repository = repository;
        }

        public async Task<Result<object>> Handle(CreatePermissionCommand request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.CreatePermissionDTO.Code))
            {
                return Result<object>.Failure("Permission code cannot be empty.", HttpStatusCode.BadRequest);
            }

            if (string.IsNullOrWhiteSpace(request.CreatePermissionDTO.Name))
            {
                return Result<object>.Failure("Permission name cannot be empty.", HttpStatusCode.BadRequest);
            }

            if (string.IsNullOrWhiteSpace(request.CreatePermissionDTO.Module))
            {
                return Result<object>.Failure("Permission module cannot be empty.", HttpStatusCode.BadRequest);
            }

            var existing = await _repository.CheckDuplicateAsync(request.CreatePermissionDTO.Id, request.CreatePermissionDTO.Code, request.CreatePermissionDTO.Name);

            if (existing.CodeDuplicate)
            {
                return Result<object>.Failure("Permission code already exists.", HttpStatusCode.Conflict);
            }

            if (existing.NameDuplicate)
            {
                return Result<object>.Failure("Permission name already exists.", HttpStatusCode.Conflict);
            }

            //if (existing.ModuleDuplicate)
            //{
            //    return Result<object>.Failure("Permission module already exists.", HttpStatusCode.Conflict);
            //}

            var permission = new Permission
            {
                Code = request.CreatePermissionDTO.Code,
                Name = request.CreatePermissionDTO.Name,
                Module = request.CreatePermissionDTO.Module
            };

            await _repository.AddAsync(permission);

            return Result<object>.Success(permission.Id, "Permission created successfully.");
        }
    }
}

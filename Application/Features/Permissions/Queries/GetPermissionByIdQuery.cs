using Application.Common;
using Application.Common.Interfaces;
using Application.Features.Permissions.DTOs;
using MediatR;
using System.Net;

namespace Application.Features.Permissions.Queries
{
    public record GetPermissionByIdQuery(int Id) : IRequest<Result<PermissionDTO>?>;
    public class GetPermissionByIdQueryHandler : IRequestHandler<GetPermissionByIdQuery, Result<PermissionDTO>?>
    {
        private readonly IPermissionRepository _repository;
        public GetPermissionByIdQueryHandler(IPermissionRepository repository)
        {
            _repository = repository;
        }

        public async Task<Result<PermissionDTO>?> Handle(GetPermissionByIdQuery request, CancellationToken cancellationToken)
        {
            var permission = await _repository.GetByIdAsync(request.Id);

            if (permission == null)
            {
                return Result<PermissionDTO>.Failure($"Permission with Id {request.Id} not found.", HttpStatusCode.NotFound);
            }

            var permissionDTO = new PermissionDTO
            {
                Id = permission.Id,
                Code = permission.Code,
                Name = permission.Name,
                Module = permission.Module,
                IsActive = permission.IsActive
            };

            return Result<PermissionDTO>.Success(permissionDTO);
        }
    }
}

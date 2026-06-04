using Application.Common;
using Application.Common.Interfaces;
using Application.Features.Permissions.DTOs;
using Application.Features.Roles.DTOs;
using Application.Features.Users.DTOs;
using MediatR;

namespace Application.Features.Users.Queries
{
    public record GetUserByIdQuery(int Id, bool IncludePermissions) : IRequest<Result<UserDTO>?>;
    public class GetUserByIdQueryHandler : IRequestHandler<GetUserByIdQuery, Result<UserDTO>?>
    {
        private readonly IUserRepository _repository;
        public GetUserByIdQueryHandler(IUserRepository repository)
        {
            _repository = repository;
        }

        public async Task<Result<UserDTO>?> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
        {
            var user = await _repository.GetByIdAsync(request.Id, request.IncludePermissions);

            if (user == null)
            {
                return Result<UserDTO>.Failure("User not found", System.Net.HttpStatusCode.NotFound);
            }

            var userDTO = new UserDTO
            {
                Id = user.Id,
                Username = user.Username,
                EmployeePrefix = user.EmployeePrefix,
                EmployeeId = user.EmployeeId,
                FirstName = user.FirstName,
                MiddleName = user.MiddleName,
                LastName = user.LastName,
                Suffix = user.Suffix,
                Position = user.Position,
                DepartmentName = user.DepartmentName,
                CompanyName = user.CompanyName,
                IsActive = user.IsActive,
                Roles = user.UserRoles?.Select(ur => new RoleDTO
                {
                    Id = ur.Role.Id,
                    Name = ur.Role.Name,
                    Code = ur.Role.Code,
                    Permissions = request.IncludePermissions && ur.Role.RolePermissions != null
                        ? ur.Role.RolePermissions?.Select(rp => new PermissionDTO
                        {
                            Id = rp.Permission.Id,
                            Code = rp.Permission.Code,
                            Name = rp.Permission.Name,
                            Module = rp.Permission.Module,
                            IsActive = rp.Permission.IsActive,
                        }).ToList()
                        : [],
                    IsActive = ur.Role.IsActive
                })
            };

            return Result<UserDTO>.Success(userDTO);
        }
    }
}

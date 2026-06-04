using Application.Common;
using Application.Common.Interfaces;
using Application.Common.MiscModels;
using Application.Features.Permissions.DTOs;
using Application.Features.Roles.DTOs;
using Application.Features.Users.DTOs;
using MediatR;

namespace Application.Features.Users.Queries
{
    public record GetAllUsersQuery(PaginationParams PaginationParams, ActiveParams ActiveParams, SearchParams SearchParams, bool IncludePermissions) : IRequest<Result<IEnumerable<UserDTO>>>;
    public class GetAllUsersQueryHandler : IRequestHandler<GetAllUsersQuery, Result<IEnumerable<UserDTO>>>
    {
        private readonly IUserRepository _repository;
        public GetAllUsersQueryHandler(IUserRepository repository)
        {
            _repository = repository;
        }

        public async Task<Result<IEnumerable<UserDTO>>> Handle(GetAllUsersQuery request, CancellationToken cancellationToken)
        {
            var users = await _repository.GetAllAsync(request.PaginationParams, request.ActiveParams, request.SearchParams, request.IncludePermissions);

            var usersDTO = users.Select(u => new UserDTO
            {
                Id = u.Id,
                Username = u.Username,
                EmployeePrefix = u.EmployeePrefix,
                EmployeeId = u.EmployeeId,
                FirstName = u.FirstName,
                MiddleName = u.MiddleName,
                LastName = u.LastName,
                Suffix = u.Suffix,
                Position = u.Position,
                DepartmentName = u.DepartmentName,
                CompanyName = u.CompanyName,
                Roles = u.UserRoles == null
                ? []
                : u.UserRoles?.Select(ur => new RoleDTO
                {
                    Id = ur.Role.Id,
                    Code = ur.Role.Code,
                    Name = ur.Role.Name,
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
                    IsActive = ur.Role.IsActive,
                }),
                IsActive = u.IsActive,
            });

            return Result<IEnumerable<UserDTO>>.Success(usersDTO);
        }
    }
}

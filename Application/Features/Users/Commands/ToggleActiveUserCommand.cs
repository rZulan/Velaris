using Application.Common;
using Application.Common.Interfaces;
using Application.Features.Roles.DTOs;
using Application.Features.Users.DTOs;
using Domain.Helpers;
using MediatR;

namespace Application.Features.Users.Commands
{
    public record ToggleArchiveUserCommand(int Id) : IRequest<Result<UserDTO>?>;
    public class ToggleArchiveUserCommandHandler : IRequestHandler<ToggleArchiveUserCommand, Result<UserDTO>?>
    {
        private readonly IUserRepository _repository;
        public ToggleArchiveUserCommandHandler(IUserRepository repository)
        {
            _repository = repository;
        }

        public async Task<Result<UserDTO>?> Handle(ToggleArchiveUserCommand request, CancellationToken cancellationToken)
        {
            var user = await _repository.GetByIdAsync(request.Id, false);

            if (user == null)
            {
                return Result<UserDTO>.Failure($"User with Id {request.Id} not found.", System.Net.HttpStatusCode.NotFound);
            }

            user.IsActive = !user.IsActive;
            user.DateArchived = user.IsActive ? null : TimeHelper.NowGmt8;

            await _repository.UpdateAsync(user);

            var updatedUser = new UserDTO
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
                Roles = user.UserRoles?.Select(ur => new RoleDTO
                {
                    Id = ur.Role.Id,
                    Name = ur.Role.Name,
                    Code = ur.Role.Code,
                    Permissions = [],
                    IsActive = ur.Role.IsActive
                }),
                IsActive = user.IsActive
            };

            return Result<UserDTO>.Success(updatedUser, user.IsActive ? "User restored successfully." : "User archived successfully.");
        }
    }
}

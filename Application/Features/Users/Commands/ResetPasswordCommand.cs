using Application.Common;
using Application.Common.Interfaces;
using Application.Features.Roles.DTOs;
using Application.Features.Users.DTOs;
using Domain.Helpers;
using MediatR;

namespace Application.Features.Users.Commands
{
    public record ResetUserPasswordCommand(string Employee) : IRequest<Result<UserDTO>?>;
    public class ResetUserPasswordCommandHandler : IRequestHandler<ResetUserPasswordCommand, Result<UserDTO>?>
    {
        private readonly IUserRepository _repository;
        public ResetUserPasswordCommandHandler(IUserRepository repository)
        {
            _repository = repository;
        }

        public async Task<Result<UserDTO>?> Handle(ResetUserPasswordCommand request, CancellationToken cancellationToken)
        {
            var employeeInfo = request.Employee.Split('-');
            var employeePrefix = employeeInfo[0];
            var employeeId = employeeInfo[1];

            var user = await _repository.GetByEmployeeIdAsync(employeePrefix, employeeId, false);

            if (user == null)
            {
                return Result<UserDTO>.Failure($"User with employee info {request.Employee} not found.", System.Net.HttpStatusCode.NotFound);
            }

            var newPasswordHash = BCrypt.Net.BCrypt.HashPassword(user.Username);

            user.PasswordHash = newPasswordHash;
            user.DateModified = TimeHelper.NowGmt8;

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
                IsActive = user.IsActive,
            };

            return Result<UserDTO>.Success(updatedUser, "Password reset successfully.");
        }
    }
}

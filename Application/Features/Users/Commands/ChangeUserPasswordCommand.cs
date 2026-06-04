using Application.Common;
using Application.Common.Interfaces;
using Application.Features.Roles.DTOs;
using Application.Features.Users.DTOs;
using Domain.Helpers;
using MediatR;

namespace Application.Features.Users.Commands
{
    public record ChangeUserPasswordCommand(string Employee, ChangeUserPasswordDTO ChangeUserPasswordDTO) : IRequest<Result<UserDTO>?>;
    public class ChangeUserPasswordCommandHandler : IRequestHandler<ChangeUserPasswordCommand, Result<UserDTO>?>
    {
        private readonly IUserRepository _repository;
        public ChangeUserPasswordCommandHandler(IUserRepository repository)
        {
            _repository = repository;
        }

        public async Task<Result<UserDTO>?> Handle(ChangeUserPasswordCommand request, CancellationToken cancellationToken)
        {
            var employeeInfo = request.Employee.Split('-');
            var employeePrefix = employeeInfo[0];
            var employeeId = employeeInfo[1];

            var user = await _repository.GetByEmployeeIdAsync(employeePrefix, employeeId, false);

            if (user == null)
            {
                return Result<UserDTO>.Failure($"User with employee info {request.Employee} not found.", System.Net.HttpStatusCode.NotFound);
            }

            if (string.IsNullOrEmpty(request.ChangeUserPasswordDTO.Old_Password))
            {
                return Result<UserDTO>.Failure("Current password must be provided.", System.Net.HttpStatusCode.BadRequest);
            }

            if (string.IsNullOrEmpty(request.ChangeUserPasswordDTO.Password))
            {
                return Result<UserDTO>.Failure("New password must be provided.", System.Net.HttpStatusCode.BadRequest);
            }

            var passwordHash = user.PasswordHash;
            bool isCurrentPasswordValid = BCrypt.Net.BCrypt.Verify(request.ChangeUserPasswordDTO.Old_Password, passwordHash);

            if (!isCurrentPasswordValid)
            {
                return Result<UserDTO>.Failure("Current password is incorrect.", System.Net.HttpStatusCode.Unauthorized);
            }

            var newPasswordHash = BCrypt.Net.BCrypt.HashPassword(request.ChangeUserPasswordDTO.Password);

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

            return Result<UserDTO>.Success(updatedUser, "Password changed successfully.");
        }
    }
}

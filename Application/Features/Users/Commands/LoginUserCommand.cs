using Application.Common;
using Application.Common.Interfaces;
using Application.Features.Permissions.DTOs;
using Application.Features.Roles.DTOs;
using Application.Features.Users.DTOs;
using MediatR;
using System.Net;

namespace Application.Features.Users.Commands
{
    public record LoginUserCommand(LoginUserDTO LoginUserDTO) : IRequest<Result<LoginUserResponseDTO>>;
    public class LoginUserCommandHandler : IRequestHandler<LoginUserCommand, Result<LoginUserResponseDTO>>
    {
        private readonly IUserRepository _repository;
        private readonly ITokenService _tokenService;
        private readonly IUserService _userService;

        public LoginUserCommandHandler(IUserRepository repository, ITokenService tokenService, IUserService userService)
        {
            _repository = repository;
            _tokenService = tokenService;
            _userService = userService;
        }

        public async Task<Result<LoginUserResponseDTO>> Handle(LoginUserCommand request, CancellationToken cancellationToken)
        {
            var user = await _repository.GetByUsernameAsync(request.LoginUserDTO.Username, true);

            if (user == null)
            {
                return Result<LoginUserResponseDTO>.Failure("User not found.", HttpStatusCode.NotFound);
            }

            string passwordHash = user.PasswordHash;
            bool isPasswordValid = BCrypt.Net.BCrypt.Verify(request.LoginUserDTO.Password, passwordHash);

            if (!isPasswordValid)
            {
                return Result<LoginUserResponseDTO>.Failure("Invalid password.", HttpStatusCode.Unauthorized);
            }

            var permissions = await _userService.GetUserPermissionsAsync(user.Id);

            var token = _tokenService.GenerateToken(user, permissions);


            var loginUserDTO = new LoginUserResponseDTO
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
                    Permissions = true && ur.Role.RolePermissions != null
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
                }),
                AccessToken = token
            };

            return Result<LoginUserResponseDTO>.Success(loginUserDTO, "User logged-in successfully.");
        }
    }
}

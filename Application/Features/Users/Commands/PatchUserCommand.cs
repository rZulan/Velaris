using Application.Common;
using Application.Common.Interfaces;
using Application.Features.Users.DTOs;
using Domain.Entities;
using MediatR;
using System.Net;

namespace Application.Features.Users.Commands
{
    public record PatchUserCommand(int Id, CreateUserDTO CreateUserDTO) : IRequest<Result<CreateUserResponseDTO>>;
    public class PatchUserCommandHandler : IRequestHandler<PatchUserCommand, Result<CreateUserResponseDTO>>
    {
        private readonly IUserRepository _repository;
        private readonly IRoleRepository _roleRepository;
        public PatchUserCommandHandler(IUserRepository repository, IRoleRepository roleRepository)
        {
            _repository = repository;
            _roleRepository = roleRepository;
        }

        public async Task<Result<CreateUserResponseDTO>> Handle(PatchUserCommand request, CancellationToken cancellationToken)
        {
            var user = await _repository.GetByIdAsync(request.Id, false);

            if (user == null)
            {
                return Result<CreateUserResponseDTO>.Failure("User not found.", HttpStatusCode.NotFound);
            }

            if (request.CreateUserDTO.Username != null && request.CreateUserDTO.Username != string.Empty)
            {
                user.Username = request.CreateUserDTO.Username;
            }

            if (request.CreateUserDTO.EmployeePrefix != null && request.CreateUserDTO.EmployeePrefix != string.Empty)
            {
                user.EmployeePrefix = request.CreateUserDTO.EmployeePrefix;
            }

            if (request.CreateUserDTO.EmployeeId != null && request.CreateUserDTO.EmployeeId != string.Empty)
            {
                user.EmployeeId = request.CreateUserDTO.EmployeeId;
            }

            if (request.CreateUserDTO.RoleIds != null)
            {
                foreach (var roleId in request.CreateUserDTO.RoleIds)
                {
                    var role = await _roleRepository.GetByIdAsync(roleId);

                    if (role == null)
                    {
                        return Result<CreateUserResponseDTO>.Failure($"Role with Id {roleId} not found.");
                    }
                }

                user.UserRoles?.Clear();

                user.UserRoles = [.. request.CreateUserDTO.RoleIds.Select(rid => new UserRole
                {
                    RoleId = rid,
                    UserId = user.Id
                })];
            }

            await _repository.UpdateAsync(user);

            var updatedUser = new CreateUserResponseDTO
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
                RoleIds = request.CreateUserDTO.RoleIds!,
                IsActive = user.IsActive,
            };

            return Result<CreateUserResponseDTO>.Success(updatedUser, "User updated successfully");
        }
    }
}

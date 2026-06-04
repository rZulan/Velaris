using Application.Common;
using Application.Common.Interfaces;
using Application.Common.MiscModels;
using Application.Features.Users.DTOs;
using Domain.Entities;
using MediatR;

namespace Application.Features.Users.Commands
{
    public record CreateUserCommand(CreateUserDTO CreateUserDTO) : IRequest<Result<CreateUserResponseDTO>>;
    public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, Result<CreateUserResponseDTO>>
    {
        private readonly IUserRepository _repository;
        private readonly IPendingAccountRepository _pendingAccountRepository;
        private readonly IRecordRepository _recordRepository;
        private readonly IRoleRepository _roleRepository;

        public CreateUserCommandHandler(IUserRepository repository, IPendingAccountRepository pendingAccountRepository, IRecordRepository recordRepository, IRoleRepository roleRepository)
        {
            _repository = repository;
            _pendingAccountRepository = pendingAccountRepository;
            _recordRepository = recordRepository;
            _roleRepository = roleRepository;
        }

        public async Task<Result<CreateUserResponseDTO>> Handle(CreateUserCommand request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrEmpty(request.CreateUserDTO.Username))
            {
                return Result<CreateUserResponseDTO>.Failure("Username is required.");
            }

            if (string.IsNullOrEmpty(request.CreateUserDTO.Password))
            {
                return Result<CreateUserResponseDTO>.Failure("Password is required.");
            }

            if (string.IsNullOrEmpty(request.CreateUserDTO.EmployeePrefix) || string.IsNullOrEmpty(request.CreateUserDTO.EmployeeId))
            {
                return Result<CreateUserResponseDTO>.Failure("Employee Prefix and ID is required.");
            }

            if (request.CreateUserDTO.RoleIds == null || request.CreateUserDTO.RoleIds.Count == 0)
            {
                return Result<CreateUserResponseDTO>.Failure("At least one role is required.");
            }

            var existing = await _repository.CheckDuplicateAsync(request.CreateUserDTO.Id, request.CreateUserDTO.Username, request.CreateUserDTO.EmployeePrefix, request.CreateUserDTO.EmployeeId);

            if (existing.UsernameDuplicate)
            {
                return Result<CreateUserResponseDTO>.Failure("Username already exists.");
            }

            if (existing.EmployeeIdDuplicate)
            {
                return Result<CreateUserResponseDTO>.Failure("Employee ID already exists.");
            }

            foreach (var roleId in request.CreateUserDTO.RoleIds)
            {
                var role = await _roleRepository.GetByIdAsync(roleId);

                if (role == null)
                {
                    return Result<CreateUserResponseDTO>.Failure($"Role with ID {roleId} does not exist.");
                }
            }

            var hashPassword = BCrypt.Net.BCrypt.HashPassword(request.CreateUserDTO.Password);

            var user = new User
            {
                Username = request.CreateUserDTO.Username,
                EmployeePrefix = request.CreateUserDTO.EmployeePrefix,
                EmployeeId = request.CreateUserDTO.EmployeeId,
                FirstName = request.CreateUserDTO.FirstName,
                MiddleName = request.CreateUserDTO.MiddleName,
                LastName = request.CreateUserDTO.LastName,
                Suffix = request.CreateUserDTO.Suffix,
                Position = request.CreateUserDTO.Position,
                DepartmentName = request.CreateUserDTO.DepartmentName,
                CompanyName = request.CreateUserDTO.CompanyName,
                PasswordHash = hashPassword,
                UserRoles = [.. request.CreateUserDTO.RoleIds.Select(rid => new UserRole { RoleId = rid })]
            };

            await _repository.AddAsync(user);

            var records = await _recordRepository.GetAllAsync(new PaginationParams(), new ActiveParams(), new SearchParams(), null!, true, request.CreateUserDTO.EmployeePrefix, request.CreateUserDTO.EmployeeId);

            if (records != null)
            {
                foreach (var record in records)
                {
                    record.UserId = user.Id;
                    await _recordRepository.UpdateAsync(record);
                }
            }

            var pendingAccount = await _pendingAccountRepository.GetByEmployeeIdAsync(request.CreateUserDTO.EmployeePrefix, request.CreateUserDTO.EmployeeId);

            if (pendingAccount != null)
            {
                pendingAccount.IsActive = false;
                await _pendingAccountRepository.UpdateAsync(pendingAccount);
            }

            var createdUserDTO = new CreateUserResponseDTO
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
                RoleIds = request.CreateUserDTO.RoleIds,
                IsActive = user.IsActive
            };

            return Result<CreateUserResponseDTO>.Success(createdUserDTO, "User created successfully.");
        }
    }
}

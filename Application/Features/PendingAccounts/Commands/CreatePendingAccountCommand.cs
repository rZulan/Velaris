using Application.Common;
using Application.Common.Interfaces;
using Application.Features.PendingAccounts.DTOs;
using Domain.Entities;
using MediatR;
using System.Net;

namespace Application.Features.PendingAccounts.Commands
{
    public record CreatePendingAccountCommand(CreatePendingAccountDTO CreatePendingAccountDTO) : IRequest<Result<object>>;
    public class CreatePendingAccountCommandHandler : IRequestHandler<CreatePendingAccountCommand, Result<object>>
    {
        private readonly IPendingAccountRepository _repository;
        private readonly IUserRepository _userRepository;

        public CreatePendingAccountCommandHandler(IPendingAccountRepository repository, IUserRepository userRepository, IMediator mediator)
        {
            _repository = repository;
            _userRepository = userRepository;
        }

        public async Task<Result<object>> Handle(CreatePendingAccountCommand request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.CreatePendingAccountDTO.Username))
            {
                return Result<object>.Failure("Pending Account username cannot be empty.", HttpStatusCode.BadRequest);
            }

            if (string.IsNullOrWhiteSpace(request.CreatePendingAccountDTO.Id_Prefix))
            {
                return Result<object>.Failure("Pending Account employee prefix cannot be empty.", HttpStatusCode.BadRequest);
            }

            if (string.IsNullOrWhiteSpace(request.CreatePendingAccountDTO.Id_No))
            {
                return Result<object>.Failure("Pending Account employee Id cannot be empty.", HttpStatusCode.BadRequest);
            }

            if (string.IsNullOrWhiteSpace(request.CreatePendingAccountDTO.Password))
            {
                return Result<object>.Failure("Pending Account password cannot be empty.", HttpStatusCode.BadRequest);
            }

            if (string.IsNullOrWhiteSpace(request.CreatePendingAccountDTO.First_Name))
            {
                return Result<object>.Failure("Pending Account first name cannot be empty.", HttpStatusCode.BadRequest);
            }

            if (string.IsNullOrWhiteSpace(request.CreatePendingAccountDTO.Last_Name))
            {
                return Result<object>.Failure("Pending Account last name cannot be empty.", HttpStatusCode.BadRequest);
            }

            var pendingAccountExists = await _repository.GetByEmployeeIdAsync(request.CreatePendingAccountDTO.Id_Prefix, request.CreatePendingAccountDTO.Id_No);

            if (pendingAccountExists != null)
            {
                pendingAccountExists.Username = request.CreatePendingAccountDTO.Username;

                await _repository.UpdateAsync(pendingAccountExists);

                return Result<object>.Success(null, "User Pending Account updated successfully.");
            }

            var userExists = await _userRepository.GetByEmployeeIdAsync(request.CreatePendingAccountDTO.Id_Prefix, request.CreatePendingAccountDTO.Id_No, false);

            if (userExists != null)
            {
                var hashPassword = BCrypt.Net.BCrypt.HashPassword(request.CreatePendingAccountDTO.Password);

                var existingUsername = await _userRepository.GetByUsernameAsync(request.CreatePendingAccountDTO.Username, false);

                if (existingUsername != null && existingUsername.Id != userExists.Id)
                {
                    return Result<object>.Failure("User Account username already exists.", HttpStatusCode.Conflict);
                }

                userExists.Username = request.CreatePendingAccountDTO.Username;
                userExists.PasswordHash = hashPassword;

                await _userRepository.UpdateAsync(userExists);

                return Result<object>.Success(null, "User Account updated successfully.");
            }

            var pendingAccount = new PendingAccount
            {
                Username = request.CreatePendingAccountDTO.Username,
                Password = request.CreatePendingAccountDTO.Password,
                EmployeePrefix = request.CreatePendingAccountDTO.Id_Prefix,
                EmployeeId = request.CreatePendingAccountDTO.Id_No,
                FirstName = request.CreatePendingAccountDTO.First_Name,
                MiddleName = request.CreatePendingAccountDTO.Middle_Name,
                LastName = request.CreatePendingAccountDTO.Last_Name,
                Suffix = request.CreatePendingAccountDTO.Suffix
            };

            await _repository.AddAsync(pendingAccount);

            return Result<object>.Success(pendingAccount.Id, "Pending Account created successfully.");
        }
    }
}

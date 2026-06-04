using Application.Common;
using Application.Common.Interfaces;
using Application.Features.PendingAccounts.DTOs;
using MediatR;
using System.Net;

namespace Application.Features.PendingAccounts.Commands
{
    public record PatchPendingAccountCommand(int Id, CreatePendingAccountDTO CreatePendingAccountDTO) : IRequest<Result<object>>;
    public class PatchPendingAccountCommandHandler : IRequestHandler<PatchPendingAccountCommand, Result<object>>
    {
        private readonly IPendingAccountRepository _repository;
        public PatchPendingAccountCommandHandler(IPendingAccountRepository repository)
        {
            _repository = repository;
        }

        public async Task<Result<object>> Handle(PatchPendingAccountCommand request, CancellationToken cancellationToken)
        {
            var pendingAccount = await _repository.GetByIdAsync(request.Id);

            if (pendingAccount == null)
            {
                return Result<object>.Failure($"Pending Account with id {request.Id} not found.", HttpStatusCode.NotFound);
            }

            var existing = await _repository.CheckDuplicateAsync(request.CreatePendingAccountDTO.Id, request.CreatePendingAccountDTO.Username, request.CreatePendingAccountDTO.Id_Prefix, request.CreatePendingAccountDTO.Id_No);

            if (!string.IsNullOrEmpty(request.CreatePendingAccountDTO.Username))
            {
                if (existing.UsernameDuplicate)
                {
                    return Result<object>.Failure($"Pending Account with username {request.CreatePendingAccountDTO.Username} already exists.", HttpStatusCode.Conflict);
                }

                pendingAccount.Username = request.CreatePendingAccountDTO.Username;
            }

            if (!string.IsNullOrEmpty(request.CreatePendingAccountDTO.Id_No))
            {
                if (existing.EmployeeIdDuplicate)
                {
                    return Result<object>.Failure($"Pending Account with employee id {request.CreatePendingAccountDTO.Id_No} already exists.", HttpStatusCode.Conflict);
                }

                pendingAccount.EmployeeId = request.CreatePendingAccountDTO.Id_No;
            }

            await _repository.UpdateAsync(pendingAccount);

            return Result<object>.Success(null, "Pending Account updated successfully.");
        }
    }
}

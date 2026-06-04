using Application.Common;
using Application.Common.Interfaces;
using Application.Features.PendingAccounts.DTOs;
using MediatR;
using System.Net;

namespace Application.Features.PendingAccounts.Queries
{
    public record GetPendingAccountByIdQuery(int Id) : IRequest<Result<PendingAccountDTO>?>;
    public class GetPendingAccountByIdQueryHandler : IRequestHandler<GetPendingAccountByIdQuery, Result<PendingAccountDTO>?>
    {
        private readonly IPendingAccountRepository _repository;
        public GetPendingAccountByIdQueryHandler(IPendingAccountRepository repository)
        {
            _repository = repository;
        }

        public async Task<Result<PendingAccountDTO>?> Handle(GetPendingAccountByIdQuery request, CancellationToken cancellationToken)
        {
            var pendingAccount = await _repository.GetByIdAsync(request.Id);

            if (pendingAccount == null)
            {
                return Result<PendingAccountDTO>.Failure($"Pending Account with Id {request.Id} not found.", HttpStatusCode.NotFound);
            }

            var pendingAccountDTO = new PendingAccountDTO
            {
                Id = pendingAccount.Id,
                Username = pendingAccount.Username,
                EmployeePrefix = pendingAccount.EmployeePrefix,
                EmployeeId = pendingAccount.EmployeeId,
                FirstName = pendingAccount.FirstName,
                MiddleName = pendingAccount.MiddleName,
                LastName = pendingAccount.LastName,
                Suffix = pendingAccount.Suffix,
                IsActive = pendingAccount.IsActive
            };

            return Result<PendingAccountDTO>.Success(pendingAccountDTO);
        }
    }
}

using Application.Common;
using Application.Common.Interfaces;
using MediatR;
using System.Net;

namespace Application.Features.PendingAccounts.Commands
{
    public record DeletePendingAccountCommand(int Id) : IRequest<Result<object>>;
    public class DeletePendingAccountCommandHandler : IRequestHandler<DeletePendingAccountCommand, Result<object>>
    {
        private readonly IPendingAccountRepository _repository;
        public DeletePendingAccountCommandHandler(IPendingAccountRepository repository)
        {
            _repository = repository;
        }

        public async Task<Result<object>> Handle(DeletePendingAccountCommand request, CancellationToken cancellationToken)
        {
            var pendingAccount = await _repository.GetByIdAsync(request.Id);

            if (pendingAccount == null)
            {
                return Result<object>.Failure("Pending Account not found.", HttpStatusCode.NotFound);
            }

            await _repository.DeleteAsync(pendingAccount);

            return Result<object>.Success(null, "Pending Account deleted successfully.");
        }
    }
}

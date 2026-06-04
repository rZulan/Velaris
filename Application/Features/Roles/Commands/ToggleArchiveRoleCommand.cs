using Application.Common;
using Application.Common.Interfaces;
using Domain.Helpers;
using MediatR;

namespace Application.Features.Roles.Commands
{
    public record ToggleArchiveRoleCommand(int Id) : IRequest<Result<object>>;
    public class ToggleArchiveCommandHandler : IRequestHandler<ToggleArchiveRoleCommand, Result<object>>
    {
        private readonly IRoleRepository _repository;
        public ToggleArchiveCommandHandler(IRoleRepository repository)
        {
            _repository = repository;
        }
        public async Task<Result<object>> Handle(ToggleArchiveRoleCommand request, CancellationToken cancellationToken)
        {
            var role = await _repository.GetByIdAsync(request.Id) ?? throw new KeyNotFoundException($"Role with Id {request.Id} not found.");

            role.IsActive = !role.IsActive;
            role.DateArchived = role.IsActive ? null : TimeHelper.NowGmt8;

            await _repository.UpdateAsync(role);

            return Result<object>.Success(null, role.IsActive ? "Role restored successfully." : "Role archived successfully.");
        }
    }
}

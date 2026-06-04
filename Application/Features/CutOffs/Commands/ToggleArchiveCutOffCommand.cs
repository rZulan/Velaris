using Application.Common;
using Application.Common.Interfaces;
using MediatR;
using System.Net;

namespace Application.Features.CutOffs.Commands
{
    public record ToggleArchiveCutOffCommand(int CutOffId) : IRequest<Result<object>>;
    public class ToggleArchiveCutOffCommandHandler : IRequestHandler<ToggleArchiveCutOffCommand, Result<object>>
    {
        private readonly ICutOffRepository _repository;
        public ToggleArchiveCutOffCommandHandler(ICutOffRepository repository)
        {
            _repository = repository;
        }

        public async Task<Result<object>> Handle(ToggleArchiveCutOffCommand request, CancellationToken cancellationToken)
        {
            var cutOff = await _repository.GetByIdAsync(request.CutOffId);

            if (cutOff == null)
            {
                return Result<object>.Failure($"Cut-Off with Id {request.CutOffId} not found.", HttpStatusCode.NotFound);
            }

            cutOff.IsActive = !cutOff.IsActive;

            await _repository.UpdateAsync(cutOff);

            return Result<object>.Success(null, (cutOff.IsActive ? "Cut-Off restored successfully." : "Cut-Off archived successfully."));
        }
    }
}

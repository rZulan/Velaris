using Application.Common;
using Application.Common.Interfaces;
using Domain.Helpers;
using MediatR;

namespace Application.Features.Records.Commands
{
    public record ToggleArchiveRecordCommand(int Id) : IRequest<Result<object>>;
    public class ToggleArchiveRecordCommandHandler : IRequestHandler<ToggleArchiveRecordCommand, Result<object>>
    {
        private readonly IRecordRepository _repository;
        public ToggleArchiveRecordCommandHandler(IRecordRepository repository)
        {
            _repository = repository;
        }

        public async Task<Result<object>> Handle(ToggleArchiveRecordCommand request, CancellationToken cancellationToken)
        {
            var recordList = await _repository.GetByIdAsync(request.Id);

            if (recordList == null)
            {
                return Result<object>.Failure("Record not found", System.Net.HttpStatusCode.NotFound);
            }

            recordList.IsActive = !recordList.IsActive;
            recordList.DateArchived = recordList.IsActive ? null : TimeHelper.NowGmt8;

            await _repository.UpdateAsync(recordList);

            return Result<object>.Success(null, recordList.IsActive ? "Record restored successfully." : "Record archived successfully.");
        }
    }
}

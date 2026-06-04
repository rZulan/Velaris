using Application.Common;
using Application.Common.Interfaces;
using Domain.Entities;
using Domain.Helpers;
using MediatR;

namespace Application.Features.RecordLists.Commands
{
    public record ToggleArchiveRecordListCommand(int Id) : IRequest<Result<object>>;
    public class ToggleArchiveRecordListCommandHandler : IRequestHandler<ToggleArchiveRecordListCommand, Result<object>>
    {
        private readonly IRecordListRepository _recordListRepository;
        private readonly IRecordRepository _recordRepository;
        public ToggleArchiveRecordListCommandHandler(IRecordListRepository repository, IRecordRepository recordRepository)
        {
            _recordListRepository = repository;
            _recordRepository = recordRepository;
        }

        public async Task<Result<object>> Handle(ToggleArchiveRecordListCommand request, CancellationToken cancellationToken)
        {
            var recordList = await _recordListRepository.GetByIdAsync(request.Id);

            if (recordList == null)
            {
                return Result<object>.Failure($"Record List with Id {request.Id} not found.", System.Net.HttpStatusCode.NotFound);
            }


            recordList.IsActive = !recordList.IsActive;
            recordList.DateArchived = recordList.IsActive ? null : TimeHelper.NowGmt8;

            await _recordListRepository.UpdateAsync(recordList);

            foreach (Record record in recordList.Records)
            {
                record.IsActive = recordList.IsActive;
                record.DateArchived = recordList.IsActive ? null : TimeHelper.NowGmt8;

                await _recordRepository.UpdateAsync(record);
            }

            return Result<object>.Success(null, recordList.IsActive ? "Record List restored successfully." : "Record List archived successfully.");
        }
    }
}

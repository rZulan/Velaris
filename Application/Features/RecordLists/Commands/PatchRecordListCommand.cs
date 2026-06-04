using Application.Common;
using Application.Common.Interfaces;
using Application.Features.RecordLists.DTOs;
using MediatR;

namespace Application.Features.RecordLists.Commands
{
    public record PatchRecordListCommand(int Id, CreateRecordListDTO CreateRecordListDTO) : IRequest<Result<object>>;
    public class PatchRecordListCommandHandler : IRequestHandler<PatchRecordListCommand, Result<object>>
    {
        private readonly IRecordListRepository _repository;
        public PatchRecordListCommandHandler(IRecordListRepository repository)
        {
            _repository = repository;
        }

        public async Task<Result<object>> Handle(PatchRecordListCommand request, CancellationToken cancellationToken)
        {
            var recordList = await _repository.GetByIdAsync(request.Id);

            if (recordList == null)
            {
                return Result<object>.Failure("Record List not found", System.Net.HttpStatusCode.NotFound);
            }

            if (!string.IsNullOrEmpty(request.CreateRecordListDTO.FileName))
            {
                recordList.FileName = request.CreateRecordListDTO.FileName;
            }

            await _repository.UpdateAsync(recordList);

            return Result<object>.Success(null, "Record List updated successfully");
        }
    }
}

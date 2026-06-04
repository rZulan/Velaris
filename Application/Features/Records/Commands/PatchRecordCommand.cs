using Application.Common;
using Application.Common.Interfaces;
using Application.Features.Records.DTOs;
using MediatR;

namespace Application.Features.Records.Commands
{
    public record PatchRecordCommand(int Id, CreateRecordDTO CreateRecordDTO) : IRequest<Result<object>>;
    public class PatchRecordCommandHandler : IRequestHandler<PatchRecordCommand, Result<object>>
    {
        private readonly IRecordRepository _repository;
        public PatchRecordCommandHandler(IRecordRepository repository)
        {
            _repository = repository;
        }

        public async Task<Result<object>> Handle(PatchRecordCommand request, CancellationToken cancellationToken)
        {
            var recordList = await _repository.GetByIdAsync(request.Id);

            if (recordList == null)
            {
                return Result<object>.Failure("Record not found", System.Net.HttpStatusCode.NotFound);
            }

            if (!string.IsNullOrEmpty(request.CreateRecordDTO.Name))
            {
                recordList.Name = request.CreateRecordDTO.Name;
            }

            if (!string.IsNullOrEmpty(request.CreateRecordDTO.IDNumber))
            {
                recordList.IDNumber = request.CreateRecordDTO.IDNumber;
            }

            if (!string.IsNullOrEmpty(request.CreateRecordDTO.Date))
            {
                recordList.Date = DateTime.Parse(request.CreateRecordDTO.Date);
            }

            if (!string.IsNullOrEmpty(request.CreateRecordDTO.StoreName))
            {
                recordList.StoreName = request.CreateRecordDTO.StoreName;
            }

            if (!string.IsNullOrEmpty(request.CreateRecordDTO.Remarks))
            {
                recordList.Remarks = request.CreateRecordDTO.Remarks;
            }

            if (!string.IsNullOrEmpty(request.CreateRecordDTO.Amount))
            {
                recordList.Amount = decimal.Parse(request.CreateRecordDTO.Amount);
            }

            if (!string.IsNullOrEmpty(request.CreateRecordDTO.Category))
            {
                recordList.Category = request.CreateRecordDTO.Category;
            }

            await _repository.UpdateAsync(recordList);

            return Result<object>.Success(null, "Record updated successfully");
        }
    }
}

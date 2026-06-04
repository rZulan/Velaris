using Application.Common;
using Application.Common.Interfaces;
using Application.Features.Records.DTOs;
using MediatR;

namespace Application.Features.Deductions.Commands
{
    public record ExportRecordsCommand(int Year, int Month, bool Period) : IRequest<Result<List<ExportRecordDTO>>>;
    public class ExportRecordsCommandHandler : IRequestHandler<ExportRecordsCommand, Result<List<ExportRecordDTO>>>
    {
        private readonly IRecordRepository _repository;
        private readonly ICutOffRepository _cutOffRepository;

        public ExportRecordsCommandHandler(IRecordRepository repository, ICutOffRepository cutOffRepository)
        {
            _repository = repository;
            _cutOffRepository = cutOffRepository;
        }
        public async Task<Result<List<ExportRecordDTO>>> Handle(ExportRecordsCommand request, CancellationToken cancellationToken)
        {
            var cutOff = await _cutOffRepository.GetByDateAsync(request.Year, request.Month, request.Period);

            if (cutOff is null)
            {
                return Result<List<ExportRecordDTO>>.Failure("CutOff not found for the specified date and period.");
            }

            var records = await _repository.GetAllForExportAsync(cutOff);

            var exportDTO = new List<ExportRecordDTO>();

            foreach (var record in records)
            {
                var exportRecord = new ExportRecordDTO
                {
                    EmployeeCode = record.IDNumber,
                    EmployeeName = record.Name,
                    PayElementCode = record.Category,
                    Amount = record.Amount,
                    Adjustment = 0,
                    Remarks = record.Remarks,
                };

                exportDTO.Add(exportRecord);

            }

            return Result<List<ExportRecordDTO>>.Success(exportDTO, "CutOff exported successfully.");
        }
    }
}

using Application.Common;
using Application.Common.Interfaces;
using Application.Common.MiscModels;
using Application.Features.Records.DTOs;
using Domain.Entities;
using Domain.Helpers;
using MediatR;

namespace Application.Features.Deductions.Commands
{
    public record ExportDeductionsCommand(int UserId, int Year, int Month, bool Period, bool Deduct) : IRequest<Result<List<ExportRecordDTO>>>;
    public class ExportDeductionsCommandHandler : IRequestHandler<ExportDeductionsCommand, Result<List<ExportRecordDTO>>>
    {
        private readonly ICutOffRepository _cutOffRepository;
        private readonly IDeductionRepository _deductionRepository;
        private readonly IUserRepository _userRepository;
        private readonly IHistoryRepository _historyRepository;

        public ExportDeductionsCommandHandler(ICutOffRepository cutOffRepository, IDeductionRepository deductionRepository, IUserRepository userRepository, IHistoryRepository historyRepository)
        {
            _cutOffRepository = cutOffRepository;
            _deductionRepository = deductionRepository;
            _userRepository = userRepository;
            _historyRepository = historyRepository;
        }
        public async Task<Result<List<ExportRecordDTO>>> Handle(ExportDeductionsCommand request, CancellationToken cancellationToken)
        {
            var cutOff = await _cutOffRepository.GetByDateAsync(request.Year, request.Month, request.Period);
            var user = await _userRepository.GetByIdAsync(request.UserId, false);

            if (cutOff is null)
            {
                return Result<List<ExportRecordDTO>>.Failure("CutOff not found.", System.Net.HttpStatusCode.NotFound);
            }

            var cutOffs = await _cutOffRepository.GetAllAsync(new PaginationParams(), new ActiveParams { IsActive = true }, new SearchParams(), request.Year);

            var now = TimeHelper.NowGmt8;

            var Year = now.Year;
            var Month = now.Month;
            var Period = now.Day > 15;

            if (Period == true)
            {
                Period = false;
            }
            else
            {
                Period = true;
                Month--;

                if (Month == 0)
                {
                    Month = 12;
                    Year--;
                }
            }

            int requestedValue = (cutOff.Year * 100 + cutOff.Month) * 10 + (cutOff.Period == true ? 1 : 0);
            int previousValue = (Year * 100 + Month) * 10 + (Period ? 1 : 0);

            foreach (var co in cutOffs)
            {
                var coValue = (co.Year * 100 + Month) * 10 + (co.Period == true ? 1 : 0);

                if (coValue > previousValue)
                {
                    continue;
                }

                if (coValue < previousValue)
                {
                    if (co.IsExported == false)
                    {
                        return Result<List<ExportRecordDTO>>.Failure("You can only export if all previous cutoffs are exported.", System.Net.HttpStatusCode.BadRequest);
                    }
                }
            }

            if (requestedValue > previousValue)
            {
                return Result<List<ExportRecordDTO>>.Failure("You can only export previous cut-offs.", System.Net.HttpStatusCode.BadRequest);
            }

            if (user == null)
            {
                return Result<List<ExportRecordDTO>>.Failure("User not found.", System.Net.HttpStatusCode.NotFound);
            }

            if (cutOff.IsExported)
            {
                return Result<List<ExportRecordDTO>>.Failure("CutOff has already been exported.", System.Net.HttpStatusCode.BadRequest);
            }

            var deductions = await _deductionRepository.GetAllAsync(new PaginationParams(), new ActiveParams { IsActive = true }, new SearchParams(), cutOff);

            var exportDTO = new List<ExportRecordDTO>();

            foreach (var deduction in deductions)
            {
                var exportRecord = new ExportRecordDTO
                {
                    EmployeeCode = deduction.Record.IDNumber,
                    EmployeeName = deduction.Record.Name,
                    PayElementCode = deduction.Record.Category,
                    Amount = deduction.Amount,
                    Adjustment = 0,
                    Remarks = deduction.Record.Remarks,
                };

                exportDTO.Add(exportRecord);

                var history = new History
                {
                    Timestamp = TimeHelper.NowGmt8,
                    Action = $"₱{deduction.Amount} has successfully been deducted and exported.",
                    EmployeeIdNumber = deduction.Record.IDNumber,
                    EmployeeName = deduction.Record.Name,
                    UserFullName = String.Concat(user.FirstName, " ", user.LastName),
                    Status = "Deducted and Exported",
                    RecordId = deduction.Record.Id,
                    Record = null!,
                    DeductionId = deduction.Id,
                    Deduction = null!,
                };

                await _historyRepository.AddAsync(history);
            }

            if (request.Deduct)
            {
                cutOff.IsExported = true;
            }

            await _cutOffRepository.UpdateAsync(cutOff);

            return Result<List<ExportRecordDTO>>.Success(exportDTO, "CutOff exported successfully.");
        }
    }
}

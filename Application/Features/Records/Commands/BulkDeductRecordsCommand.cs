using Application.Common;
using Application.Common.Interfaces;
using Application.Features.Records.DTOs;
using Domain.Entities;
using Domain.Enums;
using Domain.Helpers;
using MediatR;
using System.Net;

namespace Application.Features.Records.Commands
{
    public record BulkDeductRecordsCommand(int UserId, List<int> RecordIds, DeductionOptions DeductionOptions, PendingDetailsDTO? PendingDetails = null, int? Divisions = 2) : IRequest<Result<object>>;

    internal class BulkDeductRecordsCommandHandler : IRequestHandler<BulkDeductRecordsCommand, Result<object>>
    {
        private readonly IRecordRepository _repository;
        private readonly IRecordListRepository _recordListRepository;
        private readonly ICutOffRepository _cutOffRepository;
        private readonly IUserRepository _userRepository;
        private readonly IHistoryRepository _historyRepository;

        public BulkDeductRecordsCommandHandler(IRecordRepository repository, IRecordListRepository recordListRepository, ICutOffRepository cutOffRepository, IUserRepository userRepository, IHistoryRepository historyRepository)
        {
            _repository = repository;
            _recordListRepository = recordListRepository;
            _cutOffRepository = cutOffRepository;
            _userRepository = userRepository;
            _historyRepository = historyRepository;
        }

        public async Task<Result<object>> Handle(BulkDeductRecordsCommand request, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetByIdAsync(request.UserId, false);

            if (user == null)
            {
                return Result<object>.Failure("User not found.", HttpStatusCode.NotFound);
            }

            foreach (var id in request.RecordIds)
            {

                var record = await _repository.GetByIdAsync(id);

                if (record == null)
                {
                    return Result<object>.Failure("Transaction not found.", HttpStatusCode.NotFound);
                }

                if (record.Deductions.Any(x => x.IsActive == true))
                {
                    return Result<object>.Failure("Transaction has already been processed for deduction.");
                }

                var recordList = await _recordListRepository.GetByIdAsync(record.RecordListId);

                if (recordList == null)
                {
                    return Result<object>.Failure("Transaction is not found from any files.", HttpStatusCode.NotFound);
                }

                var cutOff = await _cutOffRepository.GetByIdAsync(recordList.CutOffId);

                if (cutOff == null)
                {
                    return Result<object>.Failure("Cut-off missing.", HttpStatusCode.NotFound);
                }

                int currentYear = cutOff.Year;
                int currentMonth = cutOff.Month;
                bool? currentPeriod = cutOff.Period;

                int nextYear;
                int nextMonth;
                bool? nextPeriod;

                if (currentPeriod == false)
                {
                    nextMonth = currentMonth;
                    nextYear = currentYear;
                    nextPeriod = true;
                }
                else
                {
                    var nextDate = new DateTime(cutOff.Year, cutOff.Month, 1).AddMonths(1);
                    nextMonth = nextDate.Month;
                    nextYear = nextDate.Year;
                    nextPeriod = false;
                }

                var currentCutOff = await _cutOffRepository.GetByDateAsync(currentYear, currentMonth, currentPeriod);

                if (currentCutOff == null)
                {
                    return Result<object>.Failure("Current cut-off period not found", HttpStatusCode.NotFound);
                }

                var nextCutOff = await _cutOffRepository.GetByDateAsync(nextYear, nextMonth, nextPeriod);

                if (nextCutOff == null)
                {
                    return Result<object>.Failure("Next cut-off period not found", HttpStatusCode.NotFound);
                }

                if (request.DeductionOptions == DeductionOptions.Deduct)
                {
                    var deduction = new Deduction
                    {
                        Amount = record.Amount,
                        CutOffId = currentCutOff.Id,
                        CutOff = null!,
                        RecordId = record.Id,
                        Record = null!,
                        DeductionStatus = DeductionStatus.Deducted
                    };

                    record.Deductions.Add(deduction);
                    //record.RecordList.IsUploaded = true;

                    var history = new History
                    {
                        Timestamp = TimeHelper.NowGmt8,
                        Action = $"{record.Amount} set for deduction to {currentCutOff.Name}",
                        EmployeeIdNumber = record.IDNumber,
                        EmployeeName = record.Name,
                        UserFullName = String.Concat(user.FirstName, " ", user.LastName),
                        Status = "Pending",
                        Deduction = deduction,
                        Record = record,
                    };

                    await _historyRepository.AddAsync(history);
                }
                else if (request.DeductionOptions == DeductionOptions.Pending)
                {
                    var deduction = new Deduction
                    {
                        Amount = record.Amount,
                        CutOffId = nextCutOff.Id,
                        CutOff = null!,
                        RecordId = record.Id,
                        Record = null!,
                        DeductionStatus = DeductionStatus.Deducted,
                        PendingReason = request.PendingDetails == null ? "" : request.PendingDetails.Reason,
                        PendingRemarks = request.PendingDetails == null ? "" : request.PendingDetails.Remarks
                    };

                    record.Deductions.Add(deduction);
                    //record.RecordList.IsUploaded = true;

                    var history = new History
                    {
                        Timestamp = TimeHelper.NowGmt8,
                        Action = $"₱{record.Amount} set for deduction to {nextCutOff.Name}",
                        EmployeeIdNumber = record.IDNumber,
                        EmployeeName = record.Name,
                        UserFullName = String.Concat(user.FirstName, " ", user.LastName),
                        Status = "Pending",
                        Deduction = deduction,
                        Record = record,
                    };

                    await _historyRepository.AddAsync(history);
                }
                else
                {
                    return Result<object>.Failure("Invalid deduction option");
                }

                await _repository.UpdateAsync(record);
            }

            return Result<object>.Success(null, "Record updated successfully");
        }
    }
}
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
    public enum DeductionOptions
    {
        Deduct,
        Pending,
        SetCutoff
    }
}

namespace Application.Features.Records.Commands
{
    public record DeductRecordCommand(int UserId, int RecordId, DeductionOptions DeductionOptions, PendingDetailsDTO? PendingDetails = null, int? Divisions = 2) : IRequest<Result<object>>;

    internal class DeductRecordCommandHandler : IRequestHandler<DeductRecordCommand, Result<object>>
    {
        private readonly IRecordRepository _repository;
        private readonly IRecordListRepository _recordListRepository;
        private readonly ICutOffRepository _cutOffRepository;
        private readonly IUserRepository _userRepository;
        private readonly IHistoryRepository _historyRepository;

        public DeductRecordCommandHandler(IRecordRepository repository, IRecordListRepository recordListRepository, ICutOffRepository cutOffRepository, IUserRepository userRepository, IHistoryRepository historyRepository)
        {
            _repository = repository;
            _recordListRepository = recordListRepository;
            _cutOffRepository = cutOffRepository;
            _userRepository = userRepository;
            _historyRepository = historyRepository;
        }

        public async Task<Result<object>> Handle(DeductRecordCommand request, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetByIdAsync(request.UserId, false);

            if (user == null)
            {
                return Result<object>.Failure("User not found.", HttpStatusCode.NotFound);
            }

            var record = await _repository.GetByIdAsync(request.RecordId);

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
            else if (request.DeductionOptions == DeductionOptions.SetCutoff)
            {
                if (request.Divisions == null || request.Divisions <= 0)
                {
                    return Result<object>.Failure("Invalid divisions for cut-off setting");
                }

                if (request.Divisions == 1)
                {
                    var deduction = new Deduction
                    {
                        Amount = record.Amount,
                        CutOffId = currentCutOff.Id,
                        CutOff = null!,
                        RecordId = record.Id,
                        Record = null!,
                        DeductionStatus = DeductionStatus.Deducted,
                        PendingReason = request.PendingDetails == null ? "" : request.PendingDetails.Reason,
                        PendingRemarks = request.PendingDetails == null ? "" : request.PendingDetails.Remarks
                    };

                    record.Deductions.Add(deduction);

                    var history = new History
                    {
                        Timestamp = TimeHelper.NowGmt8,
                        Action = $"₱{record.Amount} set for deduction to {currentCutOff.Name}",
                        EmployeeIdNumber = record.IDNumber,
                        EmployeeName = record.Name,
                        UserFullName = string.Concat(user.FirstName, " ", user.LastName),
                        Status = "Pending",
                        Deduction = deduction,
                        Record = record,
                    };

                    await _historyRepository.AddAsync(history);
                }
                else if (request.Divisions > 1)
                {
                    decimal dividedAmount = record.Amount / request.Divisions.Value;

                    int month = currentMonth;
                    int year = currentYear;
                    bool? period = currentPeriod;

                    var deductions = new List<Deduction>();
                    var cutoffNames = new List<string>();

                    for (int i = 0; i < request.Divisions; i++)
                    {
                        var targetCutOff = await _cutOffRepository.GetByDateAsync(year, month, period);

                        if (targetCutOff == null)
                        {
                            return Result<object>.Failure($"Cut-off period not found for division {i + 1}", HttpStatusCode.NotFound);
                        }

                        var deduction = new Deduction
                        {
                            Amount = dividedAmount,
                            CutOffId = targetCutOff.Id,
                            CutOff = null!,
                            RecordId = record.Id,
                            Record = null!,
                            DeductionStatus = DeductionStatus.Deducted,
                            PendingReason = request.PendingDetails == null ? "" : request.PendingDetails.Reason,
                            PendingRemarks = request.PendingDetails == null ? "" : request.PendingDetails.Remarks
                        };

                        deductions.Add(deduction);
                        cutoffNames.Add(targetCutOff.Name);

                        var _history = new History
                        {
                            Timestamp = TimeHelper.NowGmt8,
                            Action = $"₱{record.Amount} set for deduction to {targetCutOff.Name}",
                            EmployeeIdNumber = record.IDNumber,
                            EmployeeName = record.Name,
                            UserFullName = string.Concat(user.FirstName, " ", user.LastName),
                            Status = "Pending",
                            Deduction = deduction,
                            Record = record,
                        };

                        await _historyRepository.AddAsync(_history);

                        if (period == false)
                        {
                            period = true;
                        }
                        else
                        {
                            month = month == 12 ? 1 : month + 1;

                            if (month == 1)
                            {
                                year += 1;
                            }

                            period = false;
                        }
                    }

                    record.Deductions.AddRange(deductions);
                    //record.RecordList.IsUploaded = true;

                    var history = new History
                    {
                        Timestamp = TimeHelper.NowGmt8,
                        Action = $"₱{record.Amount} split into {request.Divisions} of ₱{dividedAmount} for ({string.Join(", ", cutoffNames)})",
                        UserFullName = string.Concat(user.FirstName, " ", user.LastName),
                        EmployeeIdNumber = record.IDNumber,
                        EmployeeName = record.Name,
                        Status = "Pending",
                        RecordId = record.Id,
                        Record = record,
                    };

                    await _historyRepository.AddAsync(history);
                }
            }
            else
            {
                return Result<object>.Failure("Invalid deduction option");
            }

            await _repository.UpdateAsync(record);

            return Result<object>.Success(null, "Record updated successfully");
        }
    }
}
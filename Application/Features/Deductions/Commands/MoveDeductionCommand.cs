using Application.Common;
using Application.Common.Interfaces;
using Application.Features.Records.DTOs;
using Domain.Entities;
using Domain.Helpers;
using MediatR;

namespace Application.Features.Deductions.Commands
{
    public record MoveDeductionCommand(int UserId, int DeductionId, PendingDetailsDTO? PendingDetails) : IRequest<Result<object>>;
    public class MoveDeductionCommandHandler : IRequestHandler<MoveDeductionCommand, Result<object>>
    {
        private readonly IDeductionRepository _repository;
        private readonly ICutOffRepository _cutOffRepository;
        private readonly IUserRepository _userRepository;
        private readonly IHistoryRepository _historyRepository;

        public MoveDeductionCommandHandler(IDeductionRepository repository, ICutOffRepository cutOffRepository, IUserRepository userRepository, IHistoryRepository historyRepository)
        {
            _repository = repository;
            _cutOffRepository = cutOffRepository;
            _userRepository = userRepository;
            _historyRepository = historyRepository;
        }

        public async Task<Result<object>> Handle(MoveDeductionCommand request, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetByIdAsync(request.UserId, false);

            if (user == null)
            {
                return Result<object>.Failure("User not found", System.Net.HttpStatusCode.NotFound);
            }

            var deduction = await _repository.GetByIdAsync(request.DeductionId);

            if (deduction == null)
            {
                return Result<object>.Failure("Deduction not found", System.Net.HttpStatusCode.NotFound);
            }

            if (deduction.CutOff.IsExported == true)
            {
                return Result<object>.Failure("Cannot move deduction from an exported cut-off.", System.Net.HttpStatusCode.BadRequest);
            }

            if (request.PendingDetails == null)
            {
                return Result<object>.Failure("Pending details are required to move deduction.", System.Net.HttpStatusCode.BadRequest);
            }

            if (string.IsNullOrEmpty(request.PendingDetails.Reason))
            {
                return Result<object>.Failure("Pending reason is required to move deduction.", System.Net.HttpStatusCode.BadRequest);
            }

            deduction.PendingReason = request.PendingDetails.Reason;

            if (request.PendingDetails.Remarks != null)
            {
                deduction.PendingRemarks = request.PendingDetails.Remarks;
            }

            var cutOff = deduction.CutOff;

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

            var nextCutOff = await _cutOffRepository.GetByDateAsync(nextYear, nextMonth, nextPeriod);

            if (nextCutOff == null)
            {
                return Result<object>.Failure("Next cut-off not found", System.Net.HttpStatusCode.NotFound);
            }

            deduction.CutOffId = nextCutOff.Id;

            await _repository.UpdateAsync(deduction);

            var history = new History
            {
                Timestamp = TimeHelper.NowGmt8,
                Action = $"₱{deduction.Amount} moved to {nextCutOff.Name}",
                EmployeeIdNumber = deduction.Record.IDNumber,
                EmployeeName = deduction.Record.Name,
                UserFullName = String.Concat(user.FirstName, " ", user.LastName),
                Status = "Moved",
                RecordId = deduction.Record.Id,
                Record = null!,
                DeductionId = deduction.Id,
                Deduction = null!,
            };

            await _historyRepository.AddAsync(history);

            return Result<object>.Success(null, "Deduction successfully moved.");
        }
    }
}

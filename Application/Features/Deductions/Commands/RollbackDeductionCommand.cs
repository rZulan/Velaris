using Application.Common;
using Application.Common.Interfaces;
using Domain.Entities;
using Domain.Helpers;
using MediatR;
using System.Net;

namespace Application.Features.Deductions.Commands
{
    public record RollbackDeductionCommand(int UserId, int DeductionId) : IRequest<Result<object>>;
    public class RollbackDeductionCommandHandler : IRequestHandler<RollbackDeductionCommand, Result<object>>
    {
        private readonly IDeductionRepository _repository;
        private readonly IRecordRepository _recordRepository;
        private readonly IUserRepository _userRepository;
        private readonly IHistoryRepository _historyRepository;

        public RollbackDeductionCommandHandler(IDeductionRepository repository, IRecordRepository recordRepository, IUserRepository userRepository, IHistoryRepository historyRepository)
        {
            _repository = repository;
            _recordRepository = recordRepository;
            _userRepository = userRepository;
            _historyRepository = historyRepository;
        }

        public async Task<Result<object>> Handle(RollbackDeductionCommand request, CancellationToken cancellationToken)
        {
            var deduction = await _repository.GetByIdAsync(request.DeductionId);
            var user = await _userRepository.GetByIdAsync(request.UserId, false);

            if (deduction == null)
            {
                return Result<object>.Failure("Deduction not found.", HttpStatusCode.NotFound);
            }

            if (user == null)
            {
                return Result<object>.Failure("User not found.", HttpStatusCode.NotFound);
            }

            if (deduction.Record.RecordList.Records.Any(r => r.Deductions.Any(x => x.IsActive == true && x.CutOff.IsExported == true)))
            {
                return Result<object>.Failure("Rollback not allowed. One or more related deductions have already been exported.");
            }

            var recordDeductions = deduction.Record.Deductions;

            foreach (var d in recordDeductions)
            {
                d.IsActive = false;
            }

            await _recordRepository.UpdateAsync(deduction.Record);

            var history = new History
            {
                Timestamp = TimeHelper.NowGmt8,
                Action = $"Rolled back all deductions of Transaction ID {deduction.Record.Id}",
                EmployeeIdNumber = deduction.Record.IDNumber,
                EmployeeName = deduction.Record.Name,
                UserFullName = String.Concat(user.FirstName, " ", user.LastName),
                Status = "Rolled Back",
                RecordId = deduction.Record.Id,
                Record = null!,
                DeductionId = deduction.Id,
                Deduction = null!,
            };

            await _historyRepository.AddAsync(history);

            return Result<object>.Success(null, "Deduction rollback successful.");
        }
    }
}

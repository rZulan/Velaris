using Application.Common;
using Application.Common.Interfaces;
using Application.Common.MiscModels;
using Application.Features.Deductions.DTOs;
using Domain.Entities;
using MediatR;

namespace Application.Features.Deductions.Queries
{
    public record GetAllDeductionsQuery(PaginationParams PaginationParams, ActiveParams ActiveParams, SearchParams SearchParams, int Year, int Month, bool Period) : IRequest<Result<IEnumerable<DeductionDTO>>>;
    public class GetAllDeductionsQueryHandler : IRequestHandler<GetAllDeductionsQuery, Result<IEnumerable<DeductionDTO>>>
    {
        private readonly IDeductionRepository _repository;
        private readonly ICutOffRepository _cutOffRepository;
        private readonly IRecordRepository _recordRepository;

        public GetAllDeductionsQueryHandler(IDeductionRepository repository, ICutOffRepository cutOffRepository, IRecordRepository recordRepository)
        {
            _repository = repository;
            _cutOffRepository = cutOffRepository;
            _recordRepository = recordRepository;

        }
        public async Task<Result<IEnumerable<DeductionDTO>>> Handle(GetAllDeductionsQuery request, CancellationToken cancellationToken)
        {
            var deductions = Enumerable.Empty<Deduction>();

            var cutOff = await _cutOffRepository.GetByDateAsync(request.Year, request.Month, request.Period);

            if (cutOff == null)
            {
                return Result<IEnumerable<DeductionDTO>>.Failure("Cut-Off not found.");
            }

            deductions = await _repository.GetAllAsync(request.PaginationParams, request.ActiveParams, request.SearchParams, cutOff);

            var deductionsDTO = deductions.Select(p => new DeductionDTO
            {
                Id = p.Id,
                Amount = p.Amount,
                DeductionStatus = p.DeductionStatus,
                CutOffId = p.CutOffId,
                PendingReason = p.PendingReason,
                PendingRemarks = p.PendingRemarks,
                RecordEmployeeName = p.Record.Name,
                RecordEmployeeInfo = p.Record.IDNumber,
                RecordPayGroup = p.Record.PayGroup,
                RecordPayElementCode = p.Record.Category,
                RecordAdjustment = p.Record.Adjustment,
                RecordRemarks = p.Record.Remarks,
                RecordCutOffOrigin = p.CutOff.Name,
                IsExported = cutOff.IsExported,
                IsActive = p.IsActive,
            });

            return Result<IEnumerable<DeductionDTO>>.Success(deductionsDTO);
        }
    }
}

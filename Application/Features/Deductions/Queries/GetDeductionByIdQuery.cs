using Application.Common;
using Application.Common.Interfaces;
using Application.Features.Deductions.DTOs;
using MediatR;
using System.Net;

namespace Application.Features.Deductions.Queries
{
    public record GetDeductionByIdQuery(int Id) : IRequest<Result<DeductionDTO>?>;
    public class GetDeductionByIdQueryHandler : IRequestHandler<GetDeductionByIdQuery, Result<DeductionDTO>?>
    {
        private readonly IDeductionRepository _repository;
        public GetDeductionByIdQueryHandler(IDeductionRepository repository)
        {
            _repository = repository;
        }

        public async Task<Result<DeductionDTO>?> Handle(GetDeductionByIdQuery request, CancellationToken cancellationToken)
        {
            var deduction = await _repository.GetByIdAsync(request.Id);

            if (deduction == null)
            {
                return Result<DeductionDTO>.Failure($"Deduction with Id {request.Id} not found.", HttpStatusCode.NotFound);
            }

            var deductionDTO = new DeductionDTO
            {
                Amount = deduction.Amount,
                DeductionStatus = deduction.DeductionStatus,
                CutOffId = deduction.CutOffId,
                PendingReason = deduction.PendingReason,
                PendingRemarks = deduction.PendingRemarks,
                IsActive = deduction.IsActive,
            };

            return Result<DeductionDTO>.Success(deductionDTO);
        }
    }
}

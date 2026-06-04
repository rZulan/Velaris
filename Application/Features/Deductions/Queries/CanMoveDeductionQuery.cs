using Application.Common;
using Application.Common.Interfaces;
using Application.Features.RecordLists.DTOs;
using MediatR;

namespace Application.Features.RecordLists.DTOs
{
    public class CanMoveDeductionDTO
    {
        public bool CanMove { get; set; }
    }
}

namespace Application.Features.Deductions.Queries
{
    public record class CanMoveDeductionQuery(int DeductionId) : IRequest<Result<CanMoveDeductionDTO>>;
    public class CanMoveDeductionQueryHandler : IRequestHandler<CanMoveDeductionQuery, Result<CanMoveDeductionDTO>>
    {
        private readonly IDeductionRepository _repository;

        public CanMoveDeductionQueryHandler(IDeductionRepository repository)
        {
            _repository = repository;
        }

        public async Task<Result<CanMoveDeductionDTO>> Handle(CanMoveDeductionQuery request, CancellationToken cancellationToken)
        {
            var canExportDTO = new CanMoveDeductionDTO
            {
                CanMove = await _repository.CanMoveAsync(request.DeductionId)
            };

            return Result<CanMoveDeductionDTO>.Success(canExportDTO);
        }
    }
}

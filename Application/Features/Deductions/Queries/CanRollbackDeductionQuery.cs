using Application.Common;
using Application.Common.Interfaces;
using Application.Features.RecordLists.DTOs;
using MediatR;

namespace Application.Features.RecordLists.DTOs
{
    public class CanRollbackDeductionDTO
    {
        public bool CanRollback { get; set; }
    }
}

namespace Application.Features.Deductions.Queries
{
    public record class CanRollbackDeductionQuery(int DeductionId) : IRequest<Result<CanRollbackDeductionDTO>>;
    public class CanRollbackDeductionQueryHandler : IRequestHandler<CanRollbackDeductionQuery, Result<CanRollbackDeductionDTO>>
    {
        private readonly IDeductionRepository _repository;

        public CanRollbackDeductionQueryHandler(IDeductionRepository repository)
        {
            _repository = repository;
        }

        public async Task<Result<CanRollbackDeductionDTO>> Handle(CanRollbackDeductionQuery request, CancellationToken cancellationToken)
        {
            var canRollbackDTO = new CanRollbackDeductionDTO
            {
                CanRollback = await _repository.CanRollbackAsync(request.DeductionId)
            };

            return Result<CanRollbackDeductionDTO>.Success(canRollbackDTO);
        }
    }
}

using Application.Common;
using Application.Common.Interfaces;
using Application.Features.RecordLists.DTOs;
using MediatR;

namespace Application.Features.RecordLists.DTOs
{
    public class CanExportDeductionDTO
    {
        public bool CanDeductAndExport { get; set; }
        public bool CanExport { get; set; }
    }
}

namespace Application.Features.Deductions.Queries
{
    public record class CanExportDeductionQuery(int Year, int Month, bool Period) : IRequest<Result<CanExportDeductionDTO>>;
    public class CanExportDeductionQueryHandler : IRequestHandler<CanExportDeductionQuery, Result<CanExportDeductionDTO>>
    {
        private readonly IDeductionRepository _repository;

        public CanExportDeductionQueryHandler(IDeductionRepository repository)
        {
            _repository = repository;
        }

        public async Task<Result<CanExportDeductionDTO>> Handle(CanExportDeductionQuery request, CancellationToken cancellationToken)
        {
            var canExportDTO = new CanExportDeductionDTO
            {
                CanDeductAndExport = await _repository.CanDeductAndExportAsync(request.Year, request.Month, request.Period),
                CanExport = await _repository.CanExportAsync(request.Year, request.Month, request.Period),
            };

            return Result<CanExportDeductionDTO>.Success(canExportDTO);
        }
    }
}

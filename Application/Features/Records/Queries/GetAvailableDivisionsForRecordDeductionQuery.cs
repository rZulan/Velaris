using Application.Common;
using Application.Common.Interfaces;
using MediatR;
using System.Net;

namespace Application.Features.Records.Queries
{
    public record GetAvailableDivisionsForRecordDeductionQuery(int RecordId) : IRequest<Result<int>>;
    public class GetAvailableDivisionsForRecordDeductionQueryHandler : IRequestHandler<GetAvailableDivisionsForRecordDeductionQuery, Result<int>>
    {
        private readonly IRecordRepository _repository;

        public GetAvailableDivisionsForRecordDeductionQueryHandler(IRecordRepository recordRepository, ICutOffRepository cutOffRepository)
        {
            _repository = recordRepository;
        }

        public async Task<Result<int>> Handle(GetAvailableDivisionsForRecordDeductionQuery request, CancellationToken cancellationToken)
        {
            var record = await _repository.GetByIdAsync(request.RecordId);

            if (record == null)
            {
                return Result<int>.Failure("Record not found", HttpStatusCode.NotFound);
            }

            var returnDivisions = await _repository.GetCutOffCountFromAsync(record.RecordList.CutOff);

            return Result<int>.Success(returnDivisions);
        }
    }
}
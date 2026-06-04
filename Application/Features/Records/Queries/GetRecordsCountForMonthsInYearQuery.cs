using Application.Common;
using Application.Common.Interfaces;
using MediatR;

namespace Application.Features.Records.Queries
{
    public record GetRecordsCountForMonthsInYearQuery(int Year, bool? IncludeWithDeductions) : IRequest<Result<List<RecordsCount>>>;
    public class GetRecordsCountForMonthsInYearQueryHandler : IRequestHandler<GetRecordsCountForMonthsInYearQuery, Result<List<RecordsCount>>>
    {
        private readonly IRecordRepository _repository;

        public GetRecordsCountForMonthsInYearQueryHandler(IRecordRepository repository)
        {
            _repository = repository;
        }

        public async Task<Result<List<RecordsCount>>> Handle(GetRecordsCountForMonthsInYearQuery request, CancellationToken cancellationToken)
        {
            var counts = await _repository.GetRecordsCountForMonthsInAYear(request.Year, request.IncludeWithDeductions);
            return Result<List<RecordsCount>>.Success(counts);
        }
    }
}

using Application.Common.Interfaces;
using Application.Common.MiscModels;
using MediatR;

namespace Application.Features.Deductions.Queries
{
    public record GetAllDeductionsCountQuery(ActiveParams ActiveParams, SearchParams SearchParams, int Year, int Month, bool? Period) : IRequest<int>;
    public class GetAllDeductionsCountQueryHandler : IRequestHandler<GetAllDeductionsCountQuery, int>
    {
        private readonly IDeductionRepository _repository;
        private readonly ICutOffRepository _cutOffRepository;

        public GetAllDeductionsCountQueryHandler(IDeductionRepository repository, ICutOffRepository cutOffRepository)
        {
            _repository = repository;
            _cutOffRepository = cutOffRepository;
        }
        public async Task<int> Handle(GetAllDeductionsCountQuery request, CancellationToken cancellationToken)
        {
            var cutOff = await _cutOffRepository.GetByDateAsync(request.Year, request.Month, request.Period);
            var count = await _repository.GetTotalCountAsync(request.ActiveParams, request.SearchParams, cutOff);

            return count;
        }
    }
}

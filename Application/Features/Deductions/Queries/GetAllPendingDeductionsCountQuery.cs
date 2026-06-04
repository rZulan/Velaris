using Application.Common.Interfaces;
using Application.Common.MiscModels;
using MediatR;

namespace Application.Features.Deductions.Queries
{
    public record GetAllPendingDeductionsCountQuery(ActiveParams ActiveParams, SearchParams SearchParams, int Year, int Month, bool Period) : IRequest<int>;
    public class GetAllPendingDeductionsCountQueryHandler : IRequestHandler<GetAllPendingDeductionsCountQuery, int>
    {
        private readonly IDeductionRepository _repository;
        private readonly ICutOffRepository _cutOffRepository;

        public GetAllPendingDeductionsCountQueryHandler(IDeductionRepository repository, ICutOffRepository cutOffRepository)
        {
            _repository = repository;
            _cutOffRepository = cutOffRepository;
        }
        public async Task<int> Handle(GetAllPendingDeductionsCountQuery request, CancellationToken cancellationToken)
        {
            var nextMonth = request.Month;
            var nextPeriod = request.Period;

            if (!request.Period)
            {
                nextPeriod = true;
            }
            else
            {
                nextPeriod = false;

                if (request.Month == 12)
                {
                    nextMonth = 1;
                }
                else
                {
                    nextMonth = request.Month + 1;
                }
            }

            var cutOff = await _cutOffRepository.GetByDateAsync(request.Year, nextMonth, nextPeriod);
            var count = await _repository.GetTotalCountAsync(request.ActiveParams, request.SearchParams, cutOff);

            return count;
        }
    }
}

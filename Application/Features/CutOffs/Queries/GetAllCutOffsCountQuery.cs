using Application.Common.Interfaces;
using Application.Common.MiscModels;
using MediatR;

namespace Application.Features.CutOffs.Queries
{
    public record GetAllCutOffsCountQuery(ActiveParams ActiveParams, SearchParams SearchParams, int Year) : IRequest<int>;
    public class GetAllCutOffsCountQueryHandler : IRequestHandler<GetAllCutOffsCountQuery, int>
    {
        private readonly ICutOffRepository _repository;
        public GetAllCutOffsCountQueryHandler(ICutOffRepository repository)
        {
            _repository = repository;
        }

        public async Task<int> Handle(GetAllCutOffsCountQuery request, CancellationToken cancellationToken)
        {
            var count = await _repository.GetTotalCountAsync(request.ActiveParams, request.SearchParams, request.Year);

            return count;
        }
    }
}

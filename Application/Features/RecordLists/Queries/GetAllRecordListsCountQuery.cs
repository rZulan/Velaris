using Application.Common.Interfaces;
using Application.Common.MiscModels;
using MediatR;

namespace Application.Features.RecordLists.Queries
{
    public record GetAllRecordListsCountQuery(int CategoryId, ActiveParams ActiveParams, SearchParams SearchParams, bool? IsUploaded, bool? IsDummy) : IRequest<int>;
    public class GetAllRecordListsCountQueryHandler : IRequestHandler<GetAllRecordListsCountQuery, int>
    {
        private readonly IRecordListRepository _repository;
        public GetAllRecordListsCountQueryHandler(IRecordListRepository repository)
        {
            _repository = repository;
        }
        public async Task<int> Handle(GetAllRecordListsCountQuery request, CancellationToken cancellationToken)
        {
            var count = await _repository.GetTotalCountAsync(request.CategoryId, request.ActiveParams, request.SearchParams, request.IsUploaded, request.IsDummy);

            return count;
        }
    }
}

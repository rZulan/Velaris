using Application.Common.Interfaces;
using Application.Common.MiscModels;
using MediatR;

namespace Application.Features.Categories.Queries
{
    public record GetAllCategoriesCountQuery(ActiveParams ActiveParams, SearchParams SearchParams) : IRequest<int>;
    public class GetAllCategoriesCountQueryHandler : IRequestHandler<GetAllCategoriesCountQuery, int>
    {
        private readonly ICategoryRepository _repository;
        public GetAllCategoriesCountQueryHandler(ICategoryRepository repository)
        {
            _repository = repository;
        }

        public async Task<int> Handle(GetAllCategoriesCountQuery request, CancellationToken cancellationToken)
        {
            var count = await _repository.GetTotalCountAsync(request.ActiveParams, request.SearchParams);

            return count;
        }
    }
}

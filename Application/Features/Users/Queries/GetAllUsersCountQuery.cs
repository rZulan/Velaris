using Application.Common.Interfaces;
using Application.Common.MiscModels;
using MediatR;

namespace Application.Features.Users.Queries
{
    public record GetAllUsersCountQuery(ActiveParams ActiveParams, SearchParams SearchParams) : IRequest<int>;
    public class GetAllUsersCountQueryHandler : IRequestHandler<GetAllUsersCountQuery, int>
    {
        private readonly IUserRepository _repository;
        public GetAllUsersCountQueryHandler(IUserRepository repository)
        {
            _repository = repository;
        }
        public async Task<int> Handle(GetAllUsersCountQuery request, CancellationToken cancellationToken)
        {
            var count = await _repository.GetTotalCountAsync(request.ActiveParams, request.SearchParams);

            return count;
        }
    }
}

using Application.Common;
using Application.Common.Interfaces;
using Application.Common.MiscModels;
using Application.Features.CutOffs.DTOs;
using MediatR;

namespace Application.Features.CutOffs.Queries
{
    public record GetAllCutOffsQuery(PaginationParams PaginationParams, ActiveParams ActiveParams, SearchParams SearchParams, int Year) : IRequest<Result<IEnumerable<CutOffDTO>>>;
    public class GetAllCutOffsQueryHandler : IRequestHandler<GetAllCutOffsQuery, Result<IEnumerable<CutOffDTO>>>
    {
        private readonly ICutOffRepository _repository;
        public GetAllCutOffsQueryHandler(ICutOffRepository repository)
        {
            _repository = repository;
        }

        public async Task<Result<IEnumerable<CutOffDTO>>> Handle(GetAllCutOffsQuery request, CancellationToken cancellationToken)
        {
            var cutOffs = await _repository.GetAllAsync(request.PaginationParams, request.ActiveParams, request.SearchParams, request.Year);

            var cutOffsDTO = cutOffs.Select(c => new CutOffDTO
            {
                Id = c.Id,
                Name = c.Name,
                Year = c.Year,
                Month = c.Month,
                Period = c.Period,
                UploadWindow = c.UploadWindow,
                IsExported = c.IsExported,
                IsActive = c.IsActive,
            });

            return Result<IEnumerable<CutOffDTO>>.Success(cutOffsDTO);
        }
    }
}

using Application.Common;
using Application.Common.Interfaces;
using Application.Features.CutOffs.DTOs;
using MediatR;

namespace Application.Features.CutOffs.Queries
{
    public record GetCutOffByIdQuery(int Id) : IRequest<Result<CutOffDTO>?>;
    public class GetCutOffByIdHandler : IRequestHandler<GetCutOffByIdQuery, Result<CutOffDTO>?>
    {
        private readonly ICutOffRepository _repository;
        public GetCutOffByIdHandler(ICutOffRepository repository)
        {
            _repository = repository;
        }

        public async Task<Result<CutOffDTO>?> Handle(GetCutOffByIdQuery request, CancellationToken cancellationToken)
        {
            var cutOff = await _repository.GetByIdAsync(request.Id);

            if (cutOff == null)
            {
                return Result<CutOffDTO>.Failure("Cut-Off not found", System.Net.HttpStatusCode.NotFound);
            }

            var cutOffDTO = new CutOffDTO
            {
                Id = cutOff.Id,
                Name = cutOff.Name,
                Year = cutOff.Year,
                Month = cutOff.Month,
                Period = cutOff.Period,
                UploadWindow = cutOff.UploadWindow,
                IsExported = cutOff.IsExported,
                IsActive = cutOff.IsActive,
            };

            return Result<CutOffDTO>.Success(cutOffDTO);
        }
    }
}

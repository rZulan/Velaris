using Application.Common;
using Application.Common.Interfaces;
using Application.Features.RecordLists.DTOs;
using MediatR;

namespace Application.Features.RecordLists.DTOs
{
    public class CanEditCutOffDTO
    {
        public bool CanEdit { get; set; }
    }
}

namespace Application.Features.Deductions.Queries
{
    public record class CanEditCutOffQuery(int CutOffId) : IRequest<Result<CanEditCutOffDTO>>;
    public class CanEditCutOffQueryHandler : IRequestHandler<CanEditCutOffQuery, Result<CanEditCutOffDTO>>
    {
        private readonly ICutOffRepository _repository;

        public CanEditCutOffQueryHandler(ICutOffRepository repository)
        {
            _repository = repository;
        }

        public async Task<Result<CanEditCutOffDTO>> Handle(CanEditCutOffQuery request, CancellationToken cancellationToken)
        {
            var canEditDTO = new CanEditCutOffDTO
            {
                CanEdit = await _repository.CanEditAsync(request.CutOffId)
            };

            return Result<CanEditCutOffDTO>.Success(canEditDTO);
        }
    }
}

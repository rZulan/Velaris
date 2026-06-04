using Application.Common;
using Application.Common.Interfaces;
using Application.Features.CutOffs.DTOs;
using Domain.Entities.Setup;
using Domain.Helpers;
using MediatR;
using System.Net;

namespace Application.Features.CutOffs.Commands
{
    public record CreateCutOffCommand(CreateCutOffDTO CreateCutOffDTO) : IRequest<Result<object>>;
    public class CreateCutOffCommandHandler : IRequestHandler<CreateCutOffCommand, Result<object>>
    {
        private readonly ICutOffRepository _repository;
        public CreateCutOffCommandHandler(ICutOffRepository repository)
        {
            _repository = repository;
        }

        public async Task<Result<object>> Handle(CreateCutOffCommand request, CancellationToken cancellationToken)
        {
            var existing = await _repository.CheckDuplicateAsync(request.CreateCutOffDTO.Id, request.CreateCutOffDTO.Name);

            if (existing.NameDuplicate && !string.IsNullOrEmpty(request.CreateCutOffDTO.Name))
            {
                return Result<object>.Failure($"Cut-Off with Name '{request.CreateCutOffDTO.Name}' already exists.", HttpStatusCode.Conflict);
            }

            if (request.CreateCutOffDTO.Year < TimeHelper.NowGmt8.Year - 1)
            {
                return Result<object>.Failure($"Cut-Off Year must be beyond {TimeHelper.NowGmt8.Year - 1}.", HttpStatusCode.BadRequest);
            }

            if (request.CreateCutOffDTO.Month <= 0 || request.CreateCutOffDTO.Month > 12)
            {
                return Result<object>.Failure($"Cut-Off Month must be between 1 and 12.", HttpStatusCode.BadRequest);
            }

            if (!(request.CreateCutOffDTO.UploadWindow == 3 || request.CreateCutOffDTO.UploadWindow == 5))
            {
                return Result<object>.Failure($"Cut-Off Upload Window must be either 3 or 5 days.", HttpStatusCode.BadRequest);
            }

            var cutOff = new CutOff
            {
                Name = request.CreateCutOffDTO.Name,
                Year = request.CreateCutOffDTO.Year,
                Month = request.CreateCutOffDTO.Month,
                Period = request.CreateCutOffDTO.Period,
                UploadWindow = request.CreateCutOffDTO.UploadWindow
            };

            await _repository.AddAsync(cutOff);

            return Result<object>.Success(cutOff.Id, "CutOff created successfully.");
        }
    }
}

using Application.Common;
using Application.Common.Interfaces;
using Application.Features.CutOffs.DTOs;
using Domain.Helpers;
using MediatR;
using System.Net;

namespace Application.Features.CutOffs.Commands
{
    public record PatchCutOffCommand(int Id, CreateCutOffDTO CreateCutOffDTO) : IRequest<Result<object>>;
    public class PatchCutOffCommandHandler : IRequestHandler<PatchCutOffCommand, Result<object>>
    {
        private readonly ICutOffRepository _repository;
        public PatchCutOffCommandHandler(ICutOffRepository repository)
        {
            _repository = repository;
        }

        public async Task<Result<object>> Handle(PatchCutOffCommand request, CancellationToken cancellationToken)
        {
            var cutOff = await _repository.GetByIdAsync(request.Id);

            if (cutOff == null)
            {
                return Result<object>.Failure($"Cut-Off with Id {request.Id} not found.", HttpStatusCode.NotFound);
            }

            var now = TimeHelper.NowGmt8;

            var Year = now.Year;
            var Month = now.Month;
            var Period = now.Day > 15;

            if (Period == true)
            {
                Period = false;
            }
            else
            {
                Period = true;
                Month--;

                if (Month == 0)
                {
                    Month = 12;
                    Year--;
                }
            }

            var uploadWindowMonth = cutOff.Period == true ? Month + 1 : Month;
            var uploadWindowYear = Year;

            if (uploadWindowMonth == 13)
            {
                uploadWindowMonth = 1;
                uploadWindowYear++;
            }

            //if (cutOff.Year < Year || (cutOff.Year == Year && cutOff.Period == false && cutOff.Month < Month) || (cutOff.Year == Year && cutOff.Month == Month && (Period == true && cutOff.Period == false)) || now.Year == uploadWindowYear && now.Month == uploadWindowMonth && (now.Day > (cutOff.Period == false ? cutOff.UploadWindow : 15 + cutOff.UploadWindow)))
            //{
            //    return false;
            //}

            if (cutOff == null)
            {
                return Result<object>.Failure($"Cut-Off with Id {request.Id} not found.", HttpStatusCode.NotFound);
            }

            var existing = await _repository.CheckDuplicateAsync(request.Id, request.CreateCutOffDTO.Name);

            if (!string.IsNullOrEmpty(request.CreateCutOffDTO.Name))
            {
                if (existing.NameDuplicate)
                {
                    return Result<object>.Failure($"Cut-Off with Name '{request.CreateCutOffDTO.Name}' already exists.", HttpStatusCode.Conflict);
                }

                cutOff.Name = request.CreateCutOffDTO.Name;
            }

            if (cutOff.Year < Year || (cutOff.Year == Year && cutOff.Period == false && cutOff.Month < Month) || (cutOff.Year == Year && cutOff.Month == Month && (Period == true && cutOff.Period == false)) || now.Year == uploadWindowYear && now.Month == uploadWindowMonth && (now.Day > (cutOff.Period == false ? cutOff.UploadWindow : 15 + cutOff.UploadWindow)))
            {
                return Result<object>.Failure($"Cannot update Cut-Off that has already passed.", HttpStatusCode.BadRequest);
            }

            if (request.CreateCutOffDTO.Year != 0)
            {
                if ((request.CreateCutOffDTO.Year < 2000 || request.CreateCutOffDTO.Year > 2100))
                {
                    return Result<object>.Failure($"Cut-Off Year must be between 2000 and 2100.", HttpStatusCode.BadRequest);
                }

                cutOff.Year = request.CreateCutOffDTO.Year;
            }

            if (request.CreateCutOffDTO.Month != 0)
            {
                if ((request.CreateCutOffDTO.Month <= 0 || request.CreateCutOffDTO.Month > 12))
                {
                    return Result<object>.Failure($"Cut-Off Month must be between 1 and 12.", HttpStatusCode.BadRequest);
                }

                cutOff.Month = request.CreateCutOffDTO.Month;
            }

            if (request.CreateCutOffDTO.Period != null)
            {
                cutOff.Period = request.CreateCutOffDTO.Period;
            }

            if (request.CreateCutOffDTO.UploadWindow != 0)
            {
                if (!(request.CreateCutOffDTO.UploadWindow == 3 || request.CreateCutOffDTO.UploadWindow == 5))
                {
                    return Result<object>.Failure($"Cut-Off Upload Window must be either 3 or 5 days.", HttpStatusCode.BadRequest);
                }

                cutOff.UploadWindow = request.CreateCutOffDTO.UploadWindow;
            }

            await _repository.UpdateAsync(cutOff);

            return Result<object>.Success(null, "Cut-Off updated successfully.");
        }
    }
}

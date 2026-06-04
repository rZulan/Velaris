using Application.Common;
using Application.Common.Interfaces;
using Domain.Entities.Setup;
using MediatR;

namespace Application.Features.CutOffs.Commands
{
    public record PopulateYearCommand(int Year) : IRequest<Result<object>>;
    public class PopulateYearCommandHandler : IRequestHandler<PopulateYearCommand, Result<object>>
    {
        private readonly ICutOffRepository _repository;

        public PopulateYearCommandHandler(ICutOffRepository repository)
        {
            _repository = repository;
        }

        public async Task<Result<object>> Handle(PopulateYearCommand request, CancellationToken cancellationToken)
        {
            for (int month = 1; month <= 12; month++)
            {
                var monthName = new DateTime(request.Year, month, 1).ToString("MMMM");
                var existingFirst = await _repository.GetByDateAsync(request.Year, month, false);

                if (existingFirst == null)
                {
                    var cutOffFirst = new CutOff
                    {
                        Name = $"{monthName} {request.Year} 1st Cut-Off",
                        Year = request.Year,
                        Month = month,
                        Period = false
                    };
                    await _repository.AddAsync(cutOffFirst);
                }

                var existingSecond = await _repository.GetByDateAsync(request.Year, month, true);

                if (existingSecond == null)
                {
                    var cutOffSecond = new CutOff
                    {
                        Name = $"{monthName} {request.Year} 2nd Cut-Off",
                        Year = request.Year,
                        Month = month,
                        Period = true
                    };
                    await _repository.AddAsync(cutOffSecond);
                }
            }
            return Result<object>.Success(null, $"Cut-Offs for the year {request.Year} populated successfully.");
        }
    }
}

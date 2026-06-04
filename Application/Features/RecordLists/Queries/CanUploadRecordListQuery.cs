using Application.Common;
using Application.Common.Interfaces;
using Application.Features.RecordLists.DTOs;
using Domain.Helpers;
using MediatR;

namespace Application.Features.RecordLists.DTOs
{
    public class CanUploadRecordListDTO
    {
        public bool CanUpload { get; set; }
        public required string CutOffName { get; set; }
        public required string UploadWindow { get; set; }
    }
}

namespace Application.Features.RecordLists.Queries
{
    public record CanUploadRecordListQuery(int CategoryId) : IRequest<Result<CanUploadRecordListDTO>>;
    public class CanUploadRecordListQueryHandler : IRequestHandler<CanUploadRecordListQuery, Result<CanUploadRecordListDTO>>
    {
        private readonly IRecordListRepository _repository;
        private readonly ICutOffRepository _cutOffRepository;

        public CanUploadRecordListQueryHandler(IRecordListRepository recordListRepository, ICutOffRepository cutOffRepository)
        {
            _repository = recordListRepository;
            _cutOffRepository = cutOffRepository;
        }

        public async Task<Result<CanUploadRecordListDTO>> Handle(CanUploadRecordListQuery request, CancellationToken cancellationToken)
        {
            if (request.CategoryId <= 0)
            {
                return Result<CanUploadRecordListDTO>.Failure("Invalid Category Id");
            }

            var now = TimeHelper.NowGmt8;

            var Year = now.Year;
            var Month = now.Month;
            var Period = now.Day > 15;

            if (now.Day > 15)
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

            bool canUpload = await _repository.CanUploadAsync(request.CategoryId);
            var currentCutOff = await _cutOffRepository.GetByDateAsync(Year, Month, Period);

            string uploadWindowString = "Unknown";

            if (currentCutOff != null)
            {
                int uploadWindowDays = currentCutOff.UploadWindow;
                DateTime startDate;

                if (Period == false)
                {
                    startDate = new DateTime(Year, Month, 16);
                }
                else
                {
                    startDate = new DateTime(Year, Month, 1).AddMonths(1);
                }

                var dates = new List<string>();

                DateTime? lastDate = null;

                for (int i = 0; i < uploadWindowDays; i++)
                {
                    var date = startDate.AddDays(i);

                    if (lastDate == null || date.Month != lastDate.Value.Month)
                    {
                        dates.Add(date.ToString("MMMM d"));
                    }
                    else
                    {
                        dates.Add(date.Day.ToString());
                    }

                    lastDate = date;
                }
                uploadWindowString = string.Join(", ", dates);
            }

            return Result<CanUploadRecordListDTO>.Success(new CanUploadRecordListDTO
            {
                CanUpload = canUpload,
                CutOffName = currentCutOff?.Name ?? "Unknown",
                UploadWindow = uploadWindowString
            });
        }
    }
}

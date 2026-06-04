using Application.Common;
using Application.Common.Interfaces;
using Application.Common.MiscModels;
using Application.Features.Categories.DTOs;
using MediatR;

namespace Application.Features.Categories.Queries
{
    public record GetATOEMonitoringQuery(int Year)
        : IRequest<Result<ATOEMonitoringDTO>>;

    public class GetATOEMonitoringQueryHandler
        : IRequestHandler<GetATOEMonitoringQuery, Result<ATOEMonitoringDTO>>
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly IUserRepository _userRepository;
        private readonly IRecordListRepository _recordListRepository;
        private readonly ICutOffRepository _cutOffRepository;

        public GetATOEMonitoringQueryHandler(ICategoryRepository categoryRepository, IUserRepository userRepository, IRecordListRepository recordListRepository, ICutOffRepository cutOffRepository)
        {
            _categoryRepository = categoryRepository;
            _userRepository = userRepository;
            _recordListRepository = recordListRepository;
            _cutOffRepository = cutOffRepository;
        }

        public async Task<Result<ATOEMonitoringDTO>> Handle(
            GetATOEMonitoringQuery request,
            CancellationToken cancellationToken)
        {
            var cutOffs = await _cutOffRepository.GetByYearAsync(request.Year);

            if (cutOffs.Count != 24)
            {
                return Result<ATOEMonitoringDTO>.Failure("Cut-Offs are incomplete for this year!");
            }

            var cutOffLookup = cutOffs.ToDictionary(c => (c.Month, c.Period));

            var categories = await _categoryRepository.GetAllAsync(new PaginationParams(), new ActiveParams(), new SearchParams());

            var result = new ATOEMonitoringDTO();

            foreach (var category in categories)
            {
                var consolidators =
                    await _userRepository.GetAllConsolidatorsForCategory(category.Id);

                var consolidatorStatuses = new List<ConsolidatorStatusDTO>();

                foreach (var consolidator in consolidators)
                {
                    var recordLists =
                        await _recordListRepository
                            .GetLatestByYearCategoryAndConsolidatorAsync(
                                request.Year,
                                category.Id,
                                consolidator.Id);

                    var recordListLookup = recordLists.ToDictionary(rl => rl.CutOffId);

                    var monthlyStatus = new List<MonthlyStatusDTO>();

                    var currentMonth = 1;
                    var currentPeriod = false;

                    for (int i = 0; i < 24; i++)
                    {
                        var cutOff = cutOffLookup[(currentMonth, currentPeriod)];

                        recordListLookup.TryGetValue(cutOff.Id, out var recordList);

                        bool? isDummy = recordList switch
                        {
                            null => null,
                            { IsDummy: true } => true,
                            { IsDummy: false } => false
                        };

                        monthlyStatus.Add(new MonthlyStatusDTO
                        {
                            Month = currentMonth,
                            Period = currentPeriod,
                            Status = recordList != null ? recordList.Records.Any(r => r.IsActive == true && r.Deductions.Any(d => d.IsActive == true)) : null,
                            IsDummy = isDummy
                        });

                        currentMonth = currentPeriod ? currentMonth + 1 : currentMonth;
                        currentPeriod = !currentPeriod;
                    }

                    consolidatorStatuses.Add(new ConsolidatorStatusDTO
                    {
                        ConsolidatorName = $"{consolidator.FirstName} {consolidator.LastName}",
                        MonthlyStatus = monthlyStatus
                    });
                }

                result.Categories.Add(new CategoriesATOEMonitoringDTO
                {
                    Id = category.Id,
                    CategoryName = category.Name,
                    Consolidators = consolidatorStatuses
                });
            }

            return Result<ATOEMonitoringDTO>.Success(result);
        }
    }
}

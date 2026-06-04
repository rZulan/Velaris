using Application.Common;
using Application.Common.Interfaces;
using Domain.Entities.Syncs;
using MediatR;

namespace Application.Features.SedarSync.Commands
{
    public record SedarSyncCommand : IRequest<Result<object>>;

    public class SedarSyncCommandHandler : IRequestHandler<SedarSyncCommand, Result<object>>
    {
        private readonly ISedarApiService _sedarApiService;
        private readonly ISedarApiRepository _sedarApiRepository;

        public SedarSyncCommandHandler(ISedarApiService sedarApiService, ISedarApiRepository sedarApiRepository)
        {
            _sedarApiService = sedarApiService;
            _sedarApiRepository = sedarApiRepository;
        }

        public async Task<Result<object>> Handle(SedarSyncCommand request, CancellationToken cancellationToken)
        {
            var data = await _sedarApiService.SyncAll();

            if (data == null || data.Result == null)
            {
                return Result<object>.Failure("No employee data returned from SEDAR API.");
            }

            var sedar = data.Result.Select(emp => new Sedar
            {
                EmployeePrefix = emp.GeneralInformation?.Prefix ?? string.Empty,
                EmployeeId = emp.GeneralInformation?.IdNumber ?? string.Empty,
                FirstName = emp.GeneralInformation?.FirstName ?? string.Empty,
                MiddleName = emp.GeneralInformation?.MiddleName ?? string.Empty,
                LastName = emp.GeneralInformation?.LastName ?? string.Empty,
                Suffix = emp.GeneralInformation?.Suffix ?? string.Empty,
                Position = emp.Position?.PositionTitle ?? string.Empty,
                DepartmentName = emp.Position?.Charging?.DepartmentName ?? string.Empty,
                CompanyName = emp.Position?.Charging?.CompanyName ?? string.Empty,
                PayGroup = emp.Position?.JobBand ?? string.Empty
            }).ToList();

            await _sedarApiRepository.SyncAsync(sedar);

            return Result<object>.Success(null, "Successfully Synced Sedar Data");
        }
    }
}

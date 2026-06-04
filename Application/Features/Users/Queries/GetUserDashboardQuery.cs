using Application.Common;
using Application.Common.Interfaces;
using MediatR;

namespace Application.Features.Users.Queries
{
    public class UserDashboardDTO
    {
        public required string EmployeeIdNumber { get; set; }
        public required string EmployeeName { get; set; }
        public decimal TotalAdvances { get; set; }
        public decimal TotalDeducted { get; set; }
        public decimal TotalPending { get; set; }
        public List<UserDashboardRecordsDTO> Records { get; set; } = [];
    }

    public class UserDashboardRecordsDTO
    {
        public DateTime? Date { get; set; }
        public decimal Amount { get; set; }
        public string Status { get; set; } = string.Empty;
        public int ProgressDeducted { get; set; }
        public int ProgressTotal { get; set; }
        public List<string> CutOffNames { get; set; } = [];
    }

    public record GetUserDashboardQuery(int UserId, int Year, int Month) : IRequest<Result<UserDashboardDTO>>;

    public class GetUserDashboardQueryHandler : IRequestHandler<GetUserDashboardQuery, Result<UserDashboardDTO>>
    {
        private readonly IUserRepository _repository;
        private readonly IRecordRepository _recordRepository;

        public GetUserDashboardQueryHandler(IUserRepository repository, IRecordRepository recordRepository)
        {
            _repository = repository;
            _recordRepository = recordRepository;
        }

        public async Task<Result<UserDashboardDTO>> Handle(GetUserDashboardQuery request, CancellationToken cancellationToken)
        {
            var user = await _repository.GetByIdAsync(request.UserId, false);

            if (user == null)
            {
                return Result<UserDashboardDTO>.Failure("User not found.", System.Net.HttpStatusCode.NotFound);
            }


            string employeePrefix = user.EmployeePrefix;
            string employeeId = user.EmployeeId;

            var employee = await _recordRepository.GetEmployeeDashboardAsync(employeePrefix, employeeId, request.Year, request.Month);

            return Result<UserDashboardDTO>.Success(employee);
        }
    }
}

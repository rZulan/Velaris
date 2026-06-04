using Application.Common;
using Application.Common.Interfaces;
using Application.Features.Histories.DTOs;
using MediatR;

namespace Application.Features.Historys.Queries
{
    public record GetHistoryByIdQuery(int Id) : IRequest<Result<HistoryDTO>?>;
    public class GetHistoryByIdHandler : IRequestHandler<GetHistoryByIdQuery, Result<HistoryDTO>?>
    {
        private readonly IHistoryRepository _repository;
        public GetHistoryByIdHandler(IHistoryRepository repository)
        {
            _repository = repository;
        }

        public async Task<Result<HistoryDTO>?> Handle(GetHistoryByIdQuery request, CancellationToken cancellationToken)
        {
            var history = await _repository.GetByIdAsync(request.Id);

            if (history == null)
            {
                return Result<HistoryDTO>.Failure("Cut-Off not found", System.Net.HttpStatusCode.NotFound);
            }

            var historyDTO = new HistoryDTO
            {
                Id = history.Id,
                Date = history.Timestamp.Date,
                Time = history.Timestamp.TimeOfDay,
                Action = history.Action,
                EmployeeIdNumber = history.EmployeeIdNumber,
                EmployeeName = history.EmployeeName,
                UserFullName = history.UserFullName,
                Status = history.Status,
                RecordId = history.RecordId,
                DeductionId = history.DeductionId
            };

            return Result<HistoryDTO>.Success(historyDTO);
        }
    }
}

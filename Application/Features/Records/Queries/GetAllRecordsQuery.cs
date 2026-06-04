using Application.Common;
using Application.Common.Interfaces;
using Application.Common.MiscModels;
using Application.Features.Records.DTOs;
using MediatR;

namespace Application.Features.Records.Queries
{
    public record GetAllRecordsQuery(PaginationParams PaginationParams, ActiveParams ActiveParams, SearchParams SearchParams, bool? IncludeWithDeductions, int Year, int Month, bool Period, string? EmployeePrefix, string? EmployeeId) : IRequest<Result<IEnumerable<RecordDTO>>>;
    public class GetAllRecordsQueryHandler : IRequestHandler<GetAllRecordsQuery, Result<IEnumerable<RecordDTO>>>
    {
        private readonly IRecordRepository _repository;
        private readonly ICutOffRepository _cutOffRepository;

        public GetAllRecordsQueryHandler(IRecordRepository repository, ICutOffRepository cutOffRepository)
        {
            _repository = repository;
            _cutOffRepository = cutOffRepository;
        }
        public async Task<Result<IEnumerable<RecordDTO>>> Handle(GetAllRecordsQuery request, CancellationToken cancellationToken)
        {
            var cutOff = await _cutOffRepository.GetByDateAsync(request.Year, request.Month, request.Period);

            if (cutOff == null)
            {
                return Result<IEnumerable<RecordDTO>>.Failure("Cut-Off not found.");
            }

            var records = await _repository.GetAllAsync(request.PaginationParams, request.ActiveParams, request.SearchParams, cutOff, request.IncludeWithDeductions, request.EmployeePrefix, request.EmployeeId);

            var recordsDTO = records.Select(p => new RecordDTO
            {
                Id = p.Id,
                Name = p.Name,
                IDNumber = p.IDNumber,
                Date = p.Date,
                StoreName = p.StoreName,
                Remarks = p.Remarks,
                Amount = p.Amount,
                Category = p.Category,
                RecordListId = p.RecordListId,
                UserId = p.UserId,
                PayGroup = p.PayGroup,
                Adjustment = p.Adjustment,
                IsActive = p.IsActive,
            });

            return Result<IEnumerable<RecordDTO>>.Success(recordsDTO);
        }
    }
}

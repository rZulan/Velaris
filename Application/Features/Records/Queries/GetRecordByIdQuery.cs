using Application.Common;
using Application.Common.Interfaces;
using Application.Features.Records.DTOs;
using MediatR;
using System.Net;

namespace Application.Features.Records.Queries
{
    public record GetRecordByIdQuery(int Id) : IRequest<Result<RecordDTO>?>;
    public class GetRecordByIdQueryHandler : IRequestHandler<GetRecordByIdQuery, Result<RecordDTO>?>
    {
        private readonly IRecordRepository _repository;
        public GetRecordByIdQueryHandler(IRecordRepository repository)
        {
            _repository = repository;
        }

        public async Task<Result<RecordDTO>?> Handle(GetRecordByIdQuery request, CancellationToken cancellationToken)
        {
            var recordList = await _repository.GetByIdAsync(request.Id);

            if (recordList == null)
            {
                return Result<RecordDTO>.Failure("Record not found", HttpStatusCode.NotFound);
            }

            var recordDTO = new RecordDTO
            {
                Id = recordList.Id,
                Name = recordList.Name,
                IDNumber = recordList.IDNumber,
                Date = recordList.Date,
                StoreName = recordList.StoreName,
                Remarks = recordList.Remarks,
                Amount = recordList.Amount,
                Category = recordList.Category,
                RecordListId = recordList.RecordListId,
                IsActive = recordList.IsActive,
            };

            return Result<RecordDTO>.Success(recordDTO);
        }
    }
}

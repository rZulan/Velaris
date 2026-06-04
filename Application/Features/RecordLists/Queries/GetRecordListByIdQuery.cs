using Application.Common;
using Application.Common.Interfaces;
using Application.Features.RecordLists.DTOs;
using Application.Features.Records.DTOs;
using MediatR;
using System.Net;

namespace Application.Features.RecordLists.Queries
{
    public record GetRecordListByIdQuery(int Id) : IRequest<Result<RecordListDTO>?>;
    public class GetRecordListByIdQueryHandler : IRequestHandler<GetRecordListByIdQuery, Result<RecordListDTO>?>
    {
        private readonly IRecordListRepository _repository;
        public GetRecordListByIdQueryHandler(IRecordListRepository repository)
        {
            _repository = repository;
        }

        public async Task<Result<RecordListDTO>?> Handle(GetRecordListByIdQuery request, CancellationToken cancellationToken)
        {
            var recordList = await _repository.GetByIdAsync(request.Id);

            if (recordList == null)
            {
                return Result<RecordListDTO>.Failure("Record List not found", HttpStatusCode.NotFound);
            }

            var recordListDTO = new RecordListDTO
            {
                Id = recordList.Id,
                FileName = recordList.FileName,
                DateUploaded = recordList.DateUploaded,
                CategoryId = recordList.CategoryId,
                IsUploaded = recordList.Records.Any(r => r.Deductions.Any(d => d.IsActive)),
                CategoryName = recordList.Category.Name,
                CutOffId = recordList.CutOffId,
                CutOffName = recordList.CutOff.Name,
                UploadedBy = recordList.Consolidator.FirstName + " " + recordList.Consolidator.LastName,
                LastUpload = recordList.LastUpload,
                Records = recordList.Records.Select(r => new RecordDTO
                {
                    Id = r.Id,
                    Name = r.Name,
                    IDNumber = r.IDNumber,
                    Date = r.Date,
                    StoreName = r.StoreName,
                    Remarks = r.Remarks,
                    Amount = r.Amount,
                    Category = r.Category,
                    RecordListId = r.RecordListId,
                    IsActive = r.IsActive,
                }),
                IsActive = recordList.IsActive,
            };

            return Result<RecordListDTO>.Success(recordListDTO);
        }
    }
}

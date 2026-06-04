using Application.Common;
using Application.Common.Interfaces;
using Application.Common.MiscModels;
using Application.Features.RecordLists.DTOs;
using Application.Features.Records.DTOs;
using MediatR;

namespace Application.Features.RecordLists.Queries
{
    public record GetAllRecordListsQuery(int CategoryId, PaginationParams PaginationParams, ActiveParams ActiveParams, SearchParams SearchParams, bool? IsUploaded, bool? IsDummy) : IRequest<Result<IEnumerable<RecordListDTO>>>;
    public class GetAllRecordListsQueryHandler : IRequestHandler<GetAllRecordListsQuery, Result<IEnumerable<RecordListDTO>>>
    {
        private readonly IRecordListRepository _repository;
        private readonly ICategoryRepository _categoryRepository;

        public GetAllRecordListsQueryHandler(IRecordListRepository repository, ICategoryRepository categoryRepository)
        {
            _repository = repository;
            _categoryRepository = categoryRepository;
        }
        public async Task<Result<IEnumerable<RecordListDTO>>> Handle(GetAllRecordListsQuery request, CancellationToken cancellationToken)
        {
            if (request.CategoryId > 0)
            {
                var category = await _categoryRepository.GetByIdAsync(request.CategoryId);

                if (category == null)
                {
                    return Result<IEnumerable<RecordListDTO>>.Failure($"Category with Id {request.CategoryId} does not exist.", System.Net.HttpStatusCode.BadRequest);
                }
            }

            var recordLists = await _repository.GetAllAsync(request.CategoryId, request.PaginationParams, request.ActiveParams, request.SearchParams, request.IsUploaded, request.IsDummy);

            var recordListsDTO = recordLists.Select(rl => new RecordListDTO
            {
                Id = rl.Id,
                FileName = rl.FileName,
                DateUploaded = rl.DateUploaded,
                IsUploaded = rl.IsDummy == true ? rl.IsDummy : rl.Records.Any(r => r.Deductions.Any(d => d.IsActive)),
                CategoryId = rl.CategoryId,
                CategoryName = rl.Category.Name,
                CutOffId = rl.CutOffId,
                CutOffName = rl.CutOff.Name,
                UploadedBy = rl.Consolidator.FirstName + " " + rl.Consolidator.LastName,
                LastUpload = rl.LastUpload,
                Records = rl.Records == null
                    ? []
                    : rl.Records.Select(r => new RecordDTO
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
                IsActive = rl.IsActive,
            });

            return Result<IEnumerable<RecordListDTO>>.Success(recordListsDTO);
        }
    }
}

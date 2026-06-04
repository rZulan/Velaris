using Application.Common;
using Application.Common.Interfaces;
using Application.Common.MiscModels;
using Application.Features.Categories.DTOs;
using Application.Features.RecordLists.DTOs;
using MediatR;

namespace Application.Features.Categories.Queries
{
    public record GetAllCategoriesQuery(PaginationParams PaginationParams, ActiveParams ActiveParams, SearchParams SearchParams) : IRequest<Result<IEnumerable<CategoryDTO>>>;
    public class GetAllCategoriesQueryHandler : IRequestHandler<GetAllCategoriesQuery, Result<IEnumerable<CategoryDTO>>>
    {
        private readonly ICategoryRepository _repository;
        public GetAllCategoriesQueryHandler(ICategoryRepository repository)
        {
            _repository = repository;
        }

        public async Task<Result<IEnumerable<CategoryDTO>>> Handle(GetAllCategoriesQuery request, CancellationToken cancellationToken)
        {
            var categories = await _repository.GetAllAsync(request.PaginationParams, request.ActiveParams, request.SearchParams);

            var categoriesDTO = categories.Select(c => new CategoryDTO
            {
                Id = c.Id,
                Name = c.Name,
                Code = c.Code,
                RecordList = c.RecordLists == null
                    ? []
                    : c.RecordLists.Select(rl => new RecordListDTO
                    {
                        Id = rl.Id,
                        CategoryId = rl.CategoryId,
                        FileName = rl.FileName,
                        DateUploaded = rl.DateUploaded,
                        IsUploaded = rl.IsDummy == true ? rl.IsDummy : rl.Records.Any(r => r.IsActive && r.Deductions.Any(d => d.IsActive)),
                        IsActive = rl.IsActive,
                    }),
                IsActive = c.IsActive,
            });

            return Result<IEnumerable<CategoryDTO>>.Success(categoriesDTO);
        }
    }
}

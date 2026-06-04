using Application.Common;
using Application.Common.Interfaces;
using Application.Features.Categories.DTOs;
using Application.Features.RecordLists.DTOs;
using MediatR;

namespace Application.Features.Categories.Queries
{
    public record GetCategoryByIdQuery(int Id) : IRequest<Result<CategoryDTO>?>;
    public class GetCategoryByIdHandler : IRequestHandler<GetCategoryByIdQuery, Result<CategoryDTO>?>
    {
        private readonly ICategoryRepository _repository;
        public GetCategoryByIdHandler(ICategoryRepository repository)
        {
            _repository = repository;
        }

        public async Task<Result<CategoryDTO>?> Handle(GetCategoryByIdQuery request, CancellationToken cancellationToken)
        {
            var category = await _repository.GetByIdAsync(request.Id);

            if (category == null)
            {
                return Result<CategoryDTO>.Failure($"Category with Id {request.Id} not found.", System.Net.HttpStatusCode.NotFound);
            }

            var categoryDTO = new CategoryDTO
            {
                Id = category.Id,
                Name = category.Name,
                Code = category.Code,
                RecordList = category.RecordLists == null
                    ? []
                    : category.RecordLists.Select(rl => new RecordListDTO
                    {
                        Id = rl.Id,
                        CategoryId = rl.CategoryId,
                        FileName = rl.FileName,
                        DateUploaded = rl.DateUploaded,
                        IsUploaded = rl.IsDummy == true ? rl.IsDummy : rl.Records.Any(r => r.Deductions.Any(d => d.IsActive)),
                        IsActive = rl.IsActive,
                    }),
                IsActive = category.IsActive,
            };

            return Result<CategoryDTO>.Success(categoryDTO);
        }
    }
}

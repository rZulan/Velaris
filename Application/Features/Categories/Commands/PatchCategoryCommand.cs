using Application.Common;
using Application.Common.Interfaces;
using Application.Features.Categories.DTOs;
using MediatR;
using System.Net;

namespace Application.Features.Categories.Commands
{
    public record PatchCategoryCommand(int Id, CreateCategoryDTO CreateCategoryDTO) : IRequest<Result<object>>;
    public class PatchCategoryCommandHandler : IRequestHandler<PatchCategoryCommand, Result<object>>
    {
        private readonly ICategoryRepository _repository;
        public PatchCategoryCommandHandler(ICategoryRepository repository)
        {
            _repository = repository;
        }

        public async Task<Result<object>> Handle(PatchCategoryCommand request, CancellationToken cancellationToken)
        {
            var category = await _repository.GetByIdAsync(request.Id);

            if (category == null)
            {
                return Result<object>.Failure($"Category with Id {request.Id} not found.", HttpStatusCode.NotFound);
            }

            var existing = await _repository.CheckDuplicateAsync(request.CreateCategoryDTO.Id, request.CreateCategoryDTO.Code, request.CreateCategoryDTO.Name);

            if (!string.IsNullOrEmpty(request.CreateCategoryDTO.Code))
            {
                if (existing.CodeDuplicate)
                {
                    return Result<object>.Failure($"Category with Code '{request.CreateCategoryDTO.Code}' already exists.", HttpStatusCode.Conflict);
                }

                category.Code = request.CreateCategoryDTO.Code;
            }

            if (!string.IsNullOrEmpty(request.CreateCategoryDTO.Name))
            {
                if (existing.NameDuplicate)
                {
                    return Result<object>.Failure($"Category with Name '{request.CreateCategoryDTO.Name}' already exists.", HttpStatusCode.Conflict);
                }

                category.Name = request.CreateCategoryDTO.Name;
            }

            await _repository.UpdateAsync(category);

            return Result<object>.Success(null, "Category updated successfully.");
        }
    }
}

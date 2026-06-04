using Application.Common;
using Application.Common.Interfaces;
using Application.Features.Categories.DTOs;
using MediatR;
using System.Net;

namespace Application.Features.Categories.Commands
{
    public record ToggleArchiveCategoryCommand(int CategoryId) : IRequest<Result<object>>;
    public class ToggleArchiveCategoryCommandHandler : IRequestHandler<ToggleArchiveCategoryCommand, Result<object>>
    {
        private readonly ICategoryRepository _repository;
        public ToggleArchiveCategoryCommandHandler(ICategoryRepository repository)
        {
            _repository = repository;
        }

        public async Task<Result<object>> Handle(ToggleArchiveCategoryCommand request, CancellationToken cancellationToken)
        {
            var category = await _repository.GetByIdAsync(request.CategoryId);

            if (category == null)
            {
                return Result<object>.Failure($"Category with Id {request.CategoryId} not found.", HttpStatusCode.NotFound);
            }

            category.IsActive = !category.IsActive;

            await _repository.UpdateAsync(category);

            var updatedCategory = new CategoryDTO
            {
                Id = category.Id,
                Name = category.Name,
                Code = category.Code,
                IsActive = category.IsActive,
            };

            return Result<object>.Success(null, (category.IsActive ? "Cut-Off restored successfully." : "Cut-Off archived successfully."));
        }
    }
}

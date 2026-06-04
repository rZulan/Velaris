using Application.Common;
using Application.Common.Interfaces;
using Application.Features.Categories.DTOs;
using Domain.Entities.Setup;
using MediatR;

namespace Application.Features.Categories.Commands
{
    public record CreateCategoryCommand(CreateCategoryDTO CreateCategoryDTO) : IRequest<Result<object>>;
    public class CreateCategoryCommandHandler : IRequestHandler<CreateCategoryCommand, Result<object>>
    {
        private readonly ICategoryRepository _repository;
        public CreateCategoryCommandHandler(ICategoryRepository repository)
        {
            _repository = repository;
        }

        public async Task<Result<object>> Handle(CreateCategoryCommand request, CancellationToken cancellationToken)
        {
            var existing = await _repository.CheckDuplicateAsync(request.CreateCategoryDTO.Id, request.CreateCategoryDTO.Code, request.CreateCategoryDTO.Name);

            if (existing.CodeDuplicate)
            {
                return Result<object>.Failure("Category code already exists.", System.Net.HttpStatusCode.Conflict);
            }

            if (existing.NameDuplicate)
            {
                return Result<object>.Failure("Category name already exists.", System.Net.HttpStatusCode.Conflict);
            }

            var category = new Category
            {
                Code = request.CreateCategoryDTO.Code,
                Name = request.CreateCategoryDTO.Name
            };

            await _repository.AddAsync(category);

            return Result<object>.Success(category.Id, "Category created successfully.");
        }
    }
}

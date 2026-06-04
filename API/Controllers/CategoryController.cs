using Application.Common.MiscModels;
using Application.Features.Categories.Commands;
using Application.Features.Categories.DTOs;
using Application.Features.Categories.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    //[Authorize(Roles = "Category")]
    [Authorize]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly IMediator _mediator;
        public CategoryController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllCategories([FromQuery] PaginationParams paginationParams, [FromQuery] ActiveParams activeParams, [FromQuery] SearchParams searchParams)
        {
            var result = await _mediator.Send(new GetAllCategoriesQuery(paginationParams, activeParams, searchParams));
            var count = await _mediator.Send(new GetAllCategoriesCountQuery(activeParams, searchParams));

            Response.Headers.Append("X-Pagination-Total-Count", count.ToString());

            return StatusCode(result.StatusCode!.Value.GetHashCode(), result);
        }

        [HttpGet]
        [Route("{id:int}")]
        public async Task<IActionResult> GetCategoryById(int id, bool includeRecords)
        {
            var result = await _mediator.Send(new GetCategoryByIdQuery(id));

            return StatusCode(result!.StatusCode!.Value.GetHashCode(), result);
        }

        [HttpGet]
        [Route("monitoring")]
        public async Task<IActionResult> GetCategoriesForMonitoring([FromQuery] int year)
        {
            var result = await _mediator.Send(new GetATOEMonitoringQuery(year));
            return StatusCode(result.StatusCode!.Value.GetHashCode(), result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateCategory([FromBody] CreateCategoryDTO createCategory)
        {
            var result = await _mediator.Send(new CreateCategoryCommand(createCategory));

            if (result.IsFailure)
            {
                return StatusCode(result.StatusCode!.Value.GetHashCode(), result);
            }

            return CreatedAtAction(nameof(GetCategoryById), new { id = result.Value }, result);
        }

        [HttpPatch]
        [Route("toggle-archive/{id:int}")]
        public async Task<IActionResult> ToggleArchiveCategory(int id)
        {
            var result = await _mediator.Send(new GetCategoryByIdQuery(id));

            var updatedCategory = await _mediator.Send(new ToggleArchiveCategoryCommand(id));

            return StatusCode(result!.StatusCode!.Value.GetHashCode(), result);
        }

        [HttpPatch]
        [Route("{id:int}")]
        public async Task<IActionResult> PatchCategory(int id, [FromBody] CreateCategoryDTO categoryDTO)
        {
            var result = await _mediator.Send(new PatchCategoryCommand(id, categoryDTO));

            return StatusCode(result!.StatusCode!.Value.GetHashCode(), result);
        }
    }
}

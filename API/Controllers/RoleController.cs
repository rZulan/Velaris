using Application.Common.MiscModels;
using Application.Features.Roles.Commands;
using Application.Features.Roles.DTOs;
using Application.Features.Roles.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    [ApiController]
    public class RoleController : ControllerBase
    {
        private readonly IMediator _mediator;
        public RoleController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllRoles([FromQuery] PaginationParams paginationParams, [FromQuery] ActiveParams activeParams, [FromQuery] SearchParams searchParams)
        {
            var result = await _mediator.Send(new GetAllRolesQuery(paginationParams, activeParams, searchParams));
            var count = await _mediator.Send(new GetAllRolesCountQuery(activeParams, searchParams));

            Response.Headers.Append("X-Pagination-Total-Count", count.ToString());

            return StatusCode(result.StatusCode!.Value.GetHashCode(), result);
        }

        [HttpGet]
        [Route("{id:int}")]
        public async Task<IActionResult> GetRoleById(int id)
        {
            var result = await _mediator.Send(new GetRoleByIdQuery(id));

            return StatusCode(result!.StatusCode!.Value.GetHashCode(), result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateRole([FromBody] CreateRoleDTO createRole)
        {
            var result = await _mediator.Send(new CreateRoleCommand(createRole));

            if (result.IsFailure)
            {
                return StatusCode(result.StatusCode!.Value.GetHashCode(), result);
            }

            return CreatedAtAction(nameof(GetRoleById), new { id = result.Value }, result);
        }

        [HttpPatch]
        [Route("toggle-archive/{id:int}")]
        public async Task<IActionResult> ToggleArchiveRole(int id)
        {
            var result = await _mediator.Send(new ToggleArchiveRoleCommand(id));

            return StatusCode(result!.StatusCode!.Value.GetHashCode(), result);
        }

        [HttpPatch]
        [Route("{id:int}")]
        public async Task<IActionResult> PatchRole(int id, [FromBody] CreateRoleDTO roleDTO)
        {
            var result = await _mediator.Send(new PatchRoleCommand(id, roleDTO));

            return StatusCode(result.StatusCode!.Value.GetHashCode(), result);
        }
    }
}

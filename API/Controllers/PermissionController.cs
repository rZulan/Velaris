using Application.Common.MiscModels;
using Application.Features.Permissions.Commands;
using Application.Features.Permissions.DTOs;
using Application.Features.Permissions.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    [ApiController]
    public class PermissionController : ControllerBase
    {
        private readonly IMediator _mediator;
        public PermissionController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllPermissions([FromQuery] PaginationParams paginationParams, [FromQuery] ActiveParams activeParams, [FromQuery] SearchParams searchParams)
        {
            var result = await _mediator.Send(new GetAllPermissionsQuery(paginationParams, activeParams, searchParams));
            var count = await _mediator.Send(new GetAllPermissionsCountQuery(activeParams, searchParams));

            Response.Headers.Append("X-Pagination-Total-Count", count.ToString());

            return StatusCode(result.StatusCode!.Value.GetHashCode(), result);
        }

        [HttpGet]
        [Route("{id:int}")]
        public async Task<IActionResult> GetPermissionById(int id)
        {
            var result = await _mediator.Send(new GetPermissionByIdQuery(id));

            return StatusCode(result!.StatusCode!.Value.GetHashCode(), result);
        }

        [HttpPost]
        public async Task<IActionResult> CreatePermission([FromBody] CreatePermissionDTO createPermission)
        {
            var result = await _mediator.Send(new CreatePermissionCommand(createPermission));

            if (result.IsFailure)
            {
                return StatusCode(result.StatusCode!.Value.GetHashCode(), result);
            }

            return CreatedAtAction(nameof(GetPermissionById), new { id = result.Value }, result);
        }

        [HttpPatch]
        [Route("toggle-archive/{id:int}")]
        public async Task<IActionResult> ToggleArchivePermission(int id)
        {
            var result = await _mediator.Send(new ToggleArchivePermissionCommand(id));

            return StatusCode(result!.StatusCode!.Value.GetHashCode(), result);
        }

        [HttpPatch]
        [Route("{id:int}")]
        public async Task<IActionResult> PatchPermission(int id, [FromBody] CreatePermissionDTO permissionDTO)
        {
            var result = await _mediator.Send(new PatchPermissionCommand(id, permissionDTO));

            return StatusCode(result.StatusCode!.Value.GetHashCode(), result);
        }
    }
}

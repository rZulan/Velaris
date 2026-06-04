using Application.Common.MiscModels;
using Application.Features.CutOffs.Commands;
using Application.Features.CutOffs.DTOs;
using Application.Features.CutOffs.Queries;
using Application.Features.Deductions.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    [ApiController]
    public class CutOffController : ControllerBase
    {
        private readonly IMediator _mediator;
        public CutOffController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllCutOffs([FromQuery] PaginationParams paginationParams, [FromQuery] ActiveParams activeParams, [FromQuery] SearchParams searchParams, [FromQuery] int year)
        {
            var result = await _mediator.Send(new GetAllCutOffsQuery(paginationParams, activeParams, searchParams, year));
            var count = await _mediator.Send(new GetAllCutOffsCountQuery(activeParams, searchParams, year));

            Response.Headers.Append("X-Pagination-Total-Count", count.ToString());

            return StatusCode(result.StatusCode!.Value.GetHashCode(), result);
        }

        [HttpGet]
        [Route("{id:int}")]
        public async Task<IActionResult> GetCutOffById(int id)
        {
            var result = await _mediator.Send(new GetCutOffByIdQuery(id));

            return StatusCode(result!.StatusCode!.Value.GetHashCode(), result);
        }

        [HttpGet]
        [Route("can-edit/{id:int}")]
        public async Task<IActionResult> CanEditCutOff(int id)
        {
            var result = await _mediator.Send(new CanEditCutOffQuery(id));

            return StatusCode(result!.StatusCode!.Value.GetHashCode(), result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateCutOff([FromBody] CreateCutOffDTO createCutOff)
        {
            var result = await _mediator.Send(new CreateCutOffCommand(createCutOff));

            if (result.IsFailure)
            {
                return StatusCode(result.StatusCode!.Value.GetHashCode(), result);
            }

            return CreatedAtAction(nameof(GetCutOffById), new { id = result.Value }, result);
        }

        [HttpPatch]
        [Route("toggle-archive/{id:int}")]
        public async Task<IActionResult> ToggleArchiveCutOff(int id)
        {
            var result = await _mediator.Send(new GetCutOffByIdQuery(id));

            var updatedCutOff = await _mediator.Send(new ToggleArchiveCutOffCommand(id));

            return StatusCode(result!.StatusCode!.Value.GetHashCode(), result);
        }

        [HttpPatch]
        [Route("{id:int}")]
        public async Task<IActionResult> PatchCutOff(int id, [FromBody] CreateCutOffDTO cutOffDTO)
        {
            var result = await _mediator.Send(new PatchCutOffCommand(id, cutOffDTO));

            return StatusCode(result!.StatusCode!.Value.GetHashCode(), result);
        }

        [HttpPost]
        [Route("populate-year/{year:int}")]
        public async Task<IActionResult> PopulateCutOffsForYear(int year)
        {
            var result = await _mediator.Send(new PopulateYearCommand(year));

            return StatusCode(result!.StatusCode!.Value.GetHashCode(), result);
        }
    }
}

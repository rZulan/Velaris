using API.Extensions;
using Application.Common;
using Application.Common.MiscModels;
using Application.Features.RecordLists.Commands;
using Application.Features.RecordLists.DTOs;
using Application.Features.RecordLists.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    [ApiController]
    public class RecordListController : ControllerBase
    {
        private readonly IMediator _mediator;
        public RecordListController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllRecordLists([FromQuery] int categoryId, [FromQuery] PaginationParams paginationParams, [FromQuery] ActiveParams activeParams, [FromQuery] SearchParams searchParams, [FromQuery] bool? isUploaded, [FromQuery] bool? isDummy)
        {
            var result = await _mediator.Send(new GetAllRecordListsQuery(categoryId, paginationParams, activeParams, searchParams, isUploaded, isDummy));
            var count = await _mediator.Send(new GetAllRecordListsCountQuery(categoryId, activeParams, searchParams, isUploaded, isDummy));

            Response.Headers.Append("X-Pagination-Total-Count", count.ToString());

            return StatusCode(result.StatusCode!.Value.GetHashCode(), result);
        }

        [HttpGet]
        [Route("{id:int}")]
        public async Task<IActionResult> GetRecordListById(int id)
        {
            var result = await _mediator.Send(new GetRecordListByIdQuery(id));

            return StatusCode(result!.StatusCode!.Value.GetHashCode(), result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateRecordList([FromQuery] int categoryId, [FromBody] CreateRecordListDTO recordListDTO)
        {
            var userId = this.GetCurrentUserId();

            if (!userId.HasValue)
            {
                return Unauthorized(Result<object>.Failure("User not authenticated.", System.Net.HttpStatusCode.Unauthorized));
            }

            var result = await _mediator.Send(new CreateRecordListCommand(categoryId, userId.Value, recordListDTO, false, false));

            if (result.IsFailure)
            {
                return StatusCode(result.StatusCode!.Value.GetHashCode(), result);
            }

            return CreatedAtAction(nameof(GetRecordListById), new { id = result.Value }, result);
        }

        [HttpGet]
        [Route("history")]
        public async Task<IActionResult> GetRecordListHistory([FromQuery] int year, [FromQuery] int month, [FromQuery] bool period)
        {
            var result = await _mediator.Send(new GetRecordListHistoryQuery(year, month, period));
            return StatusCode(result!.StatusCode!.Value.GetHashCode(), result);
        }

        [HttpPost]
        [Route("no-upload")]
        public async Task<IActionResult> CreateDummyRecordList([FromQuery] int categoryId)
        {
            var userId = this.GetCurrentUserId();

            if (!userId.HasValue)
            {
                return Unauthorized(Result<object>.Failure("User not authenticated.", System.Net.HttpStatusCode.Unauthorized));
            }

            var dummyRecordList = new CreateRecordListDTO
            {
                FileName = "DummyRecordList.xlsx"
            };

            var result = await _mediator.Send(new CreateRecordListCommand(categoryId, userId.Value, dummyRecordList, false, true));

            if (result.IsFailure)
            {
                return StatusCode(result.StatusCode!.Value.GetHashCode(), result);
            }

            return CreatedAtAction(nameof(GetRecordListById), new { id = result.Value }, result);
        }

        [HttpPatch]
        [Route("revert-no-upload")]
        public async Task<IActionResult> RevertDummyRecordList([FromQuery] int categoryId)
        {
            var result = await _mediator.Send(new RevertNoUploadCommand(categoryId));
            return StatusCode(result!.StatusCode!.Value.GetHashCode(), result);
        }

        [HttpPost]
        [Route("re-upload")]
        public async Task<IActionResult> RecreateRecordList([FromQuery] int categoryId, [FromBody] CreateRecordListDTO recordListDTO)
        {
            var userId = this.GetCurrentUserId();

            if (!userId.HasValue)
            {
                return Unauthorized(Result<object>.Failure("User not authenticated.", System.Net.HttpStatusCode.Unauthorized));
            }

            var result = await _mediator.Send(new CreateRecordListCommand(categoryId, userId.Value, recordListDTO, true, false));

            if (result.IsFailure)
            {
                return StatusCode(result.StatusCode!.Value.GetHashCode(), result);
            }

            return CreatedAtAction(nameof(GetRecordListById), new { id = result.Value }, result);
        }

        [HttpGet]
        [Route("can-upload")]
        public async Task<IActionResult> CanUploadRecordList([FromQuery] int categoryId)
        {
            var result = await _mediator.Send(new CanUploadRecordListQuery(categoryId));
            return StatusCode(result!.StatusCode!.Value.GetHashCode(), result);
        }

        [HttpPatch]
        [Route("toggle-archive/{id:int}")]
        public async Task<IActionResult> ToggleArchiveRecordList(int id)
        {
            var result = await _mediator.Send(new ToggleArchiveRecordListCommand(id));

            return StatusCode(result!.StatusCode!.Value.GetHashCode(), result);
        }

        [HttpPatch]
        [Route("{id:int}")]
        public async Task<IActionResult> PatchRecordList(int id, [FromBody] CreateRecordListDTO recordListDTO)
        {
            var result = await _mediator.Send(new PatchRecordListCommand(id, recordListDTO));

            return StatusCode(result!.StatusCode!.Value.GetHashCode(), result);
        }
    }
}

using API.Extensions;
using Application.Common;
using Application.Common.Interfaces;
using Application.Common.MiscModels;
using Application.Features.Deductions.Commands;
using Application.Features.Deductions.Queries;
using Application.Features.Records.DTOs;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    [ApiController]
    public class DeductionController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IRecordExporter<ExportRecordDTO> _recordExporter;

        public DeductionController(IMediator mediator, IRecordExporter<ExportRecordDTO> recordExporter)
        {
            _mediator = mediator;
            _recordExporter = recordExporter;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllDeductions([FromQuery] PaginationParams paginationParams, [FromQuery] ActiveParams activeParams, [FromQuery] SearchParams searchParams, [FromQuery] int year, [FromQuery] int month, [FromQuery] bool period)
        {
            var result = await _mediator.Send(new GetAllDeductionsQuery(paginationParams, activeParams, searchParams, year, month, period));
            var count = await _mediator.Send(new GetAllDeductionsCountQuery(activeParams, searchParams, year, month, period));

            Response.Headers.Append("X-Pagination-Total-Count", count.ToString());

            return StatusCode(result.StatusCode!.Value.GetHashCode(), result);
        }

        [HttpGet]
        [Route("{id:int}")]
        public async Task<IActionResult> GetDeductionById(int id)
        {
            var result = await _mediator.Send(new GetDeductionByIdQuery(id));

            return StatusCode(result!.StatusCode!.Value.GetHashCode(), result);
        }

        [HttpGet]
        [Route("pending")]
        public async Task<IActionResult> GetAllPendingDeductions([FromQuery] PaginationParams paginationParams, [FromQuery] ActiveParams activeParams, [FromQuery] SearchParams searchParams, [FromQuery] int year, [FromQuery] int month, [FromQuery] bool period)
        {
            var result = await _mediator.Send(new GetAllPendingDeductionsQuery(paginationParams, activeParams, searchParams, year, month, period));
            var count = await _mediator.Send(new GetAllPendingDeductionsCountQuery(activeParams, searchParams, year, month, period));

            Response.Headers.Append("X-Pagination-Total-Count", count.ToString());

            return StatusCode(result.StatusCode!.Value.GetHashCode(), result);
        }

        [HttpGet]
        [Route("export-and-deduct")]
        public async Task<IActionResult> ExportAndDeductDeductions([FromQuery] int year, [FromQuery] int month, [FromQuery] bool period)
        {
            var userId = this.GetCurrentUserId();

            if (!userId.HasValue)
            {
                return Unauthorized(Result<object>.Failure("User not authenticated.", System.Net.HttpStatusCode.Unauthorized));
            }

            var result = await _mediator.Send(new ExportDeductionsCommand(userId.Value, year, month, period, true));

            var file = _recordExporter.Export(result.Value!);

            return File(file, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Pay Adjust Standard.xlsx");
        }

        [HttpGet]
        [Route("export")]
        public async Task<IActionResult> ExportDeductions([FromQuery] int year, [FromQuery] int month, [FromQuery] bool period)
        {
            var userId = this.GetCurrentUserId();

            if (!userId.HasValue)
            {
                return Unauthorized(Result<object>.Failure("User not authenticated.", System.Net.HttpStatusCode.Unauthorized));
            }

            var result = await _mediator.Send(new ExportDeductionsCommand(userId.Value, year, month, period, false));

            var file = _recordExporter.Export(result.Value!);

            return File(file, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Pay Adjust Standard.xlsx");
        }

        [HttpGet]
        [Route("can-rollback/{id:int}")]
        public async Task<IActionResult> CanRollbackDeduction(int id)
        {
            var result = await _mediator.Send(new CanRollbackDeductionQuery(id));

            return StatusCode(result.StatusCode!.Value.GetHashCode(), result);
        }

        [HttpGet]
        [Route("can-export")]
        public async Task<IActionResult> CanExportDeduction(int year, int month, bool period)
        {
            var result = await _mediator.Send(new CanExportDeductionQuery(year, month, period));

            return StatusCode(result.StatusCode!.Value.GetHashCode(), result);
        }

        [HttpPatch]
        [Route("move/{id:int}")]
        public async Task<IActionResult> MoveDeduction(int id, [FromBody] PendingDetailsDTO? pendingDetails)
        {
            var userId = this.GetCurrentUserId();

            if (!userId.HasValue)
            {
                return Unauthorized(Result<object>.Failure("User not authenticated.", System.Net.HttpStatusCode.Unauthorized));
            }

            var result = await _mediator.Send(new MoveDeductionCommand(userId.Value, id, pendingDetails));

            return StatusCode(result!.StatusCode!.Value.GetHashCode(), result);
        }

        [HttpPatch]
        [Route("can-move/{id:int}")]
        public async Task<IActionResult> CanMoveDeduction(int id)
        {
            var result = await _mediator.Send(new CanMoveDeductionQuery(id));

            return StatusCode(result!.StatusCode!.Value.GetHashCode(), result);
        }

        [HttpPatch]
        [Route("rollback/{id:int}")]
        public async Task<IActionResult> RollbackDeduction(int id)
        {
            var userId = this.GetCurrentUserId();

            if (!userId.HasValue)
            {
                return Unauthorized(Result<object>.Failure("User not authenticated.", System.Net.HttpStatusCode.Unauthorized));
            }

            var result = await _mediator.Send(new RollbackDeductionCommand(userId.Value, id));

            return StatusCode(result!.StatusCode!.Value.GetHashCode(), result);
        }
    }
}

using API.Extensions;
using Application.Common;
using Application.Common.Interfaces;
using Application.Common.MiscModels;
using Application.Features.Deductions.Commands;
using Application.Features.Records.Commands;
using Application.Features.Records.DTOs;
using Application.Features.Records.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    [ApiController]
    public class RecordController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IRecordExporter<ExportRecordDTO> _recordExporter;

        public RecordController(IMediator mediator, IRecordExporter<ExportRecordDTO> recordExporter)
        {
            _mediator = mediator;
            _recordExporter = recordExporter;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllRecords([FromQuery] PaginationParams paginationParams, [FromQuery] ActiveParams activeParams, [FromQuery] SearchParams searchParams, bool? includeWithDeductions, int year, int month, bool period, string? employeePrefix, string? employeeId)
        {
            var result = await _mediator.Send(new GetAllRecordsQuery(paginationParams, activeParams, searchParams, includeWithDeductions, year, month, period, employeePrefix, employeeId));
            var count = await _mediator.Send(new GetAllRecordsCountQuery(activeParams, searchParams, includeWithDeductions, year, month, period, employeePrefix!, employeeId!));

            Response.Headers.Append("X-Pagination-Total-Count", count.ToString());

            return StatusCode(result.StatusCode!.Value.GetHashCode(), result);
        }

        [HttpGet]
        [Route("{id:int}")]
        public async Task<IActionResult> GetRecordById(int id)
        {
            var result = await _mediator.Send(new GetRecordByIdQuery(id));

            return StatusCode(result!.StatusCode!.Value.GetHashCode(), result);
        }

        [HttpPatch]
        [Route("{id:int}")]
        public async Task<IActionResult> PatchRecord(int id, [FromBody] CreateRecordDTO recordDTO)
        {
            var result = await _mediator.Send(new PatchRecordCommand(id, recordDTO));

            return StatusCode(result!.StatusCode!.Value.GetHashCode(), result);
        }

        [HttpGet]
        [Route("available-divisions")]
        public async Task<IActionResult> GetAvailableDivisionsForRecordDeduction([FromQuery] int recordId)
        {
            var result = await _mediator.Send(new GetAvailableDivisionsForRecordDeductionQuery(recordId));
            return StatusCode(result!.StatusCode!.Value.GetHashCode(), result);
        }

        [HttpGet]
        [Route("count/")]
        public async Task<IActionResult> GetRecordsCountForMonthsInYear([FromQuery] int year, bool? includeWithDeductions)
        {
            var result = await _mediator.Send(new GetRecordsCountForMonthsInYearQuery(year, includeWithDeductions));
            return StatusCode(result!.StatusCode!.Value.GetHashCode(), result);
        }

        [HttpGet]
        [Route("export")]
        public async Task<IActionResult> ExportDeductions([FromQuery] int year, [FromQuery] int month, [FromQuery] bool period)
        {
            var result = await _mediator.Send(new ExportRecordsCommand(year, month, period));

            var file = _recordExporter.Export(result.Value!);

            return File(file, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Files History.xlsx");
        }

        [HttpPatch]
        [Route("toggle-archive/{id:int}")]
        public async Task<IActionResult> ToggleArchiveRecord(int id)
        {
            var result = await _mediator.Send(new ToggleArchiveRecordCommand(id));

            return StatusCode(result!.StatusCode!.Value.GetHashCode(), result);
        }

        [HttpPatch]
        [Route("deduct/{id:int}")]
        public async Task<IActionResult> DeductRecord(int id)
        {
            var userId = this.GetCurrentUserId();

            if (!userId.HasValue)
            {
                return Unauthorized(Result<object>.Failure("User not authenticated.", System.Net.HttpStatusCode.Unauthorized));
            }

            var result = await _mediator.Send(new DeductRecordCommand(userId.Value, id, DeductionOptions.Deduct));

            return StatusCode(result!.StatusCode!.Value.GetHashCode(), result);
        }

        [HttpPatch]
        [Route("bulk-deduct")]
        public async Task<IActionResult> DeductRecord([FromBody] List<int> ids)
        {
            var userId = this.GetCurrentUserId();

            if (!userId.HasValue)
            {
                return Unauthorized(Result<object>.Failure("User not authenticated.", System.Net.HttpStatusCode.Unauthorized));
            }

            var result = await _mediator.Send(new BulkDeductRecordsCommand(userId.Value, ids, DeductionOptions.Deduct));

            return StatusCode(result!.StatusCode!.Value.GetHashCode(), result);
        }

        [HttpPatch]
        [Route("pending/{id:int}")]
        public async Task<IActionResult> PendingRecord(int id, [FromBody] PendingDetailsDTO pendingDetails)
        {
            var userId = this.GetCurrentUserId();

            if (!userId.HasValue)
            {
                return Unauthorized(Result<object>.Failure("User not authenticated.", System.Net.HttpStatusCode.Unauthorized));
            }

            var result = await _mediator.Send(new DeductRecordCommand(userId.Value, id, DeductionOptions.Pending, pendingDetails));

            return StatusCode(result!.StatusCode!.Value.GetHashCode(), result);
        }

        [HttpPatch]
        [Route("bulk-pending")]
        public async Task<IActionResult> PendingRecord([FromBody] List<int> ids)
        {
            var userId = this.GetCurrentUserId();

            if (!userId.HasValue)
            {
                return Unauthorized(Result<object>.Failure("User not authenticated.", System.Net.HttpStatusCode.Unauthorized));
            }

            var result = await _mediator.Send(new BulkDeductRecordsCommand(userId.Value, ids, DeductionOptions.Pending));

            return StatusCode(result!.StatusCode!.Value.GetHashCode(), result);
        }

        [HttpPatch]
        [Route("set-cutoff/{id:int}")]
        public async Task<IActionResult> SetCutOff(int id, [FromBody] PendingReasonDTO pendingReason, [FromQuery] int? divisions)
        {
            var userId = this.GetCurrentUserId();

            if (!userId.HasValue)
            {
                return Unauthorized(Result<object>.Failure("User not authenticated.", System.Net.HttpStatusCode.Unauthorized));
            }

            var result = await _mediator.Send(new DeductRecordCommand(userId.Value, id, DeductionOptions.SetCutoff, new PendingDetailsDTO { Reason = pendingReason.Reason }, divisions));

            return StatusCode(result!.StatusCode!.Value.GetHashCode(), result);
        }
    }
}

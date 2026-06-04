using Application.Common.MiscModels;
using Application.Features.Histories.Queries;
using Application.Features.Historys.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HistoryController : ControllerBase
    {
        private readonly IMediator _mediator;

        public HistoryController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllHistories([FromQuery] PaginationParams paginationParams, [FromQuery] ActiveParams activeParams, [FromQuery] SearchParams searchParams, [FromQuery] string? employeeIdNumber, [FromQuery] int? recordId, [FromQuery] int? deductionId, [FromQuery] int? year, [FromQuery] int? month, [FromQuery] bool? period)
        {
            var result = await _mediator.Send(new GetAllHistoriesQuery(paginationParams, activeParams, searchParams, employeeIdNumber, recordId, deductionId, year, month, period));
            var count = await _mediator.Send(new GetAllHistoriesCountQuery(activeParams, searchParams, employeeIdNumber, recordId, deductionId, year, month, period));

            Response.Headers.Append("X-Pagination-Total-Count", count.ToString());

            return StatusCode(result.StatusCode!.Value.GetHashCode(), result);
        }

        [HttpGet]
        [Route("{id:int}")]
        public async Task<IActionResult> GetHistoryById(int id)
        {
            var result = await _mediator.Send(new GetHistoryByIdQuery(id));

            return StatusCode(result!.StatusCode!.Value.GetHashCode(), result);
        }
    }
}

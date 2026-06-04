using Application.Common.MiscModels;
using Application.Features.Employee.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IMediator _mediator;

        public EmployeeController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        [Route("monitoring")]
        public async Task<IActionResult> GetEmployeesForMonitoring([FromQuery] PaginationParams paginationParams, [FromQuery] ActiveParams activeParams, [FromQuery] SearchParams searchParams, bool? status)
        {
            var result = await _mediator.Send(new GetEmployeeMonitoringQuery(paginationParams, activeParams, searchParams, status));
            var count = await _mediator.Send(new GetEmployeeMonitoringCountQuery(activeParams, searchParams, status));

            Response.Headers.Append("X-Pagination-Total-Count", count.Value.ToString());

            return StatusCode(result.StatusCode!.Value.GetHashCode(), result);
        }
    }
}

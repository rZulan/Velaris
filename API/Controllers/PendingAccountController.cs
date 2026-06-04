using Application.Common.MiscModels;
using Application.Features.PendingAccounts.Commands;
using Application.Features.PendingAccounts.DTOs;
using Application.Features.PendingAccounts.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiKey]
    [ApiController]
    public class PendingAccountController : ControllerBase
    {
        private readonly IMediator _mediator;
        public PendingAccountController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllPendingAccounts([FromQuery] PaginationParams paginationParams, [FromQuery] ActiveParams activeParams, [FromQuery] SearchParams searchParams)
        {
            var result = await _mediator.Send(new GetAllPendingAccountsQuery(paginationParams, activeParams, searchParams));
            var count = await _mediator.Send(new GetAllPendingAccountsCountQuery(activeParams, searchParams));

            Response.Headers.Append("X-Pagination-Total-Count", count.ToString());

            return StatusCode(result.StatusCode!.Value.GetHashCode(), result);
        }

        [HttpGet]
        [Route("{id:int}")]
        public async Task<IActionResult> GetPendingAccountById(int id)
        {
            var result = await _mediator.Send(new GetPendingAccountByIdQuery(id));

            return StatusCode(result!.StatusCode!.Value.GetHashCode(), result);
        }

        [HttpPost]
        public async Task<IActionResult> CreatePendingAccount([FromBody] CreatePendingAccountDTO dto)
        {
            var result = await _mediator.Send(new CreatePendingAccountCommand(dto));

            if (result.IsFailure)
                return StatusCode(result.StatusCode!.Value.GetHashCode(), result);

            if (result.Value is not int id)
                return Ok(result);

            return CreatedAtAction(
                nameof(GetPendingAccountById),
                new { id },
                result
            );
        }


        [HttpPatch]
        [Route("{id:int}")]
        public async Task<IActionResult> PatchPendingAccount(int id, [FromBody] CreatePendingAccountDTO pendingAccountDTO)
        {
            var result = await _mediator.Send(new PatchPendingAccountCommand(id, pendingAccountDTO));

            return StatusCode(result.StatusCode!.Value.GetHashCode(), result);
        }

        [HttpDelete]
        [Route("{id:int}")]
        public async Task<IActionResult> DeletePendingAccount(int id)
        {
            var result = await _mediator.Send(new DeletePendingAccountCommand(id));

            return StatusCode(result!.StatusCode!.Value.GetHashCode(), result);
        }
    }
}

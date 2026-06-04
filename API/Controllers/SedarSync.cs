using Application.Features.SedarSync.Commands;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    [ApiController]
    public class SedarSync : ControllerBase
    {
        private readonly IMediator _mediator;

        public SedarSync(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> Sync()
        {
            var result = await _mediator.Send(new SedarSyncCommand());

            return StatusCode(result.StatusCode!.Value.GetHashCode(), result);
        }
    }
}

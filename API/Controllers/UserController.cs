using API.Extensions;
using Application.Common;
using Application.Common.MiscModels;
using Application.Features.Users.Commands;
using Application.Features.Users.DTOs;
using Application.Features.Users.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IConfiguration _configuration;
        public UserController(IMediator mediator, IConfiguration configuration)
        {
            _mediator = mediator;
            _configuration = configuration;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllUsers([FromQuery] PaginationParams paginationParams, [FromQuery] ActiveParams activeParams, [FromQuery] SearchParams searchParams, [FromQuery] bool includePermissions)
        {
            var result = await _mediator.Send(new GetAllUsersQuery(paginationParams, activeParams, searchParams, includePermissions));
            var count = await _mediator.Send(new GetAllUsersCountQuery(activeParams, searchParams));

            Response.Headers.Append("X-Pagination-Total-Count", count.ToString());

            return StatusCode(result.StatusCode!.Value.GetHashCode(), result);
        }

        [HttpGet]
        [Route("{id:int}")]
        public async Task<IActionResult> GetUserById(int id, bool includePermissions)
        {
            var result = await _mediator.Send(new GetUserByIdQuery(id, includePermissions));

            return StatusCode(result!.StatusCode!.Value.GetHashCode(), result);
        }

        [HttpPatch]
        [Route("{id:int}")]
        public async Task<IActionResult> PatchUser(int id, [FromBody] CreateUserDTO userDTO)
        {
            var result = await _mediator.Send(new PatchUserCommand(id, userDTO));

            return StatusCode(result!.StatusCode!.Value.GetHashCode(), result);
        }

        [HttpGet]
        [Route("dashboard")]
        public async Task<IActionResult> GetUserDashboard(int year, int month)
        {
            var userId = this.GetCurrentUserId();

            if (!userId.HasValue)
            {
                return Unauthorized(Result<object>.Failure("User not authenticated.", System.Net.HttpStatusCode.Unauthorized));
            }

            var result = await _mediator.Send(new GetUserDashboardQuery(userId.Value, year, month));

            return StatusCode(result!.StatusCode!.Value.GetHashCode(), result);
        }

        [HttpPost]
        [AllowAnonymous]
        [Route("register/")]
        public async Task<IActionResult> RegisterUser([FromBody] CreateUserDTO createUser)
        {
            var result = await _mediator.Send(new CreateUserCommand(createUser));

            return StatusCode(result.StatusCode!.Value.GetHashCode(), result);
        }

        [HttpPost]
        [AllowAnonymous]
        [Route("login/")]
        public async Task<IActionResult> LoginUser([FromBody] LoginUserDTO loginUser)
        {
            var result = await _mediator.Send(new LoginUserCommand(loginUser));
            var jwtSettings = _configuration.GetSection("JwtSettings");

            if (result.IsFailure)
            {
                return StatusCode(result.StatusCode!.Value.GetHashCode(), result);
            }

            var cookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Expires = DateTimeOffset.UtcNow.AddMinutes(Convert.ToDouble(jwtSettings["ExpiresInMinutes"])),
                SameSite = SameSiteMode.None,
                Secure = true,
                Path = "/"
            };

            Console.WriteLine($"Setting cookie with token: {result.Value!.AccessToken.Substring(0, 20)}...");

            Response.Cookies.Append("access_token", result.Value!.AccessToken, cookieOptions);

            return StatusCode(result.StatusCode!.Value.GetHashCode(), result);
        }

        [HttpPost]
        [Route("logout/")]
        public IActionResult Logout()
        {
            Response.Cookies.Delete("access_token");

            return Ok(Result<string>.Success("Logout successful!"));
        }

        [HttpPatch]
        [Route("change-password/{employee}")]
        public IActionResult ChangePassword(string employee, [FromBody] ChangeUserPasswordDTO changeUserPasswordDTO)
        {
            var result = _mediator.Send(new ChangeUserPasswordCommand(employee, changeUserPasswordDTO));

            return StatusCode(result!.Result!.StatusCode!.Value.GetHashCode(), result.Result);
        }

        [HttpPatch]
        [Route("reset-password/{employee}")]
        public IActionResult ResetPassword(string employee)
        {
            var result = _mediator.Send(new ResetUserPasswordCommand(employee));

            return StatusCode(result!.Result!.StatusCode!.Value.GetHashCode(), result.Result);
        }

        [HttpPatch]
        [Route("toggle-archive/{id:int}")]
        public async Task<IActionResult> ToggleArchiveUser(int id)
        {
            var result = await _mediator.Send(new ToggleArchiveUserCommand(id));

            return StatusCode(result!.StatusCode!.Value.GetHashCode(), result);
        }
    }
}

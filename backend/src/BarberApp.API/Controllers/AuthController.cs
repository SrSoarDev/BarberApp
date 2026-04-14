using BarberApp.Application.Users.Commands.CreateUser;
using BarberApp.Application.Users.Commands.Login;
using BarberApp.Application.Users.Queries.GetUsers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BarberApp.API.Controllers;

public class AuthController : ApiControllerBase
{
    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<string>> Login([FromBody] LoginCommand command)
    {
        var token = await Mediator.Send(command);
        return Ok(new { token });
    }

    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<ActionResult<int>> Register([FromBody] CreateUserCommand command)
    {
        var userId = await Mediator.Send(command);
        return Ok(userId);
    }
}

public class UsersController : ApiControllerBase
{
    [HttpGet]
    [Authorize]
    public async Task<ActionResult<List<UserDto>>> GetUsers()
    {
        return await Mediator.Send(new GetUsersQuery());
    }
}

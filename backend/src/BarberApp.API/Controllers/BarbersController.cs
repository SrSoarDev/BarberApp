using BarberApp.Application.Barbers.Commands.CreateBarber;
using BarberApp.Application.Barbers.Commands.UpdateBarber;
using BarberApp.Application.Barbers.Commands.DeleteBarber;
using BarberApp.Application.Barbers.Queries.GetBarbers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BarberApp.API.Controllers;

[Authorize]
public class BarbersController : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<BarberDto>>> GetBarbers()
    {
        return await Mediator.Send(new GetBarbersQuery());
    }

    [HttpPost]
    public async Task<ActionResult<int>> CreateBarber(CreateBarberCommand command)
    {
        return await Mediator.Send(command);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> Update(int id, UpdateBarberCommand command)
    {
        if (id != command.Id) return BadRequest();
        await Mediator.Send(command);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        await Mediator.Send(new DeleteBarberCommand(id));
        return NoContent();
    }
}

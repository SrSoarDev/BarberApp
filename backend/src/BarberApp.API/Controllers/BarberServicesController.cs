using BarberApp.Application.BarberServices.Commands.AssignService;
using BarberApp.Application.BarberServices.Commands.UnassignBarberService;
using BarberApp.Application.BarberServices.Commands.UpdateBarberService;
using BarberApp.Application.BarberServices.Queries.GetBarberServices;
using Microsoft.AspNetCore.Mvc;

namespace BarberApp.API.Controllers;

public class BarberServicesController : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<BarberServiceDto>>> GetBarberServices([FromQuery] int? barberId)
    {
        return await Mediator.Send(new GetBarberServicesQuery(barberId));
    }

    [HttpPost]
    public async Task<ActionResult<int>> Assign(AssignServiceCommand command)
    {
        return await Mediator.Send(command);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> Update(int id, UpdateBarberServiceCommand command)
    {
        if (id != command.Id) return BadRequest();
        await Mediator.Send(command);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Unassign(int id)
    {
        await Mediator.Send(new UnassignBarberServiceCommand(id));
        return NoContent();
    }
}

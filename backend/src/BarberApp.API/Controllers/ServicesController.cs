using BarberApp.Application.Services.Commands.CreateService;
using BarberApp.Application.Services.Commands.UpdateService;
using BarberApp.Application.Services.Commands.DeleteService;
using BarberApp.Application.Services.Queries.GetServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BarberApp.API.Controllers;

// [Authorize]
public class ServicesController : ApiControllerBase
{
    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<List<ServiceDto>>> GetServices()
    {
        return await Mediator.Send(new GetServicesQuery());
    }

    [HttpPost]
    public async Task<ActionResult<int>> CreateService(CreateServiceCommand command)
    {
        return await Mediator.Send(command);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> Update(int id, UpdateServiceCommand command)
    {
        if (id != command.Id) return BadRequest();
        await Mediator.Send(command);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        await Mediator.Send(new DeleteServiceCommand(id));
        return NoContent();
    }
}

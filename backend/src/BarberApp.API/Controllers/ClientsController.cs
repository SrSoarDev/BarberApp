using BarberApp.Application.Clients.Commands.CreateClient;
using BarberApp.Application.Clients.Commands.DeleteClient;
using BarberApp.Application.Clients.Commands.UpdateClient;
using BarberApp.Application.Clients.Queries.GetClients;
using Microsoft.AspNetCore.Mvc;

namespace BarberApp.API.Controllers;

public class ClientsController : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<ClientDto>>> GetClients()
    {
        return await Mediator.Send(new GetClientsQuery());
    }

    [HttpPost]
    public async Task<ActionResult<int>> Create(CreateClientCommand command)
    {
        return await Mediator.Send(command);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> Update(int id, UpdateClientCommand command)
    {
        if (id != command.Id) return BadRequest();
        await Mediator.Send(command);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        await Mediator.Send(new DeleteClientCommand(id));
        return NoContent();
    }
}

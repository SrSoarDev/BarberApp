using BarberApp.Application.Queue.Commands.AddWalkIn;
using BarberApp.Application.Queue.Queries.GetQueueByBarber;
using Microsoft.AspNetCore.Mvc;

namespace BarberApp.API.Controllers;

public class QueueController : ApiControllerBase
{
    [HttpGet("{barberId}")]
    public async Task<ActionResult<List<QueueEntryDto>>> GetQueue(int barberId)
    {
        return await Mediator.Send(new GetQueueByBarberQuery(barberId));
    }

    [HttpPost]
    public async Task<ActionResult<int>> AddWalkIn(AddWalkInCommand command)
    {
        return await Mediator.Send(command);
    }
}

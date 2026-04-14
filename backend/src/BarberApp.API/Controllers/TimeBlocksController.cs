using BarberApp.Application.TimeBlocks.Commands.CreateTimeBlock;
using BarberApp.Application.TimeBlocks.Queries.GetTimeBlocks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BarberApp.API.Controllers;

[Authorize]
public class TimeBlocksController : ApiControllerBase
{
    [HttpGet("{barberId}")]
    public async Task<ActionResult<List<TimeBlockDto>>> GetTimeBlocks(int barberId)
    {
        return await Mediator.Send(new GetTimeBlocksQuery(barberId));
    }

    [HttpPost]
    public async Task<ActionResult<int>> CreateTimeBlock(CreateTimeBlockCommand command)
    {
        return await Mediator.Send(command);
    }
}

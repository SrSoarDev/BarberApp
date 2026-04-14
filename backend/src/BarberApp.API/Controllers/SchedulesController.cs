using BarberApp.Application.Schedules.Commands.CreateSchedule;
using BarberApp.Application.Schedules.Commands.UpdateSchedule;
using BarberApp.Application.Schedules.Commands.DeleteSchedule;
using BarberApp.Application.Schedules.Queries.GetSchedules;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BarberApp.API.Controllers;

[Authorize]
public class SchedulesController : ApiControllerBase
{
    [HttpGet("{barberId}")]
    public async Task<ActionResult<List<ScheduleDto>>> GetSchedules(int barberId)
    {
        return await Mediator.Send(new GetSchedulesQuery(barberId));
    }

    [HttpPost]
    public async Task<ActionResult<int>> CreateSchedule(CreateScheduleCommand command)
    {
        return await Mediator.Send(command);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> Update(int id, UpdateScheduleCommand command)
    {
        if (id != command.Id) return BadRequest();
        await Mediator.Send(command);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        await Mediator.Send(new DeleteScheduleCommand(id));
        return NoContent();
    }
}

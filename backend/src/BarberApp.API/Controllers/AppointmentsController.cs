using BarberApp.Application.Appointments.Commands.CreateAppointment;
using BarberApp.Application.Appointments.Commands.CancelAppointment;
using BarberApp.Application.Appointments.Commands.RescheduleAppointment;
using BarberApp.Application.Appointments.Queries.GetAppointmentsByBarber;
using Microsoft.AspNetCore.Mvc;

namespace BarberApp.API.Controllers;

public class AppointmentsController : ApiControllerBase
{
    [HttpGet("{barberId}")]
    public async Task<ActionResult<List<AppointmentDto>>> GetAppointments(int barberId, [FromQuery] DateOnly date)
    {
        return await Mediator.Send(new GetAppointmentsByBarberQuery(barberId, date));
    }

    [HttpPost]
    public async Task<ActionResult<int>> Create(CreateAppointmentCommand command)
    {
        return await Mediator.Send(command);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Cancel(int id)
    {
        await Mediator.Send(new CancelAppointmentCommand(id));
        return NoContent();
    }

    [HttpPut("{id}/reschedule")]
    public async Task<ActionResult> Reschedule(int id, RescheduleAppointmentCommand command)
    {
        if (id != command.Id) return BadRequest();
        await Mediator.Send(command);
        return NoContent();
    }
}

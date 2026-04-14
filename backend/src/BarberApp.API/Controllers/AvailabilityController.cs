using BarberApp.Application.Common.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BarberApp.API.Controllers;

// [Authorize]
public class AvailabilityController : ApiControllerBase
{
    private readonly IAvailabilityService _availabilityService;

    public AvailabilityController(IAvailabilityService availabilityService)
    {
        _availabilityService = availabilityService;
    }

    [HttpGet]
    public async Task<ActionResult<List<TimeOnly>>> GetAvailability([FromQuery] int barberId, [FromQuery] DateOnly date, CancellationToken cancellationToken)
    {
        var slots = await _availabilityService.GetAvailableSlotsAsync(barberId, date, cancellationToken);
        return Ok(slots);
    }
}

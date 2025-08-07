using Ex7.Contracts;
using Ex7.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace Ex7.Controllers;

[ApiController]
[Route("api/trips")]
public class TripsController(ITripService tripService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetTrips()
    {
        var trips = await tripService.GetTripsAsync();
        return Ok(trips);
    }

    [HttpPost("{idTrip:int}/clients")]
    public async Task<IActionResult> AssignClientToTrip(int idTrip, NewClientDto dto)
    {
        var result = await tripService.AssignClientToTripAsync(idTrip, dto);
        if (result.Contains("not found") || result.Contains("assigned"))
            return BadRequest(result);

        return Ok(result);
    }
}
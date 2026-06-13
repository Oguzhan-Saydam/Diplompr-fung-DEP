using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UBahn.Api.Data;

namespace UBahn.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TripsController : ControllerBase
{
    private readonly UBahnDbContext _context;

    public TripsController(UBahnDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetTrip(
        [FromQuery] string start,
        [FromQuery] string destination)
    {
        if (string.IsNullOrWhiteSpace(start) || string.IsNullOrWhiteSpace(destination))
        {
            return BadRequest(new
            {
                message = "Start and destination stations are required."
            });
        }

        var lines = await _context.Lines
            .Include(l => l.LineStations)
            .ThenInclude(ls => ls.Station)
            .ToListAsync();

        foreach (var line in lines)
        {
            var orderedStations = line.LineStations
                .OrderBy(ls => ls.Position)
                .ToList();

            var startStation = orderedStations
                .FirstOrDefault(ls => ls.Station != null &&
                                      ls.Station.Name.ToLower() == start.ToLower());

            var destinationStation = orderedStations
                .FirstOrDefault(ls => ls.Station != null &&
                                      ls.Station.Name.ToLower() == destination.ToLower());

            if (startStation != null && destinationStation != null)
            {
                var startPosition = startStation.Position;
                var destinationPosition = destinationStation.Position;

                var fromPosition = Math.Min(startPosition, destinationPosition);
                var toPosition = Math.Max(startPosition, destinationPosition);

                var stationsOnTrip = orderedStations
                    .Where(ls => ls.Position >= fromPosition && ls.Position <= toPosition)
                    .OrderBy(ls => ls.Position)
                    .ToList();

                var travelTime = stationsOnTrip
                    .Where(ls => ls.Position > fromPosition)
                    .Sum(ls => ls.TravelTimeFromPrevious);

                var intermediateStations = stationsOnTrip
                    .Where(ls => ls.Position != startPosition &&
                                 ls.Position != destinationPosition)
                    .Select(ls => ls.Station!.Name)
                    .ToList();

                return Ok(new
                {
                    Start = start,
                    Destination = destination,
                    Line = line.Name,
                    TravelTime = travelTime,
                    NumberOfStations = stationsOnTrip.Count,
                    IntermediateStations = intermediateStations
                });
            }
        }

        return NotFound(new
        {
            message = "The stations are not on the same line. Transfers are not supported."
        });
    }
}

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UBahn.Api.Data;
using UBahn.Api.Models;

namespace UBahn.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class LineStationsController : ControllerBase
{
    private readonly UBahnDbContext _context;

    public LineStationsController(UBahnDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<object>>> GetLineStations()
    {
        var lineStations = await _context.LineStations
            .Include(ls => ls.Line)
            .Include(ls => ls.Station)
            .OrderBy(ls => ls.LineId)
            .ThenBy(ls => ls.Position)
            .Select(ls => new
            {
                ls.Id,
                ls.LineId,
                LineName = ls.Line != null ? ls.Line.Name : "",
                ls.StationId,
                StationName = ls.Station != null ? ls.Station.Name : "",
                ls.Position,
                ls.TravelTimeFromPrevious
            })
            .ToListAsync();

        return Ok(lineStations);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<object>> GetLineStation(int id)
    {
        var lineStation = await _context.LineStations
            .Include(ls => ls.Line)
            .Include(ls => ls.Station)
            .Where(ls => ls.Id == id)
            .Select(ls => new
            {
                ls.Id,
                ls.LineId,
                LineName = ls.Line != null ? ls.Line.Name : "",
                ls.StationId,
                StationName = ls.Station != null ? ls.Station.Name : "",
                ls.Position,
                ls.TravelTimeFromPrevious
            })
            .FirstOrDefaultAsync();

        if (lineStation == null)
        {
            return NotFound();
        }

        return Ok(lineStation);
    }

    [HttpPost]
    public async Task<ActionResult<LineStation>> CreateLineStation(LineStation lineStation)
    {
        _context.LineStations.Add(lineStation);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetLineStation), new { id = lineStation.Id }, lineStation);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateLineStation(int id, LineStation lineStation)
    {
        if (id != lineStation.Id)
        {
            return BadRequest();
        }

        _context.Entry(lineStation).State = EntityState.Modified;
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteLineStation(int id)
    {
        var lineStation = await _context.LineStations.FindAsync(id);

        if (lineStation == null)
        {
            return NotFound();
        }

        _context.LineStations.Remove(lineStation);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
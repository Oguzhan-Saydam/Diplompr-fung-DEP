using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UBahn.Api.Data;
using UBahn.Api.Models;

namespace UBahn.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class LinesController : ControllerBase
{
    private readonly UBahnDbContext _context;

    public LinesController(UBahnDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Line>>> GetLines()
    {
        return await _context.Lines.ToListAsync();
    }



    [HttpGet("{id}")]
    public async Task<ActionResult<Line>> GetLine(int id)
    {
        var line = await _context.Lines.FindAsync(id);

        if (line == null)
        {
            return NotFound();
        }

        return line;
    }

    [HttpPost]
    public async Task<ActionResult<Line>> CreateLine(Line line)
    {
        _context.Lines.Add(line);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetLine), new { id = line.Id }, line);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateLine(int id, Line line)
    {
        if (id != line.Id)
        {
            return BadRequest();
        }

        _context.Entry(line).State = EntityState.Modified;
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteLine(int id)
    {
        var line = await _context.Lines.FindAsync(id);

        if (line == null)
        {
            return NotFound();
        }

        _context.Lines.Remove(line);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpGet("with-stations")]
    public async Task<IActionResult> GetLinesWithStations()
    {
        var lines = await _context.Lines
            .Include(l => l.LineStations)
                .ThenInclude(ls => ls.Station)
            .Select(l => new
            {
                l.Id,
                l.Name,
                l.Color,
                Stations = l.LineStations
                    .OrderBy(ls => ls.Position)
                    .Select(ls => new
                    {
                        LineStationId = ls.Id,
                        StationId = ls.StationId,
                        Name = ls.Station != null ? ls.Station.Name : "",
                        ls.Position,
                        ls.TravelTimeFromPrevious
                    })
                    .ToList()
            })
            .ToListAsync();

        return Ok(lines);
    }
}
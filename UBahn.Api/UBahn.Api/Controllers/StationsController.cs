using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UBahn.Api.Data;
using UBahn.Api.Models;

namespace UBahn.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class StationsController : ControllerBase
{
    private readonly UBahnDbContext _context;

    public StationsController(UBahnDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Station>>> GetStations()
    {
        return await _context.Stations.ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Station>> GetStation(int id)
    {
        var station = await _context.Stations.FindAsync(id);

        if (station == null)
        {
            return NotFound();
        }

        return station;
    }

    [HttpPost]
    public async Task<ActionResult<Station>> CreateStation(Station station)
    {
        _context.Stations.Add(station);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetStation), new { id = station.Id }, station);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateStation(int id, Station station)
    {
        if (id != station.Id)
        {
            return BadRequest();
        }

        _context.Entry(station).State = EntityState.Modified;
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteStation(int id)
    {
        var station = await _context.Stations.FindAsync(id);

        if (station == null)
        {
            return NotFound();
        }

        _context.Stations.Remove(station);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
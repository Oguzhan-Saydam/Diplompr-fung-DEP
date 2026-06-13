using Microsoft.EntityFrameworkCore;
using UBahn.Api.Models;

namespace UBahn.Api.Data;

public class UBahnDbContext : DbContext
{
    public UBahnDbContext(DbContextOptions<UBahnDbContext> options)
        : base(options)
    {
    }

    public DbSet<Line> Lines { get; set; }
    public DbSet<Station> Stations { get; set; }
    public DbSet<LineStation> LineStations { get; set; }
}

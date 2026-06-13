namespace UBahn.Api.Models;

public class Line
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Color { get; set; } = string.Empty;

    public ICollection<LineStation> LineStations { get; set; } = new List<LineStation>();
}

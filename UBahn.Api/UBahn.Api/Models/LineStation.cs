namespace UBahn.Api.Models;

public class LineStation
{
    public int Id { get; set; }

    public int LineId { get; set; }

    public Line? Line { get; set; }

    public int StationId { get; set; }

    public Station? Station { get; set; }

    public int Position { get; set; }

    public int TravelTimeFromPrevious { get; set; }
}
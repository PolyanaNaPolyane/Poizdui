namespace Poizdui.Domain.Entities;

public class Route : BaseEntity
{
    public Guid OriginStationId { get; set; }
    public Station OriginStation { get; set; }

    public Guid DestinationStationId { get; set; }
    public Station DestinationStation { get; set; }

    public int RouteNumber { get; set; }
}
namespace Poizdui.Domain.Entities;

public class Schedule
{
    public Guid TrainId { get; set; }
    public Train Train { get; set; }
    
    public Guid RouteId { get; set; }
    public Route Route { get; set; }
    
    public DateTime ArrivalAt { get; set; }
    public DateTime DepartureAt { get; set; }
}
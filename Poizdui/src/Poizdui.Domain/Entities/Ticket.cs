using Poizdui.Domain.Enums;

namespace Poizdui.Domain.Entities;

public class Ticket : BaseEntity
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Email { get; set; }
    
    public Guid TrainId { get; set; }
    public Train Train { get; set; }
    
    public Guid TrainCarId { get; set; }
    public TrainCar TrainCar { get; set; }
    
    public int SeatNumber { get; set; }
    
    public DateTime DepartureAt { get; set; }

    public string QrPayload { get; set; }

    public TicketStatus Status { get; set; } = TicketStatus.Pending;
    public DateTime ReservedAt { get; set; } = DateTime.UtcNow;
    public string? PayPalOrderId { get; set; }
    public decimal Price { get; set; }
}
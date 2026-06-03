using Poizdui.Domain.Enums;

namespace Poizdui.Domain.Entities;

public class TrainCar : BaseEntity
{
    public Guid TrainId { get; set; }
    public Train Train { get; set; }

    public int SeatCapacity { get; set; }
    public CarType Type { get; set; }
    public int Number { get; set; }
}
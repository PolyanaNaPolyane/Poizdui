using Poizdui.Domain.Enums;

namespace Poizdui.Domain.Entities;

public class Train : BaseEntity
{
    public string Code { get; set; }
    public TrainType Type { get; set; }

    public ICollection<TrainCar> TrainCars { get; set; }
}
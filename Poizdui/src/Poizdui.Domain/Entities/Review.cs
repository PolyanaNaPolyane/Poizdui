namespace Poizdui.Domain.Entities;

public class Review : BaseEntity
{
    public Guid TrainId { get; set; }
    public Train Train { get; set; }

    public Guid TrainCarId { get; set; }
    public TrainCar TrainCar { get; set; }

    public Guid UserId { get; set; }
    public User User { get; set; }

    public int Rating { get; set; }
    public string Comment { get; set; }
    public DateTime CreatedAt { get; set; }
}
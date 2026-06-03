using Poizdui.Domain.Interfaces;

namespace Poizdui.Domain.Entities;

public abstract class BaseEntity : IBaseEntity
{
    public Guid Id { get; set; }
}
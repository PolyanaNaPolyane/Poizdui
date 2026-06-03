using Microsoft.AspNetCore.Identity;
using Poizdui.Domain.Interfaces;

namespace Poizdui.Domain.Entities;

public class User : IdentityUser<Guid>, IBaseEntity
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public DateTime RegistrationDate { get; set; }
    public DateTime LastLogin { get; set; }
}
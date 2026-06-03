using Microsoft.EntityFrameworkCore;
using Poizdui.Domain.Entities;

namespace Poizdui.Infrastructure.Interfaces;

public interface IApplicationContext
{
    public DbSet<Review> Reviews { get; set; }
    public DbSet<Route> Routes { get; set; }
    public DbSet<Schedule> Schedules { get; set; }
    public DbSet<Station> Stations { get; set; }
    public DbSet<Ticket> Tickets { get; set; }
    public DbSet<Train> Trains { get; set; }
    public DbSet<TrainCar> TrainCars { get; set; }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Poizdui.Domain.Entities;
using Poizdui.Infrastructure.Interfaces;

namespace Poizdui.Infrastructure.Services;

public class ApplicationContext(DbContextOptions<ApplicationContext> options)
    : IdentityDbContext<User, IdentityRole<Guid>, Guid>(options), IApplicationContext
{
    public DbSet<Review> Reviews { get; set; }
    public DbSet<Route> Routes { get; set; }
    public DbSet<Schedule> Schedules { get; set; }
    public DbSet<Station> Stations { get; set; }
    public DbSet<Ticket> Tickets { get; set; }
    public DbSet<Train> Trains { get; set; }
    public DbSet<TrainCar> TrainCars { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Ticket>()
            .HasIndex(ticket => new
            {
                ticket.TrainId,
                ticket.TrainCarId,
                ticket.SeatNumber,
                ticket.DepartureAt,
                ticket.Status
            });

        modelBuilder.Entity<Schedule>()
            .HasKey(schedule => new
            {
                schedule.TrainId,
                schedule.RouteId,
                schedule.DepartureAt
            });

        modelBuilder.Entity<Ticket>()
            .HasOne(ticket => ticket.Train)
            .WithMany()
            .HasForeignKey(ticket => ticket.TrainId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Ticket>()
            .HasOne(ticket => ticket.TrainCar)
            .WithMany()
            .HasForeignKey(ticket => ticket.TrainCarId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Route>()
            .HasOne(route => route.OriginStation)
            .WithMany()
            .HasForeignKey(route => route.OriginStationId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Route>()
            .HasOne(route => route.DestinationStation)
            .WithMany()
            .HasForeignKey(route => route.DestinationStationId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<TrainCar>()
            .HasOne(trainCar => trainCar.Train)
            .WithMany(train => train.TrainCars)
            .HasForeignKey(trainCar => trainCar.TrainId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Review>()
            .HasOne(review => review.Train)
            .WithMany()
            .HasForeignKey(review => review.TrainId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Review>()
            .HasOne(review => review.TrainCar)
            .WithMany()
            .HasForeignKey(review => review.TrainCarId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Review>()
            .HasOne(review => review.User)
            .WithMany()
            .HasForeignKey(review => review.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
using Microsoft.EntityFrameworkCore;
using Poizdui.Domain.Entities;
using Poizdui.Domain.Enums;
using Poizdui.Infrastructure.Services;
using Route = Poizdui.Domain.Entities.Route;

namespace Poizdui.Api.Utils;

public static class Seeder
{
    public static async Task SeedAsync(ApplicationContext db)
    {
        if (await db.Stations.AnyAsync()) return;

        var kyiv = new Station { Id = Guid.NewGuid(), Name = "Київ-Пасажирський", City = "Київ" };
        var lviv = new Station { Id = Guid.NewGuid(), Name = "Львів", City = "Львів" };
        var kharkiv = new Station { Id = Guid.NewGuid(), Name = "Харків-Пасажирський", City = "Харків" };
        var odesa = new Station { Id = Guid.NewGuid(), Name = "Одеса-Головна", City = "Одеса" };

        db.Stations.AddRange(kyiv, lviv, kharkiv, odesa);

        var routeKyivLviv = new Route
            { Id = Guid.NewGuid(), OriginStationId = kyiv.Id, DestinationStationId = lviv.Id, RouteNumber = 721 };
        var routeKyivKharkiv = new Route
            { Id = Guid.NewGuid(), OriginStationId = kyiv.Id, DestinationStationId = kharkiv.Id, RouteNumber = 100 };
        var routeKyivOdesa = new Route
            { Id = Guid.NewGuid(), OriginStationId = kyiv.Id, DestinationStationId = odesa.Id, RouteNumber = 113 };

        db.Routes.AddRange(routeKyivLviv, routeKyivKharkiv, routeKyivOdesa);

        var t1 = new Train { Id = Guid.NewGuid(), Code = "721К", Type = TrainType.Intercity };
        var t2 = new Train { Id = Guid.NewGuid(), Code = "723К", Type = TrainType.Intercity };
        var t3 = new Train { Id = Guid.NewGuid(), Code = "113Л", Type = TrainType.NightExpress };
        var t4 = new Train { Id = Guid.NewGuid(), Code = "0640", Type = TrainType.Flagship };
        var t5 = new Train { Id = Guid.NewGuid(), Code = "101К", Type = TrainType.Intercity };
        var t6 = new Train { Id = Guid.NewGuid(), Code = "113О", Type = TrainType.NightExpress };

        db.Trains.AddRange(t1, t2, t3, t4, t5, t6);

        db.TrainCars.AddRange(
            new TrainCar
                { Id = Guid.NewGuid(), TrainId = t1.Id, Number = 1, Type = CarType.Seating, SeatCapacity = 56 },
            new TrainCar
                { Id = Guid.NewGuid(), TrainId = t1.Id, Number = 2, Type = CarType.Seating, SeatCapacity = 56 },
            new TrainCar
                { Id = Guid.NewGuid(), TrainId = t1.Id, Number = 3, Type = CarType.Seating, SeatCapacity = 56 },
            new TrainCar
                { Id = Guid.NewGuid(), TrainId = t1.Id, Number = 4, Type = CarType.Seating, SeatCapacity = 56 },
            new TrainCar
                { Id = Guid.NewGuid(), TrainId = t2.Id, Number = 1, Type = CarType.Seating, SeatCapacity = 56 },
            new TrainCar
                { Id = Guid.NewGuid(), TrainId = t2.Id, Number = 2, Type = CarType.Seating, SeatCapacity = 56 },
            new TrainCar
                { Id = Guid.NewGuid(), TrainId = t2.Id, Number = 3, Type = CarType.Seating, SeatCapacity = 56 },
            new TrainCar
                { Id = Guid.NewGuid(), TrainId = t3.Id, Number = 1, Type = CarType.Platzkart, SeatCapacity = 54 },
            new TrainCar
                { Id = Guid.NewGuid(), TrainId = t3.Id, Number = 2, Type = CarType.Platzkart, SeatCapacity = 54 },
            new TrainCar { Id = Guid.NewGuid(), TrainId = t3.Id, Number = 3, Type = CarType.Coupe, SeatCapacity = 36 },
            new TrainCar { Id = Guid.NewGuid(), TrainId = t3.Id, Number = 4, Type = CarType.Lux, SeatCapacity = 18 },
            new TrainCar { Id = Guid.NewGuid(), TrainId = t4.Id, Number = 1, Type = CarType.Lux, SeatCapacity = 18 },
            new TrainCar { Id = Guid.NewGuid(), TrainId = t4.Id, Number = 2, Type = CarType.Lux, SeatCapacity = 18 },
            new TrainCar { Id = Guid.NewGuid(), TrainId = t4.Id, Number = 3, Type = CarType.Coupe, SeatCapacity = 36 },
            new TrainCar
                { Id = Guid.NewGuid(), TrainId = t5.Id, Number = 1, Type = CarType.Seating, SeatCapacity = 56 },
            new TrainCar
                { Id = Guid.NewGuid(), TrainId = t5.Id, Number = 2, Type = CarType.Seating, SeatCapacity = 56 },
            new TrainCar
                { Id = Guid.NewGuid(), TrainId = t6.Id, Number = 1, Type = CarType.Platzkart, SeatCapacity = 54 },
            new TrainCar { Id = Guid.NewGuid(), TrainId = t6.Id, Number = 2, Type = CarType.Coupe, SeatCapacity = 36 }
        );

        var today = DateTime.UtcNow.Date;
        var tomorrow = today.AddDays(1);

        db.Schedules.AddRange(
            new Schedule
            {
                TrainId = t1.Id, RouteId = routeKyivLviv.Id, DepartureAt = today.AddHours(6).AddMinutes(45),
                ArrivalAt = today.AddHours(11).AddMinutes(23)
            },
            new Schedule
            {
                TrainId = t2.Id, RouteId = routeKyivLviv.Id, DepartureAt = today.AddHours(10).AddMinutes(15),
                ArrivalAt = today.AddHours(14).AddMinutes(58)
            },
            new Schedule
            {
                TrainId = t3.Id, RouteId = routeKyivLviv.Id, DepartureAt = today.AddHours(22).AddMinutes(5),
                ArrivalAt = tomorrow.AddHours(5).AddMinutes(10)
            },
            new Schedule
            {
                TrainId = t4.Id, RouteId = routeKyivLviv.Id, DepartureAt = today.AddHours(4).AddMinutes(32),
                ArrivalAt = today.AddHours(11).AddMinutes(47)
            },
            new Schedule
            {
                TrainId = t1.Id, RouteId = routeKyivLviv.Id, DepartureAt = tomorrow.AddHours(6).AddMinutes(45),
                ArrivalAt = tomorrow.AddHours(11).AddMinutes(23)
            },
            new Schedule
            {
                TrainId = t2.Id, RouteId = routeKyivLviv.Id, DepartureAt = tomorrow.AddHours(10).AddMinutes(15),
                ArrivalAt = tomorrow.AddHours(14).AddMinutes(58)
            },
            new Schedule
            {
                TrainId = t5.Id, RouteId = routeKyivKharkiv.Id, DepartureAt = today.AddHours(7),
                ArrivalAt = today.AddHours(9).AddMinutes(20)
            },
            new Schedule
            {
                TrainId = t5.Id, RouteId = routeKyivKharkiv.Id, DepartureAt = today.AddHours(14).AddMinutes(30),
                ArrivalAt = today.AddHours(16).AddMinutes(50)
            },
            new Schedule
            {
                TrainId = t6.Id, RouteId = routeKyivOdesa.Id, DepartureAt = today.AddHours(20),
                ArrivalAt = tomorrow.AddHours(3).AddMinutes(30)
            }
        );

        await db.SaveChangesAsync();
    }
}
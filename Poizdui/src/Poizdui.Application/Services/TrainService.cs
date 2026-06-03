using Microsoft.EntityFrameworkCore;
using Poizdui.Application.DTOs;
using Poizdui.Application.Interfaces;
using Poizdui.Application.Utils;
using Poizdui.Domain;
using Poizdui.Domain.Enums;
using Poizdui.Infrastructure.Interfaces;

namespace Poizdui.Application.Services;

public class TrainService(IApplicationContext db) : ITrainService
{
    public async Task<IReadOnlyList<TrainSearchResultDto>> SearchAsync(
        string from, string to, string date, CancellationToken cancellationToken = default)
    {
        if (!DateOnly.TryParse(date, out var searchDate))
            return [];

        var dayStart = searchDate.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var dayEnd = searchDate.ToDateTime(TimeOnly.MaxValue, DateTimeKind.Utc);

        var schedules = await db.Schedules
            .Include(s => s.Train).ThenInclude(t => t.TrainCars)
            .Include(s => s.Route).ThenInclude(r => r.OriginStation)
            .Include(s => s.Route).ThenInclude(r => r.DestinationStation)
            .Where(s => s.DepartureAt >= dayStart && s.DepartureAt <= dayEnd &&
                        s.Route.OriginStation.Name.Contains(from) &&
                        s.Route.DestinationStation.Name.Contains(to))
            .ToListAsync(cancellationToken);

        if (schedules.Count == 0)
            return [];

        var trainIds = schedules.Select(s => s.TrainId).Distinct().ToList();

        var takenTickets = await db.Tickets
            .Where(t => trainIds.Contains(t.TrainId) && t.DepartureAt >= dayStart && t.DepartureAt <= dayEnd)
            .Select(t => new { t.TrainId, t.TrainCarId, t.SeatNumber })
            .ToListAsync(cancellationToken);

        return schedules.Select(schedule =>
        {
            var train = schedule.Train;
            var takenForTrain = takenTickets.Where(t => t.TrainId == train.Id).ToList();

            var wagons = train.TrainCars
                .OrderBy(c => c.Number)
                .Select(car =>
                {
                    var taken = takenForTrain
                        .Where(t => t.TrainCarId == car.Id)
                        .Select(t => t.SeatNumber)
                        .ToHashSet();

                    var seats = Enumerable.Range(1, car.SeatCapacity)
                        .Select(n => new SeatDto(n, taken.Contains(n)))
                        .ToArray();

                    return new WagonDto(car.Id, car.Number, MapCarType(car.Type), GetBasePrice(car.Type), seats);
                })
                .ToArray();

            var totalCapacity = train.TrainCars.Sum(c => c.SeatCapacity);
            var minPrice = train.TrainCars.Any() ? train.TrainCars.Min(c => GetBasePrice(c.Type)) : 0m;
            var maxPrice = train.TrainCars.Any() ? train.TrainCars.Max(c => GetBasePrice(c.Type)) : 0m;

            return new TrainSearchResultDto(
                Id: train.Id,
                Name: $"{TrainTypeHelper.GetTrainTypeName(train.Type)} {train.Code}",
                Type: TrainTypeHelper.GetTrainTypeName(train.Type),
                Departure: schedule.DepartureAt,
                Arrival: schedule.ArrivalAt,
                Duration: schedule.ArrivalAt - schedule.DepartureAt,
                AvailableSeats: totalCapacity - takenForTrain.Count,
                MinPrice: minPrice,
                MaxPrice: maxPrice,
                Route: schedule.Route.RouteNumber.ToString("D4"),
                From: schedule.Route.OriginStation.Name,
                To: schedule.Route.DestinationStation.Name,
                Wagons: wagons);
        }).ToList();
    }

    public async Task<IReadOnlyList<WagonDto>?> GetWagonsAsync(Guid trainId, string date,
        CancellationToken cancellationToken = default)
    {
        if (!DateOnly.TryParse(date, out var searchDate))
            return null;

        var dayStart = searchDate.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var dayEnd = searchDate.ToDateTime(TimeOnly.MaxValue, DateTimeKind.Utc);

        var trainCars = await db.TrainCars
            .Where(c => c.TrainId == trainId)
            .OrderBy(c => c.Number)
            .ToListAsync(cancellationToken);

        if (trainCars.Count == 0)
            return null;

        var takenSeats = await db.Tickets
            .Where(t => t.TrainId == trainId && t.DepartureAt >= dayStart && t.DepartureAt <= dayEnd)
            .Select(t => new { t.TrainCarId, t.SeatNumber })
            .ToListAsync(cancellationToken);

        return trainCars.Select(car =>
        {
            var taken = takenSeats
                .Where(t => t.TrainCarId == car.Id)
                .Select(t => t.SeatNumber)
                .ToHashSet();

            var seats = Enumerable.Range(1, car.SeatCapacity)
                .Select(n => new SeatDto(n, taken.Contains(n)))
                .ToArray();

            return new WagonDto(car.Id, car.Number, MapCarType(car.Type), GetBasePrice(car.Type), seats);
        }).ToList();
    }

    public async Task<IReadOnlyList<PopularRouteDto>> GetPopularRoutesAsync(int count = 4,
        CancellationToken cancellationToken = default)
    {
        var ticketCounts = await db.Tickets
            .Join(db.Schedules,
                t => new { t.TrainId, t.DepartureAt },
                s => new { s.TrainId, s.DepartureAt },
                (t, s) => s.RouteId)
            .GroupBy(routeId => routeId)
            .Select(g => new { RouteId = g.Key, Count = g.Count() })
            .OrderByDescending(x => x.Count)
            .Take(count)
            .ToListAsync(cancellationToken);

        if (ticketCounts.Count == 0)
        {
            var fallback = await db.Schedules
                .Include(s => s.Route).ThenInclude(r => r.OriginStation)
                .Include(s => s.Route).ThenInclude(r => r.DestinationStation)
                .Include(s => s.Train).ThenInclude(t => t.TrainCars)
                .GroupBy(s => s.RouteId)
                .Select(g => new
                {
                    From = g.First().Route.OriginStation.Name,
                    To = g.First().Route.DestinationStation.Name,
                    AvgMinutes = g.Average(s => EF.Functions.DateDiffMinute(s.DepartureAt, s.ArrivalAt)),
                    MinPrice = g.SelectMany(s => s.Train.TrainCars).Min(c =>
                        c.Type == CarType.Platzkart ? 510m :
                        c.Type == CarType.Coupe ? 590m :
                        c.Type == CarType.Lux ? 750m : 480m),
                    ScheduleCount = g.Count()
                })
                .OrderByDescending(x => x.ScheduleCount)
                .Take(count)
                .ToListAsync(cancellationToken);

            return fallback.Select(r => ToDto(r.From, r.To, r.AvgMinutes, r.MinPrice)).ToList();
        }

        var topRouteIds = ticketCounts.Select(x => x.RouteId).ToList();

        var routes = await db.Routes
            .Include(r => r.OriginStation)
            .Include(r => r.DestinationStation)
            .Where(r => topRouteIds.Contains(r.Id))
            .ToListAsync(cancellationToken);

        var scheduleStats = await db.Schedules
            .Include(s => s.Train).ThenInclude(t => t.TrainCars)
            .Where(s => topRouteIds.Contains(s.RouteId))
            .GroupBy(s => s.RouteId)
            .Select(g => new
            {
                RouteId = g.Key,
                AvgMinutes = g.Average(s => EF.Functions.DateDiffMinute(s.DepartureAt, s.ArrivalAt)),
                MinPrice = g.SelectMany(s => s.Train.TrainCars).Min(c =>
                    c.Type == CarType.Platzkart ? 510m :
                    c.Type == CarType.Coupe ? 590m :
                    c.Type == CarType.Lux ? 750m : 480m)
            })
            .ToListAsync(cancellationToken);

        return ticketCounts.Select(tc =>
        {
            var route = routes.First(r => r.Id == tc.RouteId);
            var stats = scheduleStats.FirstOrDefault(s => s.RouteId == tc.RouteId);
            return ToDto(route.OriginStation.Name, route.DestinationStation.Name,
                stats?.AvgMinutes ?? 0, stats?.MinPrice ?? 0m);
        }).ToList();
    }

    private static PopularRouteDto ToDto(string from, string to, double avgMinutes, decimal minPrice)
    {
        var hours = (int)avgMinutes / 60;
        var mins = (int)avgMinutes % 60;
        var duration = mins == 0 ? $"{hours} год" : $"{hours} год {mins} хв";
        return new PopularRouteDto(from, to, duration, minPrice);
    }

    private static string MapCarType(CarType type) => type switch
    {
        CarType.Platzkart => "platzkart",
        CarType.Coupe => "coupe",
        CarType.Lux => "lux",
        CarType.Seating => "seating",
        _ => "coupe",
    };

    private static decimal GetBasePrice(CarType type) => type switch
    {
        CarType.Platzkart => 510m,
        CarType.Coupe => 590m,
        CarType.Lux => 750m,
        CarType.Seating => 480m,
        _ => 500m,
    };


    public async Task<ServiceResult<TrainExtendedDto>> CreateTrainAsync(TrainCreateDto dto, CancellationToken cancellationToken = default)
    {
        var train = new Poizdui.Domain.Entities.Train
        {
            Code = dto.Code,
            Type = Enum.Parse<TrainType>(dto.Type, true)
        };

        db.Trains.Add(train);
        await db.SaveChangesAsync(cancellationToken);

        return ServiceResult<TrainExtendedDto>.Success(new TrainExtendedDto(train.Id, train.Code, train.Type.ToString()));
    }

    public async Task<ServiceResult<IReadOnlyList<ModeratorTrainDto>>> GetAllForModeratorAsync(CancellationToken cancellationToken = default)
    {
        var trains = await db.Trains
            .Select(t => new ModeratorTrainDto(
                t.Id,
                t.Code,
                t.Type.ToString(),
                db.TrainCars
                    .Where(tc => tc.TrainId == t.Id)
                    .OrderBy(tc => tc.Number)
                    .Select(tc => new ModeratorCarriageDto(tc.Id, tc.Number, tc.Type.ToString(), tc.SeatCapacity))
                    .ToList()
            ))
            .ToListAsync(cancellationToken);

        return ServiceResult<IReadOnlyList<ModeratorTrainDto>>.Success(trains);
    }

    public async Task<ServiceResult<int>> GetCarriagesCountAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var count = await db.TrainCars.CountAsync(c => c.TrainId == id, cancellationToken);
        return ServiceResult<int>.Success(count);
    }

    public async Task<ServiceResult> CreateCarriageAsync(Guid id, CarriageCreateDto dto, CancellationToken cancellationToken = default)
    {
        var trainExists = await db.Trains.AnyAsync(t => t.Id == id, cancellationToken);
        if (!trainExists) 
            return ServiceResult.NotFound("Поїзд не знайдено.");

        var trainCar = new Poizdui.Domain.Entities.TrainCar 
        {
            TrainId = id,
            Number = dto.Number,
            SeatCapacity = dto.TotalSeats,
            Type = Enum.Parse<CarType>(dto.Type, true) 
        };
        
        db.TrainCars.Add(trainCar);
        await db.SaveChangesAsync(cancellationToken);
        
        return ServiceResult.Success();
    }

    public async Task<ServiceResult<TrainExtendedDto>> UpdateTrainAsync(Guid id, TrainCreateDto dto, CancellationToken cancellationToken = default)
    {
        var train = await db.Trains.FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
        if (train == null) 
            return ServiceResult<TrainExtendedDto>.NotFound("Поїзд не знайдено.");

        train.Code = dto.Code; 
        train.Type = Enum.Parse<TrainType>(dto.Type, true); 

        await db.SaveChangesAsync(cancellationToken);
        return ServiceResult<TrainExtendedDto>.Success(new TrainExtendedDto(train.Id, train.Code, train.Type.ToString()));
    }

    public async Task<ServiceResult<CarriageExtendedDto>> UpdateCarriageAsync(Guid carriageId, CarriageCreateDto dto, CancellationToken cancellationToken = default)
    {
        var carriage = await db.TrainCars.FirstOrDefaultAsync(c => c.Id == carriageId, cancellationToken);
        if (carriage == null) 
            return ServiceResult<CarriageExtendedDto>.NotFound("Вагон не знайдено.");

        carriage.Type = Enum.Parse<CarType>(dto.Type, true);
        carriage.SeatCapacity = dto.TotalSeats; 

        await db.SaveChangesAsync(cancellationToken);
        return ServiceResult<CarriageExtendedDto>.Success(new CarriageExtendedDto(carriage.Id, carriage.TrainId, carriage.Number, carriage.SeatCapacity, carriage.Type.ToString()));
    }

    public async Task<ServiceResult> DeleteCarriageAsync(Guid carriageId, CancellationToken cancellationToken = default)
    {
        var carriageToDelete = await db.TrainCars.FirstOrDefaultAsync(c => c.Id == carriageId, cancellationToken);
        if (carriageToDelete == null) 
            return ServiceResult.NotFound("Вагон не знайдено.");

        var trainId = carriageToDelete.TrainId;
        var deletedNumber = carriageToDelete.Number;

        db.TrainCars.Remove(carriageToDelete);

        var downstreamCarriages = await db.TrainCars
            .Where(c => c.TrainId == trainId && c.Number > deletedNumber)
            .ToListAsync(cancellationToken);

        foreach (var car in downstreamCarriages)
        {
            car.Number -= 1;
        }

        await db.SaveChangesAsync(cancellationToken);
        return ServiceResult.Success();
    }

    public async Task<ServiceResult> DeleteTrainAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var train = await db.Trains.FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
        if (train == null) 
            return ServiceResult.NotFound("Поїзд не знайдено.");

        var isAssignedToSchedules = await db.Schedules.AnyAsync(s => s.TrainId == id, cancellationToken);
        if (isAssignedToSchedules)
        {
            return ServiceResult.BadRequest("Неможливо видалити поїзд: він задіяний у діючому розкладі рухів!");
        }

        var trainCars = await db.TrainCars.Where(tc => tc.TrainId == id).ToListAsync(cancellationToken);
        if (trainCars.Any())
        {
            db.TrainCars.RemoveRange(trainCars);
        }

        db.Trains.Remove(train);
        await db.SaveChangesAsync(cancellationToken);
        
        return ServiceResult.Success();
    }
}
namespace Poizdui.Application.DTOs;

public record SeatDto(int Number, bool IsOccupied);

public record PopularRouteDto(string From, string To, string Duration, decimal Price);

public record WagonDto(Guid Id, int Number, string Type, decimal Price, SeatDto[] Seats);

public record TrainSearchResultDto(
    Guid Id,
    string Name,
    string Type,
    DateTime Departure,
    DateTime Arrival,
    TimeSpan Duration,
    int AvailableSeats,
    decimal MinPrice,
    decimal MaxPrice,
    string Route,
    string From,
    string To,
    WagonDto[] Wagons);

public record AdminRouteStatsDto(
    string From, 
    string To, 
    int TicketsCount, 
    decimal TotalEarnings
);

public record TrainCreateDto(string Code, string Type);
public record CarriageCreateDto(int Number, string Type, int TotalSeats);
public record ModeratorTrainDto(Guid Id, string Code, string Type, List<ModeratorCarriageDto> TrainCars);
public record ModeratorCarriageDto(Guid Id, int Number, string Type, int TotalSeats);
public record TrainExtendedDto(Guid Id, string Code, string Type);
public record CarriageExtendedDto(Guid Id, Guid TrainId, int Number, int TotalSeats, string Type);
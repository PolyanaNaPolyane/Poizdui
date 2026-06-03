namespace Poizdui.Application.DTOs;

public record CreateTicketRequest(
    string FirstName,
    string LastName,
    string Email,
    Guid TrainId,
    Guid TrainCarId,
    int SeatNumber,
    DateTime DepartureAt);

public record BookedTicketDto(Guid TrainId, Guid TrainCarId, int SeatNumber, DateTime DepartureAt, string QrPayload);

public record ReserveTicketRequest(
    string FirstName,
    string LastName,
    string Email,
    Guid TrainId,
    Guid TrainCarId,
    int SeatNumber,
    DateTime DepartureAt,
    decimal Price);

public record ReservedTicketDto(Guid TicketId, string PayPalOrderId);

public record UserTicketDto(
    Guid Id,
    string From,
    string To,
    DateTime DepartureAt,
    DateTime ArrivalAt,
    string TrainName,
    int WagonNumber,
    int SeatNumber,
    string RouteNumber,
    decimal Price,
    string QrPayload);
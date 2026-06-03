using Poizdui.Domain;

namespace Poizdui.Infrastructure.Interfaces;

public interface IGoogleWalletService
{
    ServiceResult<string> GenerateSaveUrl(UserTicket ticket);
}

public record UserTicket(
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
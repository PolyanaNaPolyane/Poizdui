using Microsoft.EntityFrameworkCore;
using Poizdui.Application.DTOs;
using Poizdui.Domain;
using Poizdui.Application.Interfaces;
using Poizdui.Application.Utils;
using Poizdui.Domain.Entities;
using Poizdui.Domain.Enums;
using Poizdui.Infrastructure.Interfaces;

namespace Poizdui.Application.Services;

public class TicketService(IApplicationContext db, IPayPalService payPal) : ITicketService
{
    public async Task<ServiceResult<BookedTicketDto>> BookAsync(CreateTicketRequest request,
        CancellationToken cancellationToken = default)
    {
        var trainCar =
            await db.TrainCars.FirstOrDefaultAsync(c => c.Id == request.TrainCarId && c.TrainId == request.TrainId,
                cancellationToken);

        if (trainCar is null)
            return ServiceResult<BookedTicketDto>.NotFound("Train car not found.");

        if (request.SeatNumber < 1 || request.SeatNumber > trainCar.SeatCapacity)
            return ServiceResult<BookedTicketDto>.BadRequest("Seat number is out of range.");

        if (await IsSeatTakenAsync(request.TrainId, request.TrainCarId, request.SeatNumber, request.DepartureAt,
                cancellationToken))
            return ServiceResult<BookedTicketDto>.Conflict("This seat is already booked.");

        var ticket = new Ticket
        {
            FirstName = request.FirstName,
            LastName = request.LastName,
            Email = request.Email,
            TrainId = request.TrainId,
            TrainCarId = request.TrainCarId,
            SeatNumber = request.SeatNumber,
            DepartureAt = request.DepartureAt,
            QrPayload = $"{request.TrainId}/{request.TrainCarId}/{request.SeatNumber}/{request.DepartureAt:O}",
            Status = TicketStatus.Confirmed,
            ReservedAt = DateTime.UtcNow,
        };

        db.Tickets.Add(ticket);
        await db.SaveChangesAsync(cancellationToken);

        return ServiceResult<BookedTicketDto>.Success(new BookedTicketDto(
            ticket.TrainId,
            ticket.TrainCarId,
            ticket.SeatNumber,
            ticket.DepartureAt,
            ticket.QrPayload));
    }

    public async Task<ServiceResult<ReservedTicketDto>> ReserveAsync(ReserveTicketRequest request,
        CancellationToken cancellationToken = default)
    {
        var trainCar =
            await db.TrainCars.FirstOrDefaultAsync(c => c.Id == request.TrainCarId && c.TrainId == request.TrainId,
                cancellationToken);

        if (trainCar is null)
            return ServiceResult<ReservedTicketDto>.NotFound("Train car not found.");

        if (request.SeatNumber < 1 || request.SeatNumber > trainCar.SeatCapacity)
            return ServiceResult<ReservedTicketDto>.BadRequest("Seat number is out of range.");

        if (await IsSeatTakenAsync(request.TrainId, request.TrainCarId, request.SeatNumber, request.DepartureAt,
                cancellationToken))
            return ServiceResult<ReservedTicketDto>.Conflict("This seat is already booked.");

        var orderId = await payPal.CreateOrderAsync(request.Price);

        var ticket = new Ticket
        {
            FirstName = request.FirstName,
            LastName = request.LastName,
            Email = request.Email,
            TrainId = request.TrainId,
            TrainCarId = request.TrainCarId,
            SeatNumber = request.SeatNumber,
            DepartureAt = request.DepartureAt,
            QrPayload = $"{request.TrainId}/{request.TrainCarId}/{request.SeatNumber}/{request.DepartureAt:O}",
            Status = TicketStatus.Pending,
            ReservedAt = DateTime.UtcNow,
            PayPalOrderId = orderId,
            Price = request.Price,
        };

        db.Tickets.Add(ticket);
        await db.SaveChangesAsync(cancellationToken);

        return ServiceResult<ReservedTicketDto>.Success(new ReservedTicketDto(ticket.Id, orderId));
    }

    public async Task<ServiceResult<BookedTicketDto>> ConfirmAsync(Guid ticketId, string paypalOrderId,
        CancellationToken cancellationToken = default)
    {
        var ticket = await db.Tickets.FirstOrDefaultAsync(t => t.Id == ticketId, cancellationToken);

        if (ticket is null)
            return ServiceResult<BookedTicketDto>.NotFound("Ticket not found.");

        if (ticket.Status != TicketStatus.Pending)
            return ServiceResult<BookedTicketDto>.BadRequest("Ticket is not in pending state.");

        if (ticket.PayPalOrderId != paypalOrderId)
            return ServiceResult<BookedTicketDto>.BadRequest("PayPal order ID mismatch.");

        await payPal.CaptureOrderAsync(paypalOrderId);

        ticket.Status = TicketStatus.Confirmed;
        await db.SaveChangesAsync(cancellationToken);

        return ServiceResult<BookedTicketDto>.Success(new BookedTicketDto(
            ticket.TrainId,
            ticket.TrainCarId,
            ticket.SeatNumber,
            ticket.DepartureAt,
            ticket.QrPayload));
    }

    public async Task<ServiceResult> CancelAsync(Guid ticketId, CancellationToken cancellationToken = default)
    {
        var ticket = await db.Tickets.FirstOrDefaultAsync(t => t.Id == ticketId, cancellationToken);

        if (ticket is null)
            return ServiceResult.NotFound("Ticket not found.");

        if (ticket.Status != TicketStatus.Pending)
            return ServiceResult.BadRequest("Only pending tickets can be cancelled.");

        db.Tickets.Remove(ticket);
        await db.SaveChangesAsync(cancellationToken);

        return ServiceResult.Success();
    }

    public async Task<ServiceResult<IReadOnlyList<UserTicketDto>>> GetUserTicketsAsync(
        string email, CancellationToken cancellationToken = default)
    {
        var raw = await (
            from ticket in db.Tickets
            join car in db.TrainCars on ticket.TrainCarId equals car.Id
            join train in db.Trains on ticket.TrainId equals train.Id
            join schedule in db.Schedules
                on new { ticket.TrainId, ticket.DepartureAt } equals new { schedule.TrainId, schedule.DepartureAt }
            join route in db.Routes on schedule.RouteId equals route.Id
            join origin in db.Stations on route.OriginStationId equals origin.Id
            join destination in db.Stations on route.DestinationStationId equals destination.Id
            where ticket.Email == email && ticket.Status == TicketStatus.Confirmed
            orderby ticket.DepartureAt descending
            select new
            {
                ticket.Id,
                From = origin.Name,
                To = destination.Name,
                ticket.DepartureAt,
                schedule.ArrivalAt,
                TrainCode = train.Code,
                TrainType = train.Type,
                WagonNumber = car.Number,
                ticket.SeatNumber,
                route.RouteNumber,
                ticket.Price,
                ticket.QrPayload,
            }
        ).ToListAsync(cancellationToken);

        return ServiceResult<IReadOnlyList<UserTicketDto>>.Success(
            raw.Select(x => new UserTicketDto(
                x.Id,
                x.From,
                x.To,
                x.DepartureAt,
                x.ArrivalAt,
                $"{TrainTypeHelper.GetTrainTypeName(x.TrainType)} {x.TrainCode}",
                x.WagonNumber,
                x.SeatNumber,
                x.RouteNumber.ToString("D4"),
                x.Price,
                x.QrPayload
            )).ToList());
    }

    public async Task<ServiceResult<UserTicketDto>> GetUserTicketByIdAsync(
        Guid ticketId, string email, CancellationToken cancellationToken = default)
    {
        var raw = await (
            from ticket in db.Tickets
            join car in db.TrainCars on ticket.TrainCarId equals car.Id
            join train in db.Trains on ticket.TrainId equals train.Id
            join schedule in db.Schedules
                on new { ticket.TrainId, ticket.DepartureAt } equals new { schedule.TrainId, schedule.DepartureAt }
            join route in db.Routes on schedule.RouteId equals route.Id
            join origin in db.Stations on route.OriginStationId equals origin.Id
            join destination in db.Stations on route.DestinationStationId equals destination.Id
            where ticket.Id == ticketId && ticket.Email == email && ticket.Status == TicketStatus.Confirmed
            select new
            {
                ticket.Id,
                From = origin.Name,
                To = destination.Name,
                ticket.DepartureAt,
                schedule.ArrivalAt,
                TrainCode = train.Code,
                TrainType = train.Type,
                WagonNumber = car.Number,
                ticket.SeatNumber,
                route.RouteNumber,
                ticket.Price,
                ticket.QrPayload,
            }
        ).FirstOrDefaultAsync(cancellationToken);

        if (raw is null)
            return ServiceResult<UserTicketDto>.NotFound("Ticket not found.");

        return ServiceResult<UserTicketDto>.Success(new UserTicketDto(
            raw.Id,
            raw.From,
            raw.To,
            raw.DepartureAt,
            raw.ArrivalAt,
            $"{TrainTypeHelper.GetTrainTypeName(raw.TrainType)} {raw.TrainCode}",
            raw.WagonNumber,
            raw.SeatNumber,
            raw.RouteNumber.ToString("D4"),
            raw.Price,
            raw.QrPayload
        ));
    }

    private Task<bool> IsSeatTakenAsync(Guid trainId, Guid trainCarId, int seatNumber, DateTime departureAt,
        CancellationToken cancellationToken)
    {
        var expiry = DateTime.UtcNow.AddMinutes(-15);
        return db.Tickets.AnyAsync(t =>
                t.TrainId == trainId &&
                t.TrainCarId == trainCarId &&
                t.SeatNumber == seatNumber &&
                t.DepartureAt == departureAt &&
                (t.Status == TicketStatus.Confirmed || (t.Status == TicketStatus.Pending && t.ReservedAt >= expiry)),
            cancellationToken);
    }
}
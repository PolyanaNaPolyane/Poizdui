using Microsoft.EntityFrameworkCore;
using Poizdui.Application.DTOs;
using Poizdui.Application.Interfaces;
using Poizdui.Domain;
using Poizdui.Infrastructure.Interfaces;

namespace Poizdui.Application.Services;

public class RouteService(IApplicationContext db) : IRouteService
{
    public async Task<ServiceResult<IReadOnlyList<ModeratorRouteDto>>> GetAllRoutesAsync(CancellationToken cancellationToken = default)
    {
        var routes = await db.Routes
            .Include(r => r.OriginStation)
            .Include(r => r.DestinationStation)
            .Select(r => new ModeratorRouteDto(
                r.Id,
                r.OriginStationId,
                r.OriginStation.Name,
                r.OriginStation.City,
                r.DestinationStationId,
                r.DestinationStation.Name,
                r.DestinationStation.City,
                r.RouteNumber,
                0m
            ))
            .ToListAsync(cancellationToken);

        return ServiceResult<IReadOnlyList<ModeratorRouteDto>>.Success(routes);
    }

    public async Task<ServiceResult<RouteExtendedDto>> CreateRouteAsync(RouteCreateDto dto, CancellationToken cancellationToken = default)
    {
        if (dto.OriginStationId == dto.DestinationStationId)
        {
            return ServiceResult<RouteExtendedDto>.BadRequest("Станція відправлення та прибуття не можуть бути однаковими!");
        }

        var lastRouteNumber = await db.Routes.MaxAsync(r => (int?)r.RouteNumber, cancellationToken) ?? 100;

        var route = new Poizdui.Domain.Entities.Route 
        {
            OriginStationId = dto.OriginStationId,
            DestinationStationId = dto.DestinationStationId,
            RouteNumber = lastRouteNumber + 1
        };

        db.Routes.Add(route);
        await db.SaveChangesAsync(cancellationToken);

        return ServiceResult<RouteExtendedDto>.Success(new RouteExtendedDto(route.Id, route.OriginStationId, route.DestinationStationId, route.RouteNumber));
    }

    public async Task<ServiceResult<RouteExtendedDto>> UpdateRouteAsync(Guid id, RouteCreateDto dto, CancellationToken cancellationToken = default)
    {
        if (dto.OriginStationId == dto.DestinationStationId)
        {
            return ServiceResult<RouteExtendedDto>.BadRequest("Станція відправлення та прибуття не могут бути однаковими!");
        }

        var route = await db.Routes.FirstOrDefaultAsync(r => r.Id == id, cancellationToken);
        if (route == null) 
            return ServiceResult<RouteExtendedDto>.NotFound("Маршрут не знайдено.");

        route.OriginStationId = dto.OriginStationId;
        route.DestinationStationId = dto.DestinationStationId;

        await db.SaveChangesAsync(cancellationToken);
        return ServiceResult<RouteExtendedDto>.Success(new RouteExtendedDto(route.Id, route.OriginStationId, route.DestinationStationId, route.RouteNumber));
    }

    public async Task<ServiceResult> DeleteRouteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var route = await db.Routes.FirstOrDefaultAsync(r => r.Id == id, cancellationToken);
        if (route == null) 
            return ServiceResult.NotFound("Маршрут не знайдено.");

        var hasSchedules = await db.Schedules.AnyAsync(s => s.RouteId == id, cancellationToken);
        if (hasSchedules)
        {
            return ServiceResult.BadRequest("Неможливо видалити маршрут: за ним зафіксовано поїзди в розкладі рухів!");
        }

        db.Routes.Remove(route);
        await db.SaveChangesAsync(cancellationToken);

        return ServiceResult.Success();
    }
}
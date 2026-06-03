using System;

namespace Poizdui.Application.DTOs;

public record RouteCreateDto(Guid OriginStationId, Guid DestinationStationId);

public record ModeratorRouteDto(
    Guid Id, 
    Guid OriginStationId, 
    string OriginStationName, 
    string OriginCity, 
    Guid DestinationStationId, 
    string DestinationStationName, 
    string DestinationCity, 
    int RouteNumber, 
    decimal BasePrice
);

public record RouteExtendedDto(Guid Id, Guid OriginStationId, Guid DestinationStationId, int RouteNumber);
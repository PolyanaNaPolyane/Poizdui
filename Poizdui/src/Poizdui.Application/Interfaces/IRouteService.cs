using Poizdui.Application.DTOs;
using Poizdui.Domain;

namespace Poizdui.Application.Interfaces;

public interface IRouteService
{
    Task<ServiceResult<IReadOnlyList<ModeratorRouteDto>>> GetAllRoutesAsync(CancellationToken cancellationToken = default);

    Task<ServiceResult<RouteExtendedDto>> CreateRouteAsync(RouteCreateDto dto, CancellationToken cancellationToken = default);

    Task<ServiceResult<RouteExtendedDto>> UpdateRouteAsync(Guid id, RouteCreateDto dto, CancellationToken cancellationToken = default);
    
    Task<ServiceResult> DeleteRouteAsync(Guid id, CancellationToken cancellationToken = default);
}
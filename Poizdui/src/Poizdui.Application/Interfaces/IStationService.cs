using Poizdui.Application.DTOs;

namespace Poizdui.Application.Interfaces;

public interface IStationService
{
    Task<IReadOnlyList<StationDto>> GetAllAsync(string? search, CancellationToken cancellationToken = default);
}
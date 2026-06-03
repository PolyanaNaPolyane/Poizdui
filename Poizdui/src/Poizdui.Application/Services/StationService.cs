using Microsoft.EntityFrameworkCore;
using Poizdui.Application.DTOs;
using Poizdui.Application.Interfaces;
using Poizdui.Infrastructure.Interfaces;

namespace Poizdui.Application.Services;

public class StationService(IApplicationContext db) : IStationService
{
    public async Task<IReadOnlyList<StationDto>> GetAllAsync(string? search,
        CancellationToken cancellationToken = default)
    {
        var query = db.Stations.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(s => s.Name.Contains(search));
        }

        return await query
            .OrderBy(s => s.Name)
            .Select(s => new StationDto(s.Id, s.Name, s.City))
            .ToListAsync(cancellationToken);
    }
}
using Microsoft.AspNetCore.Mvc;
using Poizdui.Application.Interfaces;

namespace Poizdui.Api.Controllers;

[ApiController]
[Route("api/stations")]
public class StationsController(IStationService stationService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? search, CancellationToken cancellationToken)
    {
        var stations = await stationService.GetAllAsync(search, cancellationToken);
        return Ok(stations);
    }
}
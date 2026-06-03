using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Poizdui.Infrastructure.Interfaces;
using Poizdui.Application.Interfaces; 
using Poizdui.Application.DTOs;
using Poizdui.Domain.Constants;
using Poizdui.Domain; 

namespace Poizdui.Api.Controllers;

[ApiController]
[Route("api/moderator/routes")]
public class RoutesController(IRouteService routeService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var result = await routeService.GetAllRoutesAsync(cancellationToken);
        return Ok(result.Value);
    }

    [HttpPost]
    [Authorize(Roles = Roles.Moderator)]
    public async Task<IActionResult> Create([FromBody] RouteCreateDto dto, CancellationToken cancellationToken)
    {
        var result = await routeService.CreateRouteAsync(dto, cancellationToken);

        return result.ErrorKind switch
        {
            ServiceError.BadRequest => BadRequest(new { errors = new[] { result.ErrorMessage } }),
            _ => Created(string.Empty, result.Value)
        };
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = Roles.Moderator)]
    public async Task<IActionResult> Update(Guid id, [FromBody] RouteCreateDto dto, CancellationToken cancellationToken)
    {
        var result = await routeService.UpdateRouteAsync(id, dto, cancellationToken);

        return result.ErrorKind switch
        {
            ServiceError.NotFound => NotFound(new { errors = new[] { result.ErrorMessage } }),
            ServiceError.BadRequest => BadRequest(new { errors = new[] { result.ErrorMessage } }),
            _ => Ok(result.Value)
        };
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = Roles.Moderator)]
    [Authorize(Roles = Roles.Moderator)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var result = await routeService.DeleteRouteAsync(id, cancellationToken);

        return result.ErrorKind switch
        {
            ServiceError.NotFound => NotFound(new { errors = new[] { result.ErrorMessage } }),
            ServiceError.BadRequest => BadRequest(new { errors = new[] { result.ErrorMessage } }),
            _ => NoContent()
        };
    }
}
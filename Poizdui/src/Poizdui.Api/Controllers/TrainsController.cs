using Microsoft.AspNetCore.Mvc;
using Poizdui.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Poizdui.Domain.Constants;
using Poizdui.Infrastructure.Interfaces; 
using Poizdui.Domain;
using Poizdui.Domain.Entities;   
using Poizdui.Application.DTOs;

namespace Poizdui.Api.Controllers;

[ApiController]
[Route("api/trains")]
public class TrainsController(ITrainService trainService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Search([FromQuery] string from, [FromQuery] string to, [FromQuery] string date,
        CancellationToken cancellationToken)
    {
        var results = await trainService.SearchAsync(from, to, date, cancellationToken);
        return Ok(results);
    }

    [HttpGet("{id:guid}/wagons")]
    public async Task<IActionResult> GetWagons(Guid id, [FromQuery] string date, CancellationToken cancellationToken)
    {
        var wagons = await trainService.GetWagonsAsync(id, date, cancellationToken);
        return wagons is null ? NotFound() : Ok(wagons);
    }

    [HttpGet("popular-routes")]
    public async Task<IActionResult> GetPopularRoutes(CancellationToken cancellationToken)
    {
        var routes = await trainService.GetPopularRoutesAsync(4, cancellationToken);
        return Ok(routes);
    }

    [HttpPost]
    [Authorize(Roles = Roles.Moderator)]
    public async Task<IActionResult> Create([FromBody] TrainCreateDto dto, CancellationToken cancellationToken)
    {
        var result = await trainService.CreateTrainAsync(dto, cancellationToken);

        return result.ErrorKind switch
        {
            ServiceError.BadRequest => BadRequest(new { errors = new[] { result.ErrorMessage } }),
            _ => Created(string.Empty, result.Value) 
        };
    }

    [HttpGet("all-for-moderator")]
    [Authorize(Roles = Roles.Moderator)] 
    public async Task<IActionResult> GetAllForModerator(CancellationToken cancellationToken)
    {
        var result = await trainService.GetAllForModeratorAsync(cancellationToken);
        return Ok(result.Value);
    }

    [HttpGet("{id:guid}/carriages/count")]
    [Authorize(Roles = Roles.Moderator)]
    public async Task<IActionResult> GetCarriagesCount(Guid id, CancellationToken cancellationToken)
    {
        var result = await trainService.GetCarriagesCountAsync(id, cancellationToken);
        return Ok(result.Value);
    }

    [HttpPost("{id:guid}/carriages")]
    [Authorize(Roles = Roles.Moderator)]
    public async Task<IActionResult> CreateCarriage(Guid id, [FromBody] CarriageCreateDto dto, CancellationToken cancellationToken)
    {
        var result = await trainService.CreateCarriageAsync(id, dto, cancellationToken);

        return result.ErrorKind switch
        {
            ServiceError.NotFound => NotFound(new { errors = new[] { result.ErrorMessage } }),
            ServiceError.BadRequest => BadRequest(new { errors = new[] { result.ErrorMessage } }),
            _ => Ok(new { message = $"Вагон №{dto.Number} успішно додано з місткістю {dto.TotalSeats} місць." })
        };
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = Roles.Moderator)]
    public async Task<IActionResult> Update(Guid id, [FromBody] TrainCreateDto dto, CancellationToken cancellationToken)
    {
        var result = await trainService.UpdateTrainAsync(id, dto, cancellationToken);

        return result.ErrorKind switch
        {
            ServiceError.NotFound => NotFound(new { errors = new[] { result.ErrorMessage } }),
            ServiceError.BadRequest => BadRequest(new { errors = new[] { result.ErrorMessage } }),
            _ => Ok(result.Value)
        };
    }

    [HttpPut("/api/trains/carriages/{carriageId:guid}")]
    [Authorize(Roles = Roles.Moderator)]
    public async Task<IActionResult> UpdateCarriage(Guid carriageId, [FromBody] CarriageCreateDto dto, CancellationToken cancellationToken)
    {
        var result = await trainService.UpdateCarriageAsync(carriageId, dto, cancellationToken);

        return result.ErrorKind switch
        {
            ServiceError.NotFound => NotFound(new { errors = new[] { result.ErrorMessage } }),
            ServiceError.BadRequest => BadRequest(new { errors = new[] { result.ErrorMessage } }),
            _ => Ok(result.Value)
        };
    }

    [HttpDelete("/api/trains/carriages/{carriageId:guid}")]
    [Authorize(Roles = Roles.Moderator)]
    public async Task<IActionResult> DeleteCarriage(Guid carriageId, CancellationToken cancellationToken)
    {
        var result = await trainService.DeleteCarriageAsync(carriageId, cancellationToken);

        return result.ErrorKind switch
        {
            ServiceError.NotFound => NotFound(new { errors = new[] { result.ErrorMessage } }),
            ServiceError.BadRequest => BadRequest(new { errors = new[] { result.ErrorMessage } }),
            _ => NoContent()
        };
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = Roles.Moderator)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var result = await trainService.DeleteTrainAsync(id, cancellationToken);

        return result.ErrorKind switch
        {
            ServiceError.NotFound => NotFound(new { errors = new[] { result.ErrorMessage } }),
            ServiceError.BadRequest => BadRequest(new { errors = new[] { result.ErrorMessage } }),
            _ => NoContent()
        };
    }
}
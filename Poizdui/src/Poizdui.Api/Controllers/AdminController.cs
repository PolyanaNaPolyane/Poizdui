using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Poizdui.Domain.Constants;
using Poizdui.Application.DTOs;
using Poizdui.Application.Services;
using Poizdui.Application.Interfaces;
using Poizdui.Domain;

namespace Poizdui.Api.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize(Roles = Roles.Admin)]
public class AdminController(IAdminService adminService) : ControllerBase
{
    [HttpGet("users")]
    public async Task<IActionResult> GetAllUsers(CancellationToken cancellationToken)
    {
        var result = await adminService.GetAllUsersAsync(cancellationToken);
        return Ok(result.Value);
    }

    [HttpPost("users")]
    public async Task<IActionResult> CreateUser([FromBody] AdminUpsertUserDto dto)
    {
        var result = await adminService.CreateUserAsync(dto);

        return result.ErrorKind switch
        {
            ServiceError.BadRequest => BadRequest(new { errors = new[] { result.ErrorMessage } }),
            _ => Created(string.Empty, result.Value)
        };
    }

    [HttpPut("users/{id:guid}")]
    public async Task<IActionResult> UpdateUser(Guid id, [FromBody] AdminUpsertUserDto dto)
    {
        var result = await adminService.UpdateUserAsync(id, dto);

        return result.ErrorKind switch
        {
            ServiceError.NotFound => NotFound(new { errors = new[] { result.ErrorMessage } }),
            ServiceError.BadRequest => BadRequest(new { errors = new[] { result.ErrorMessage } }),
            _ => Ok(result.Value)
        };
    }

    [HttpDelete("users/{id:guid}")]
    public async Task<IActionResult> DeleteUser(Guid id)
    {
        var result = await adminService.DeleteUserAsync(id);

        return result.ErrorKind switch
        {
            ServiceError.NotFound => NotFound(new { errors = new[] { result.ErrorMessage } }),
            ServiceError.BadRequest => BadRequest(new { errors = new[] { result.ErrorMessage } }),
            _ => NoContent()
        };
    }

    [HttpGet("statistics")]
    public async Task<IActionResult> GetServiceStats(CancellationToken cancellationToken)
    {
        try
        {
            var result = await adminService.GetServiceStatsAsync(cancellationToken);
            return Ok(result.Value);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[ERROR] Наша статистика зламалася: {ex.Message}");
            return StatusCode(500, new { errors = new[] { $"Внутрішня помилка сервера: {ex.Message}" } });
        }
    }
}
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Poizdui.Application.DTOs;
using Poizdui.Application.Interfaces;
using Poizdui.Domain;
using Poizdui.Infrastructure.Interfaces;

namespace Poizdui.Api.Controllers;

[ApiController]
[Route("api/tickets")]
public class TicketsController(ITicketService ticketService, IGoogleWalletService googleWallet) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Book([FromBody] CreateTicketRequest request, CancellationToken cancellationToken)
    {
        var result = await ticketService.BookAsync(request, cancellationToken);

        return result.ErrorKind switch
        {
            ServiceError.NotFound => NotFound(result.ErrorMessage),
            ServiceError.BadRequest => BadRequest(result.ErrorMessage),
            ServiceError.Conflict => Conflict(result.ErrorMessage),
            _ => Created(string.Empty, result.Value),
        };
    }

    [HttpPost("reserve")]
    public async Task<IActionResult> Reserve([FromBody] ReserveTicketRequest request,
        CancellationToken cancellationToken)
    {
        var result = await ticketService.ReserveAsync(request, cancellationToken);

        return result.ErrorKind switch
        {
            ServiceError.NotFound => NotFound(result.ErrorMessage),
            ServiceError.BadRequest => BadRequest(result.ErrorMessage),
            ServiceError.Conflict => Conflict(result.ErrorMessage),
            _ => Ok(result.Value),
        };
    }

    [HttpPost("{ticketId:guid}/confirm")]
    public async Task<IActionResult> Confirm(Guid ticketId, [FromBody] ConfirmTicketRequest request,
        CancellationToken cancellationToken)
    {
        var result = await ticketService.ConfirmAsync(ticketId, request.PayPalOrderId, cancellationToken);

        return result.ErrorKind switch
        {
            ServiceError.NotFound => NotFound(result.ErrorMessage),
            ServiceError.BadRequest => BadRequest(result.ErrorMessage),
            _ => Ok(result.Value),
        };
    }

    [HttpDelete("{ticketId:guid}")]
    public async Task<IActionResult> Cancel(Guid ticketId, CancellationToken cancellationToken)
    {
        var result = await ticketService.CancelAsync(ticketId, cancellationToken);

        return result.ErrorKind switch
        {
            ServiceError.NotFound => NotFound(result.ErrorMessage),
            ServiceError.BadRequest => BadRequest(result.ErrorMessage),
            _ => NoContent(),
        };
    }

    [HttpGet("my")]
    [Authorize]
    public async Task<IActionResult> GetUserTickets(CancellationToken cancellationToken)
    {
        var email = User.FindFirst("email")?.Value
                    ?? User.FindFirst(ClaimTypes.Email)?.Value;

        if (string.IsNullOrEmpty(email))
            return Unauthorized();

        var result = await ticketService.GetUserTicketsAsync(email, cancellationToken);
        return Ok(result.Value);
    }

    [HttpPost("{ticketId:guid}/google-wallet")]
    [Authorize]
    public async Task<IActionResult> GenerateGoogleWalletUrl(Guid ticketId, CancellationToken cancellationToken)
    {
        var email = User.FindFirst("email")?.Value
                    ?? User.FindFirst(ClaimTypes.Email)?.Value;

        if (string.IsNullOrEmpty(email))
            return Unauthorized();

        var ticketResult = await ticketService.GetUserTicketByIdAsync(ticketId, email, cancellationToken);
        if (!ticketResult.IsSuccess)
        {
            return ticketResult.ErrorKind switch
            {
                ServiceError.NotFound => NotFound(ticketResult.ErrorMessage),
                _ => BadRequest(ticketResult.ErrorMessage),
            };
        }

        var walletResult = googleWallet.GenerateSaveUrl(new UserTicket(
            ticketResult.Value!.Id,
            ticketResult.Value.From,
            ticketResult.Value.To,
            ticketResult.Value.DepartureAt,
            ticketResult.Value.ArrivalAt,
            ticketResult.Value.TrainName,
            ticketResult.Value.WagonNumber,
            ticketResult.Value.SeatNumber,
            ticketResult.Value.RouteNumber,
            ticketResult.Value.Price,
            ticketResult.Value.QrPayload));

        if (!walletResult.IsSuccess)
            return BadRequest(walletResult.ErrorMessage);

        return Ok(new { url = walletResult.Value });
    }
}

public record ConfirmTicketRequest(string PayPalOrderId);
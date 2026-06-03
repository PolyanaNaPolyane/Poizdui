using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Poizdui.Domain;
using Poizdui.Domain.Constants;
using Poizdui.Application.DTOs;
using Poizdui.Application.Interfaces;
using Poizdui.Infrastructure.Interfaces;

namespace Poizdui.Api.Controllers;

[ApiController]
[Route("api/trains/{trainId:guid}/reviews")]
public class ReviewsController(IReviewService reviewService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetByTrain(Guid trainId, CancellationToken cancellationToken)
    {
        var reviews = await reviewService.GetByTrainAsync(trainId, cancellationToken);
        return Ok(reviews);
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Create(Guid trainId, [FromBody] CreateReviewRequest request,
        CancellationToken cancellationToken)
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier)
                          ?? User.FindFirstValue("sub");

        if (!Guid.TryParse(userIdClaim, out var userId))
            return Unauthorized();

        var result = await reviewService.CreateAsync(trainId, userId, request, cancellationToken);

        return result.ErrorKind switch
        {
            ServiceError.NotFound => NotFound(result.ErrorMessage),
            ServiceError.BadRequest => BadRequest(result.ErrorMessage),
            _ => Created(string.Empty, result.Value),
        };
    }

    [HttpGet("~/api/reviews/moderation")]
    [Authorize(Roles = Roles.Moderator)]
    public async Task<IActionResult> GetReviewsForModeration(
        [FromQuery] string? sortBy,       
        [FromQuery] string? routeFilter,  
        [FromQuery] int? ratingFilter,    
        CancellationToken cancellationToken)
    {
        var result = await reviewService.GetReviewsForModerationAsync(sortBy, routeFilter, ratingFilter, cancellationToken);
        return Ok(result.Value);
    }

    [HttpDelete("~/api/reviews/{id:guid}")] 
    [Authorize(Roles = Roles.Moderator)]
    public async Task<IActionResult> DeleteReview(Guid id, CancellationToken cancellationToken)
    {
        var result = await reviewService.DeleteReviewAsync(id, cancellationToken);

        return result.ErrorKind switch
        {
            ServiceError.NotFound => NotFound(new { errors = new[] { result.ErrorMessage } }),
            _ => Ok(new { message = "Відгук успішно видалено модератором." })
        };
    }

    [HttpGet("~/api/reviews/analytics/top-positive")]
    [Authorize(Roles = Roles.Moderator)]
    public async Task<IActionResult> GetTopPositiveTrains(CancellationToken cancellationToken)
    {
        var result = await reviewService.GetTopPositiveTrainsAsync(cancellationToken);
        return Ok(result.Value);
    }

    [HttpGet("~/api/reviews/analytics/top-negative")]
    [Authorize(Roles = Roles.Moderator)]
    public async Task<IActionResult> GetTopNegativeTrains(CancellationToken cancellationToken)
    {
        var result = await reviewService.GetTopNegativeTrainsAsync(cancellationToken);
        return Ok(result.Value);
    }
}
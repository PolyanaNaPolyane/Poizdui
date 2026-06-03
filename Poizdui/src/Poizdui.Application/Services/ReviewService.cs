using Microsoft.EntityFrameworkCore;
using Poizdui.Application.DTOs;
using Poizdui.Domain;
using Poizdui.Application.Interfaces;
using Poizdui.Domain.Entities;
using Poizdui.Infrastructure.Interfaces;

namespace Poizdui.Application.Services;

public class ReviewService(IApplicationContext db) : IReviewService
{
    public async Task<IReadOnlyList<ReviewDto>> GetByTrainAsync(Guid trainId,
        CancellationToken cancellationToken = default)
    {
        return await db.Reviews
            .Where(r => r.TrainId == trainId)
            .OrderByDescending(r => r.CreatedAt)
            .Select(r => new ReviewDto(
                r.Id,
                $"{r.User.FirstName} {r.User.LastName}".Trim(),
                r.Rating,
                r.Comment,
                r.CreatedAt,
                r.TrainCar.Number))
            .ToListAsync(cancellationToken);
    }

    public async Task<ServiceResult<ReviewDto>> CreateAsync(Guid trainId, Guid userId, CreateReviewRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.Rating < 1 || request.Rating > 5)
            return ServiceResult<ReviewDto>.BadRequest("Rating must be between 1 and 5.");

        var trainExists = await db.Trains.AnyAsync(t => t.Id == trainId, cancellationToken);
        
        if (!trainExists)
            return ServiceResult<ReviewDto>.NotFound("Train not found.");

        var review = new Review
        {
            TrainId = trainId,
            TrainCarId = request.TrainCarId,
            UserId = userId,
            Rating = request.Rating,
            Comment = request.Comment,
            CreatedAt = DateTime.UtcNow,
        };

        db.Reviews.Add(review);
        await db.SaveChangesAsync(cancellationToken);

        var carNumber = await db.TrainCars
            .Where(c => c.Id == request.TrainCarId)
            .Select(c => c.Number)
            .FirstOrDefaultAsync(cancellationToken);

        return ServiceResult<ReviewDto>.Success(new ReviewDto(
            review.Id,
            string.Empty,
            review.Rating,
            review.Comment,
            review.CreatedAt,
            carNumber));
    }

    public async Task<ServiceResult<IReadOnlyList<ModerationReviewDto>>> GetReviewsForModerationAsync(
        string? sortBy, string? routeFilter, int? ratingFilter, CancellationToken cancellationToken = default)
    {
        var query = db.Reviews
            .Include(r => r.User)
            .Include(r => r.Train)
            .AsQueryable();

        if (ratingFilter.HasValue)
        {
            query = query.Where(r => r.Rating == ratingFilter.Value);
        }

        if (!string.IsNullOrWhiteSpace(routeFilter))
        {
            query = query.Where(r => r.Train.Code.Contains(routeFilter));
        }

        query = sortBy switch
        {
            "date_desc" => query.OrderByDescending(r => r.CreatedAt),
            "rating_asc" => query.OrderBy(r => r.Rating),
            "rating_desc" => query.OrderByDescending(r => r.Rating),
            _ => query.OrderByDescending(r => r.CreatedAt) 
        };

        var result = await query.Select(r => new ModerationReviewDto(
            r.Id,
            r.User.Email,
            r.Train.Code,
            r.Rating,
            r.Comment,
            r.CreatedAt,
            false
        )).ToListAsync(cancellationToken);

        return ServiceResult<IReadOnlyList<ModerationReviewDto>>.Success(result);
    }

    public async Task<ServiceResult> DeleteReviewAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var review = await db.Reviews.FirstOrDefaultAsync(r => r.Id == id, cancellationToken);
        if (review == null) 
            return ServiceResult.NotFound("Відгук не знайдено.");

        db.Reviews.Remove(review); 
        await db.SaveChangesAsync(cancellationToken);

        return ServiceResult.Success();
    }

    public async Task<ServiceResult<IReadOnlyList<TrainAnalyticsDto>>> GetTopPositiveTrainsAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var rawReviews = await db.Reviews
                .Select(r => new { r.TrainId, TrainCode = r.Train.Code, r.Rating })
                .ToListAsync(cancellationToken);

            var top = rawReviews
                .GroupBy(r => new { r.TrainId, r.TrainCode })
                .Select(g => new TrainAnalyticsDto(
                    g.Key.TrainId, 
                    g.Key.TrainCode ?? "Без коду", 
                    Math.Round(g.Average(r => (double)r.Rating), 2)
                ))
                .OrderByDescending(t => t.AverageRating)
                .Take(5)
                .ToList();

            return ServiceResult<IReadOnlyList<TrainAnalyticsDto>>.Success(top);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[ERROR] TopPositive злетів: {ex.Message}");
            return ServiceResult<IReadOnlyList<TrainAnalyticsDto>>.BadRequest($"Помилка розрахунку позитивного топу: {ex.Message}");
        }
    }

    public async Task<ServiceResult<IReadOnlyList<TrainAnalyticsDto>>> GetTopNegativeTrainsAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var rawReviews = await db.Reviews
                .Select(r => new { r.TrainId, TrainCode = r.Train.Code, r.Rating })
                .ToListAsync(cancellationToken);

            var low = rawReviews
                .GroupBy(r => new { r.TrainId, r.TrainCode })
                .Select(g => new TrainAnalyticsDto(
                    g.Key.TrainId, 
                    g.Key.TrainCode ?? "Без коду", 
                    Math.Round(g.Average(r => (double)r.Rating), 2)
                ))
                .OrderBy(t => t.AverageRating)
                .Take(5)
                .ToList();

            return ServiceResult<IReadOnlyList<TrainAnalyticsDto>>.Success(low);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[ERROR] TopNegative злетів: {ex.Message}");
            return ServiceResult<IReadOnlyList<TrainAnalyticsDto>>.BadRequest($"Помилка розрахунку негативного топу: {ex.Message}");
        }
    }
}
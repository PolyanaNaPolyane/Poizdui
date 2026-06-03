namespace Poizdui.Application.DTOs;

public record ReviewDto(Guid Id, string UserName, int Rating, string Comment, DateTime CreatedAt, int TrainCarNumber);

public record CreateReviewRequest(Guid TrainCarId, int Rating, string Comment);

public record ModerationReviewDto(Guid Id, string? UserEmail, string? TrainName, int Rating, string? Comment, DateTime CreatedAt, bool IsHidden);

public record TrainAnalyticsDto(Guid TrainId, string TrainName, double AverageRating);
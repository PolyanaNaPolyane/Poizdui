using Poizdui.Application.DTOs;
using Poizdui.Domain;

namespace Poizdui.Application.Interfaces;

public interface IReviewService
{
    Task<IReadOnlyList<ReviewDto>> GetByTrainAsync(Guid trainId, CancellationToken cancellationToken = default);

    Task<ServiceResult<ReviewDto>> CreateAsync(Guid trainId, Guid userId, CreateReviewRequest request,
        CancellationToken cancellationToken = default);
    
    Task<ServiceResult<IReadOnlyList<ModerationReviewDto>>> GetReviewsForModerationAsync(
        string? sortBy, string? routeFilter, int? ratingFilter, CancellationToken cancellationToken = default);
    
    Task<ServiceResult> DeleteReviewAsync(Guid id, CancellationToken cancellationToken = default);
    
    Task<ServiceResult<IReadOnlyList<TrainAnalyticsDto>>> GetTopPositiveTrainsAsync(CancellationToken cancellationToken = default);
    
    Task<ServiceResult<IReadOnlyList<TrainAnalyticsDto>>> GetTopNegativeTrainsAsync(CancellationToken cancellationToken = default);
}
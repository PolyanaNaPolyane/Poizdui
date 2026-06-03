using Poizdui.Application.DTOs;
using Poizdui.Domain;

namespace Poizdui.Application.Interfaces;

public interface ITrainService
{
    Task<IReadOnlyList<TrainSearchResultDto>> SearchAsync(string from, string to, string date,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<WagonDto>?> GetWagonsAsync(Guid trainId, string date,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<PopularRouteDto>> GetPopularRoutesAsync(int count = 6,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<TrainExtendedDto>> CreateTrainAsync(TrainCreateDto dto, CancellationToken cancellationToken = default);
    
    Task<ServiceResult<IReadOnlyList<ModeratorTrainDto>>> GetAllForModeratorAsync(CancellationToken cancellationToken = default);
    
    Task<ServiceResult<int>> GetCarriagesCountAsync(Guid id, CancellationToken cancellationToken = default);
    
    Task<ServiceResult> CreateCarriageAsync(Guid id, CarriageCreateDto dto, CancellationToken cancellationToken = default);
    
    Task<ServiceResult<TrainExtendedDto>> UpdateTrainAsync(Guid id, TrainCreateDto dto, CancellationToken cancellationToken = default);
    
    Task<ServiceResult<CarriageExtendedDto>> UpdateCarriageAsync(Guid carriageId, CarriageCreateDto dto, CancellationToken cancellationToken = default);
    
    Task<ServiceResult> DeleteCarriageAsync(Guid carriageId, CancellationToken cancellationToken = default);
    
    Task<ServiceResult> DeleteTrainAsync(Guid id, CancellationToken cancellationToken = default);
}
using Poizdui.Application.DTOs;
using Poizdui.Domain;

namespace Poizdui.Application.Interfaces;

public interface IAdminService
{
    Task<ServiceResult<IReadOnlyList<AdminUserDto>>> GetAllUsersAsync(CancellationToken cancellationToken = default);

    Task<ServiceResult<AdminUserDto>> CreateUserAsync(AdminUpsertUserDto dto);

    Task<ServiceResult<AdminUserDto>> UpdateUserAsync(Guid id, AdminUpsertUserDto dto);

    Task<ServiceResult> DeleteUserAsync(Guid id);
    
    Task<ServiceResult<IReadOnlyList<AdminRouteStatsDto>>> GetServiceStatsAsync(CancellationToken cancellationToken = default);
}
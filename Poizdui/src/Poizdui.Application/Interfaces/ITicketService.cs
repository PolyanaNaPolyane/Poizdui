using Poizdui.Application.DTOs;
using Poizdui.Domain;

namespace Poizdui.Application.Interfaces;

public interface ITicketService
{
    Task<ServiceResult<BookedTicketDto>> BookAsync(CreateTicketRequest request,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<ReservedTicketDto>> ReserveAsync(ReserveTicketRequest request,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<BookedTicketDto>> ConfirmAsync(Guid ticketId, string paypalOrderId,
        CancellationToken cancellationToken = default);

    Task<ServiceResult> CancelAsync(Guid ticketId,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<IReadOnlyList<UserTicketDto>>> GetUserTicketsAsync(string email,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<UserTicketDto>> GetUserTicketByIdAsync(Guid ticketId, string email,
        CancellationToken cancellationToken = default);
}
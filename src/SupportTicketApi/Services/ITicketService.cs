using Microsoft.AspNetCore.Mvc;
using SupportTicketApi.Dtos;

namespace SupportTicketApi.Services;

public interface ITicketService
{
    Task<PagedResult<TicketSummaryResponse>> GetQueueAsync(
        TicketQueueRequest request, CancellationToken cancellationToken);

    Task<TicketDetailResponse> GetByIdAsync(int id, CancellationToken cancellationToken);

    Task<TicketDetailResponse> CreateAsync(
        CreateTicketRequest request, CancellationToken cancellationToken);

    Task<TicketDetailResponse> ResolveAsync(int id, CancellationToken cancellationToken);

    Task<List<int>> GetQueuePendingAsync(CancellationToken cancellationToken);

    Task<int> AssignTicketAsync(int idAgent, int idTicket, CancellationToken cancellationToken);

    Task<List<TicketCommentThread>> TicketMessageThread(int ticketId,bool internalCom, CancellationToken cancellationToken);

    Task<int> NewTicketToThread(int ticketId, NewCommentThread ticketInfo, CancellationToken cancellationToken);
}

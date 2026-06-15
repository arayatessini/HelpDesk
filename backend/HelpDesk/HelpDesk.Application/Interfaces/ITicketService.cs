using HelpDesk.Application.DTOs.Tickets;
using HelpDesk.Domain.Enums;

namespace HelpDesk.Application.Interfaces;

public interface ITicketService
{
    Task<TicketResponse> GetByIdAsync(Guid id);

    Task<List<TicketResponse>> GetAsync(TicketStatus? status, TicketPriority? priority, string? search, int page, int pageSize);

    Task<Guid> CreateAsync(CreateTicketRequest request,Guid userId);

    Task UpdateAsync(Guid id, UpdateTicketRequest request);

    Task ChangeStatusAsync(Guid id, ChangeTicketStatusRequest request);
}
using HelpDesk.Domain.Entities;
using HelpDesk.Domain.Enums;

namespace HelpDesk.Application.Interfaces
{
    public interface ITicketRepository
    {
        Task<Ticket?> GetByIdAsync(Guid id);

        Task<List<Ticket>> GetAsync(TicketStatus? status, TicketPriority? priority, string? search, int page, int pageSize);

        Task AddAsync(Ticket ticket);

        void Update(Ticket ticket);

        Task SaveChangesAsync();
    }
}

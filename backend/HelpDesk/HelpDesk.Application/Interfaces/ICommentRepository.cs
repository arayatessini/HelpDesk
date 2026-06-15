using HelpDesk.Domain.Entities;

namespace HelpDesk.Application.Interfaces
{
    public interface ICommentRepository
    {
        Task AddAsync(Comment comment);

        Task<List<Comment>> GetByTicketIdAsync(Guid ticketId);

        Task SaveChangesAsync();
    }
}

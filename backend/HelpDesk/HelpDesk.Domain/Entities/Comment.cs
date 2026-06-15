
namespace HelpDesk.Domain.Entities
{
    public class Comment
    {
        public Guid Id { get; set; }

        public Guid TicketId { get; set; }

        public string Text { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }

        public Guid CreatedBy { get; set; }

        public Ticket Ticket { get; set; } = null!;

        public User CreatedByUser { get; set; } = null!;
    }
}

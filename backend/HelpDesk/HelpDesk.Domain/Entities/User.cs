
namespace HelpDesk.Domain.Entities
{
    public class User
    {
        public Guid Id { get; set; }

        public string Email { get; set; } = string.Empty;

        public string DisplayName { get; set; } = string.Empty;

        public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();

        public ICollection<Comment> Comments { get; set; } = new List<Comment>();
    }
}

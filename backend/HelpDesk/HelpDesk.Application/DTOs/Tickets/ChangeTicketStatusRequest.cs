using HelpDesk.Domain.Enums;

namespace HelpDesk.Application.DTOs.Tickets;

public class ChangeTicketStatusRequest
{
    public TicketStatus Status { get; set; }
}
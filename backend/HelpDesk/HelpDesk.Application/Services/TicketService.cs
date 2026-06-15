using HelpDesk.Application.DTOs.Tickets;
using HelpDesk.Application.Exceptions;
using HelpDesk.Application.Interfaces;
using HelpDesk.Domain.Entities;
using HelpDesk.Domain.Enums;

namespace HelpDesk.Application.Services;

public class TicketService : ITicketService
{
    private readonly ITicketRepository _ticketRepository;

    public TicketService(ITicketRepository ticketRepository)
    {
        _ticketRepository = ticketRepository;
    }

    public async Task<TicketResponse> GetByIdAsync(Guid id)
    {
        var ticket = await _ticketRepository.GetByIdAsync(id);

        if (ticket is null)
        {
            throw new NotFoundException(
                $"Ticket {id} no encontrado.");
        }

        return new TicketResponse
        {
            Id = ticket.Id,
            Title = ticket.Title,
            Description = ticket.Description,
            Priority = ticket.Priority,
            Status = ticket.Status,
            CreatedAt = ticket.CreatedAt,
            CreatedBy = ticket.CreatedBy.ToString()
        };
    }

    public async Task<List<TicketResponse>> GetAsync(TicketStatus? status, TicketPriority? priority, string? search, int page, int pageSize)
    {
        var tickets = await _ticketRepository.GetAsync(status, priority, search, page, pageSize);

        return tickets.Select(ticket => new TicketResponse
        {
            Id = ticket.Id,
            Title = ticket.Title,
            Description = ticket.Description,
            Priority = ticket.Priority,
            Status = ticket.Status,
            CreatedAt = ticket.CreatedAt,
            CreatedBy = ticket.CreatedBy.ToString()
        }).ToList();
    }

    public async Task UpdateAsync(Guid id, UpdateTicketRequest request)
    {
        var ticket = await _ticketRepository.GetByIdAsync(id);

        if (ticket is null)
        {
            throw new NotFoundException(
                $"Ticket {id} no encontrado.");
        }

        ticket.Title = request.Title;
        ticket.Description = request.Description;
        ticket.Priority = request.Priority;
        ticket.UpdatedAt = DateTime.UtcNow;

        _ticketRepository.Update(ticket);

        await _ticketRepository.SaveChangesAsync();
    }

    public async Task<Guid> CreateAsync(CreateTicketRequest request, Guid userId)
    {
        var ticket = new Ticket
        {
            Id = Guid.NewGuid(),
            Title = request.Title,
            Description = request.Description,
            Priority = request.Priority,
            Status = TicketStatus.Open,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            CreatedBy = userId
        };

        await _ticketRepository.AddAsync(ticket);

        await _ticketRepository.SaveChangesAsync();

        return ticket.Id;
    }

    public async Task ChangeStatusAsync(Guid id, ChangeTicketStatusRequest request)
    {
        var ticket = await _ticketRepository.GetByIdAsync(id);

        if (ticket is null)
        {
            throw new NotFoundException(
                $"Ticket {id} no encontrado.");
        }

        if (!AllowedTransitions[ticket.Status].Contains(request.Status))
        {
            throw new ConflictException(
                $"No se puede cambiar de {ticket.Status} a {request.Status}");
        }

        ticket.Status = request.Status;
        ticket.UpdatedAt = DateTime.UtcNow;

        _ticketRepository.Update(ticket);

        await _ticketRepository.SaveChangesAsync();
    }

    private static readonly Dictionary<TicketStatus, List<TicketStatus>> AllowedTransitions = new()
    {
        { TicketStatus.Open, new() { TicketStatus.InProgress, TicketStatus.Closed } },
        { TicketStatus.InProgress, new() { TicketStatus.Resolved, TicketStatus.Closed } },
        { TicketStatus.Resolved, new() { TicketStatus.Closed } },
        { TicketStatus.Closed, new() }
    };
}
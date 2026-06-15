using HelpDesk.Application.DTOs.Comments;
using HelpDesk.Application.Exceptions;
using HelpDesk.Application.Interfaces;
using HelpDesk.Domain.Entities;

namespace HelpDesk.Application.Services;

public class CommentService : ICommentService
{
    private readonly ICommentRepository _commentRepository;
    private readonly ITicketRepository _ticketRepository;

    public CommentService(ICommentRepository commentRepository, ITicketRepository ticketRepository)
    {
        _commentRepository = commentRepository;
        _ticketRepository = ticketRepository;
    }

    public async Task<List<CommentResponse>> GetCommentsAsync(Guid ticketId)
    {
        var ticket = await _ticketRepository.GetByIdAsync(ticketId);

        if (ticket is null)
        {
            throw new NotFoundException(
                $"Ticket {ticketId} no encontrado.");
        }

        var comments = await _commentRepository.GetByTicketIdAsync(ticketId);

        return comments.Select(comment => new CommentResponse
        {
            Id = comment.Id,
            Text = comment.Text,
            CreatedAt = comment.CreatedAt,
            CreatedBy = comment.CreatedBy.ToString()
        }).ToList();
    }

    public async Task AddCommentAsync(Guid ticketId, CreateCommentRequest request, Guid userId)
    {
        var ticket = await _ticketRepository.GetByIdAsync(ticketId);

        if (ticket is null)
        {
            throw new NotFoundException(
                $"Ticket {ticketId} no encontrado.");
        }

        var comment = new Comment
        {
            Id = Guid.NewGuid(),
            TicketId = ticketId,
            Text = request.Text,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = userId
        };

        await _commentRepository.AddAsync(comment);

        await _commentRepository.SaveChangesAsync();
    }
}
using HelpDesk.Application.DTOs.Comments;

namespace HelpDesk.Application.Interfaces;

public interface ICommentService
{
    Task AddCommentAsync(Guid ticketId, CreateCommentRequest request, Guid userId);

    Task<List<CommentResponse>> GetCommentsAsync(Guid ticketId);
}
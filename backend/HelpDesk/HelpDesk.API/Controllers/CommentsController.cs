using HelpDesk.API.Interfaces;
using HelpDesk.Application.DTOs.Comments;
using HelpDesk.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HelpDesk.Api.Controllers;

[ApiController]
[Route("api/tickets/{ticketId:guid}/comments")]
public class CommentsController : ControllerBase
{
    private readonly ICommentService _commentService;
    private readonly ILogger<CommentsController> _logger;
    private readonly IUserContextService _userContextService;

    public CommentsController(ICommentService commentService, ILogger<CommentsController> logger, IUserContextService userContextService)
    {
        _commentService = commentService;
        _logger = logger;
        _userContextService = userContextService;
    }

    /// <summary>
    /// Obtiene comentarios por id de ticket.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Get(Guid ticketId)
    {
        var result = await _commentService.GetCommentsAsync(ticketId);

        return Ok(result);
    }


    /// <summary>
    /// Crear comentario en ticket.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create(Guid ticketId, CreateCommentRequest request)
    {
        _logger.LogInformation("Agregando comentario a ticket {TicketId}", ticketId);

        var userId = _userContextService.GetCurrentUserId();

        await _commentService.AddCommentAsync(ticketId, request, userId);

        return NoContent();
    }
}
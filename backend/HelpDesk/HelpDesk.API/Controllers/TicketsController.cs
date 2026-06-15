using HelpDesk.API.Interfaces;
using HelpDesk.Application.DTOs.Tickets;
using HelpDesk.Application.Interfaces;
using HelpDesk.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace HelpDesk.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TicketsController : ControllerBase
{
    private readonly ITicketService _ticketService;
    private readonly ILogger<TicketsController> _logger;
    private readonly IUserContextService _userContextService;

    public TicketsController(ITicketService ticketService, ILogger<TicketsController> logger, IUserContextService userContextService)
    {
        _ticketService = ticketService;
        _logger = logger;
        _userContextService = userContextService;
    }

    /// <summary>
    /// Obtiene listado tickets con filtros
    /// </summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Get([FromQuery] TicketStatus? status, [FromQuery] TicketPriority? priority, [FromQuery] string? q, 
                                        [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        var result = await _ticketService.GetAsync(status, priority, q, page, pageSize);
        return Ok(result);
    }

    /// <summary>
    /// Obtiene un ticket por id.
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await _ticketService.GetByIdAsync(id);
        return Ok(result);
    }

    /// <summary>
    /// Creación de ticket.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create(CreateTicketRequest request)
    {
        _logger.LogInformation("Creando ticket");

        var userId = _userContextService.GetCurrentUserId();
        var id = await _ticketService.CreateAsync(request, userId);

        _logger.LogInformation("Ticket {TicketId} creado", id);

        return CreatedAtAction( nameof(GetById), new { id }, null);
    }

    /// <summary>
    /// Modificar ticket por id.
    /// </summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, UpdateTicketRequest request)
    {
        await _ticketService.UpdateAsync(id, request);
        return NoContent();
    }

    /// <summary>
    /// Modificar estado de ticket por id.
    /// </summary>
    [HttpPatch("{id:guid}/status")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> ChangeStatus(Guid id, ChangeTicketStatusRequest request)
    {
        await _ticketService.ChangeStatusAsync(id, request);
        _logger.LogInformation("Cambio de estado ticket {TicketId}", id);

        return NoContent();
    }
}
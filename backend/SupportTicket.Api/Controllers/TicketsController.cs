using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SupportTicket.Api.Data;
using SupportTicket.Api.DTOs;
using SupportTicket.Api.Models;
using SupportTicket.Api.Services;

namespace SupportTicket.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TicketsController : ControllerBase
{
    private readonly ITicketService _ticketService;

    public TicketsController(ITicketService ticketService)
    {
        _ticketService = ticketService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<TicketDto>>> GetTickets(
        [FromQuery] string? keyword,
        [FromQuery] TicketStatus? status,
        CancellationToken cancellationToken)
    {
        var tickets = await _ticketService.GetTicketsAsync(keyword, status, cancellationToken);
        return Ok(tickets);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TicketDto>> GetTicket(int id, CancellationToken cancellationToken)
    {
        var ticket = await _ticketService.GetTicketByIdAsync(id, cancellationToken);
        return ticket is null ? NotFound(new ErrorResponse($"Ticket {id} not found.")) : Ok(ticket);
    }

    [HttpPost]
    public async Task<ActionResult<TicketDto>> CreateTicket(
        [FromBody] CreateTicketRequest request,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        try
        {
            var ticket = await _ticketService.CreateTicketAsync(request, cancellationToken);
            return CreatedAtAction(nameof(GetTicket), new { id = ticket.Id }, ticket);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new ErrorResponse(ex.Message));
        }
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<TicketDto>> UpdateTicket(
        int id,
        [FromBody] UpdateTicketRequest request,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        try
        {
            var ticket = await _ticketService.UpdateTicketAsync(id, request, cancellationToken);
            return ticket is null ? NotFound(new ErrorResponse($"Ticket {id} not found.")) : Ok(ticket);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new ErrorResponse(ex.Message));
        }
    }

    [HttpPatch("{id:int}/status")]
    public async Task<ActionResult<TicketDto>> UpdateTicketStatus(
        int id,
        [FromBody] UpdateTicketStatusRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var ticket = await _ticketService.UpdateTicketStatusAsync(id, request.Status, cancellationToken);
            return ticket is null ? NotFound(new ErrorResponse($"Ticket {id} not found.")) : Ok(ticket);
        }
        catch (InvalidStatusTransitionException ex)
        {
            return BadRequest(new ErrorResponse(ex.Message));
        }
    }
}

[ApiController]
[Route("api/[controller]")]
public class CommentsController : ControllerBase
{
    private readonly ICommentService _commentService;

    public CommentsController(ICommentService commentService)
    {
        _commentService = commentService;
    }

    [HttpGet("ticket/{ticketId:int}")]
    public async Task<ActionResult<IReadOnlyList<CommentDto>>> GetCommentsByTicket(
        int ticketId,
        CancellationToken cancellationToken)
    {
        var comments = await _commentService.GetCommentsByTicketIdAsync(ticketId, cancellationToken);
        return Ok(comments);
    }

    [HttpPost("ticket/{ticketId:int}")]
    public async Task<ActionResult<CommentDto>> AddComment(
        int ticketId,
        [FromBody] CreateCommentRequest request,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        try
        {
            var comment = await _commentService.AddCommentAsync(ticketId, request, cancellationToken);
            return comment is null
                ? NotFound(new ErrorResponse($"Ticket {ticketId} not found."))
                : CreatedAtAction(nameof(GetCommentsByTicket), new { ticketId }, comment);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new ErrorResponse(ex.Message));
        }
    }
}

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly AppDbContext _context;

    public UsersController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<UserDto>>> GetUsers(CancellationToken cancellationToken)
    {
        var users = await _context.Users
            .OrderBy(u => u.Name)
            .Select(u => new UserDto(u.Id, u.Name, u.Email, u.Role.ToString()))
            .ToListAsync(cancellationToken);

        return Ok(users);
    }
}

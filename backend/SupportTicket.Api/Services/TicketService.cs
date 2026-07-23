using Microsoft.EntityFrameworkCore;
using SupportTicket.Api.Data;
using SupportTicket.Api.DTOs;
using SupportTicket.Api.Models;

namespace SupportTicket.Api.Services;

public interface ITicketService
{
    Task<IReadOnlyList<TicketDto>> GetTicketsAsync(string? keyword, TicketStatus? status, CancellationToken cancellationToken = default);
    Task<TicketDto?> GetTicketByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<TicketDto> CreateTicketAsync(CreateTicketRequest request, CancellationToken cancellationToken = default);
    Task<TicketDto?> UpdateTicketAsync(int id, UpdateTicketRequest request, CancellationToken cancellationToken = default);
    Task<TicketDto?> UpdateTicketStatusAsync(int id, TicketStatus newStatus, CancellationToken cancellationToken = default);
}

public class TicketService : ITicketService
{
    private readonly AppDbContext _context;

    public TicketService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<TicketDto>> GetTicketsAsync(
        string? keyword,
        TicketStatus? status,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Tickets
            .Include(t => t.AssignedTo)
            .Include(t => t.CreatedBy)
            .AsQueryable();

        if (status.HasValue)
        {
            query = query.Where(t => t.Status == status.Value);
        }

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var term = keyword.Trim().ToLower();
            query = query.Where(t =>
                t.Title.ToLower().Contains(term) ||
                t.Description.ToLower().Contains(term));
        }

        var tickets = await query
            .OrderByDescending(t => t.UpdatedAt)
            .ToListAsync(cancellationToken);

        return tickets.Select(MapToDto).ToList();
    }

    public async Task<TicketDto?> GetTicketByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var ticket = await _context.Tickets
            .Include(t => t.AssignedTo)
            .Include(t => t.CreatedBy)
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

        return ticket is null ? null : MapToDto(ticket);
    }

    public async Task<TicketDto> CreateTicketAsync(CreateTicketRequest request, CancellationToken cancellationToken = default)
    {
        await EnsureUserExistsAsync(request.CreatedById, cancellationToken);

        if (request.AssignedToId.HasValue)
        {
            await EnsureUserExistsAsync(request.AssignedToId.Value, cancellationToken);
        }

        var now = DateTime.UtcNow;
        var ticket = new Ticket
        {
            Title = request.Title.Trim(),
            Description = request.Description.Trim(),
            Priority = request.Priority,
            Status = TicketStatus.Open,
            AssignedToId = request.AssignedToId,
            CreatedById = request.CreatedById,
            CreatedAt = now,
            UpdatedAt = now
        };

        _context.Tickets.Add(ticket);
        await _context.SaveChangesAsync(cancellationToken);

        await _context.Entry(ticket).Reference(t => t.CreatedBy).LoadAsync(cancellationToken);
        if (ticket.AssignedToId.HasValue)
        {
            await _context.Entry(ticket).Reference(t => t.AssignedTo).LoadAsync(cancellationToken);
        }

        return MapToDto(ticket);
    }

    public async Task<TicketDto?> UpdateTicketAsync(int id, UpdateTicketRequest request, CancellationToken cancellationToken = default)
    {
        var ticket = await _context.Tickets
            .Include(t => t.AssignedTo)
            .Include(t => t.CreatedBy)
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

        if (ticket is null)
        {
            return null;
        }

        if (!string.IsNullOrWhiteSpace(request.Title))
        {
            ticket.Title = request.Title.Trim();
        }

        if (!string.IsNullOrWhiteSpace(request.Description))
        {
            ticket.Description = request.Description.Trim();
        }

        if (request.Priority.HasValue)
        {
            ticket.Priority = request.Priority.Value;
        }

        if (request.AssignedToId.HasValue)
        {
            await EnsureUserExistsAsync(request.AssignedToId.Value, cancellationToken);
            ticket.AssignedToId = request.AssignedToId;
        }

        ticket.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync(cancellationToken);

        await _context.Entry(ticket).Reference(t => t.AssignedTo).LoadAsync(cancellationToken);

        return MapToDto(ticket);
    }

    public async Task<TicketDto?> UpdateTicketStatusAsync(int id, TicketStatus newStatus, CancellationToken cancellationToken = default)
    {
        var ticket = await _context.Tickets
            .Include(t => t.AssignedTo)
            .Include(t => t.CreatedBy)
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

        if (ticket is null)
        {
            return null;
        }

        TicketStateMachine.ValidateTransition(ticket.Status, newStatus);

        ticket.Status = newStatus;
        ticket.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync(cancellationToken);

        return MapToDto(ticket);
    }

    private async Task EnsureUserExistsAsync(int userId, CancellationToken cancellationToken)
    {
        var exists = await _context.Users.AnyAsync(u => u.Id == userId, cancellationToken);
        if (!exists)
        {
            throw new ArgumentException($"User with id {userId} does not exist.");
        }
    }

    private static TicketDto MapToDto(Ticket ticket) => new(
        ticket.Id,
        ticket.Title,
        ticket.Description,
        ticket.Priority.ToString(),
        ticket.Status.ToString(),
        ticket.AssignedToId,
        ticket.AssignedTo?.Name,
        ticket.CreatedById,
        ticket.CreatedBy.Name,
        ticket.CreatedAt,
        ticket.UpdatedAt);
}

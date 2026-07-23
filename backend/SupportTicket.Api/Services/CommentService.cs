using Microsoft.EntityFrameworkCore;
using SupportTicket.Api.Data;
using SupportTicket.Api.DTOs;
using SupportTicket.Api.Models;

namespace SupportTicket.Api.Services;

public interface ICommentService
{
    Task<IReadOnlyList<CommentDto>> GetCommentsByTicketIdAsync(int ticketId, CancellationToken cancellationToken = default);
    Task<CommentDto?> AddCommentAsync(int ticketId, CreateCommentRequest request, CancellationToken cancellationToken = default);
}

public class CommentService : ICommentService
{
    private readonly AppDbContext _context;

    public CommentService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<CommentDto>> GetCommentsByTicketIdAsync(
        int ticketId,
        CancellationToken cancellationToken = default)
    {
        var ticketExists = await _context.Tickets.AnyAsync(t => t.Id == ticketId, cancellationToken);
        if (!ticketExists)
        {
            return Array.Empty<CommentDto>();
        }

        var comments = await _context.Comments
            .Include(c => c.CreatedBy)
            .Where(c => c.TicketId == ticketId)
            .OrderBy(c => c.CreatedAt)
            .ToListAsync(cancellationToken);

        return comments.Select(MapToDto).ToList();
    }

    public async Task<CommentDto?> AddCommentAsync(
        int ticketId,
        CreateCommentRequest request,
        CancellationToken cancellationToken = default)
    {
        var ticketExists = await _context.Tickets.AnyAsync(t => t.Id == ticketId, cancellationToken);
        if (!ticketExists)
        {
            return null;
        }

        var userExists = await _context.Users.AnyAsync(u => u.Id == request.CreatedById, cancellationToken);
        if (!userExists)
        {
            throw new ArgumentException($"User with id {request.CreatedById} does not exist.");
        }

        var comment = new Comment
        {
            TicketId = ticketId,
            Message = request.Message.Trim(),
            CreatedById = request.CreatedById,
            CreatedAt = DateTime.UtcNow
        };

        _context.Comments.Add(comment);
        await _context.SaveChangesAsync(cancellationToken);

        await _context.Entry(comment).Reference(c => c.CreatedBy).LoadAsync(cancellationToken);

        return MapToDto(comment);
    }

    private static CommentDto MapToDto(Comment comment) => new(
        comment.Id,
        comment.TicketId,
        comment.Message,
        comment.CreatedById,
        comment.CreatedBy.Name,
        comment.CreatedAt);
}

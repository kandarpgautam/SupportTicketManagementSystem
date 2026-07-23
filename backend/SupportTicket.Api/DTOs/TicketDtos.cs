using System.ComponentModel.DataAnnotations;
using SupportTicket.Api.Models;

namespace SupportTicket.Api.DTOs;

public record UserDto(int Id, string Name, string Email, string Role);

public record CreateTicketRequest(
    [Required][MaxLength(200)] string Title,
    [Required][MaxLength(4000)] string Description,
    TicketPriority Priority,
    int CreatedById,
    int? AssignedToId);

public record UpdateTicketRequest(
    [MaxLength(200)] string? Title,
    [MaxLength(4000)] string? Description,
    TicketPriority? Priority,
    int? AssignedToId);

public record UpdateTicketStatusRequest(TicketStatus Status);

public record TicketDto(
    int Id,
    string Title,
    string Description,
    string Priority,
    string Status,
    int? AssignedToId,
    string? AssignedToName,
    int CreatedById,
    string CreatedByName,
    DateTime CreatedAt,
    DateTime UpdatedAt);

public record CreateCommentRequest(
    [Required][MaxLength(2000)] string Message,
    int CreatedById);

public record CommentDto(
    int Id,
    int TicketId,
    string Message,
    int CreatedById,
    string CreatedByName,
    DateTime CreatedAt);

public record ErrorResponse(string Message);

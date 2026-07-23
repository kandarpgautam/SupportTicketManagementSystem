using SupportTicket.Api.Models;

namespace SupportTicket.Api.Services;

public class InvalidStatusTransitionException : Exception
{
    public InvalidStatusTransitionException(TicketStatus from, TicketStatus to)
        : base($"Invalid status transition from '{from}' to '{to}'.")
    {
        From = from;
        To = to;
    }

    public TicketStatus From { get; }
    public TicketStatus To { get; }
}

public static class TicketStateMachine
{
    private static readonly Dictionary<TicketStatus, HashSet<TicketStatus>> AllowedTransitions = new()
    {
        [TicketStatus.Open] = new HashSet<TicketStatus> { TicketStatus.InProgress, TicketStatus.Cancelled },
        [TicketStatus.InProgress] = new HashSet<TicketStatus> { TicketStatus.Resolved, TicketStatus.Cancelled },
        [TicketStatus.Resolved] = new HashSet<TicketStatus> { TicketStatus.Closed },
        [TicketStatus.Closed] = new HashSet<TicketStatus>(),
        [TicketStatus.Cancelled] = new HashSet<TicketStatus>()
    };

    public static bool CanTransition(TicketStatus from, TicketStatus to) =>
        AllowedTransitions.TryGetValue(from, out var targets) && targets.Contains(to);

    public static void ValidateTransition(TicketStatus from, TicketStatus to)
    {
        if (!CanTransition(from, to))
        {
            throw new InvalidStatusTransitionException(from, to);
        }
    }
}

namespace SupportTicket.Api.Models;

public enum UserRole
{
    Admin,
    Agent,
    Customer
}

public enum TicketPriority
{
    Low,
    Medium,
    High,
    Critical
}

public enum TicketStatus
{
    Open,
    InProgress,
    Resolved,
    Closed,
    Cancelled
}

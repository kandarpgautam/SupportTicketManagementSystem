using SupportTicket.Api.Models;

namespace SupportTicket.Api.Data;

public static class SeedData
{
    public static void Initialize(AppDbContext context)
    {
        if (context.Users.Any())
        {
            return;
        }

        var users = new[]
        {
            new User { Id = 1, Name = "Alice Admin", Email = "alice@example.com", Role = UserRole.Admin },
            new User { Id = 2, Name = "Bob Agent", Email = "bob@example.com", Role = UserRole.Agent },
            new User { Id = 3, Name = "Carol Customer", Email = "carol@example.com", Role = UserRole.Customer }
        };

        context.Users.AddRange(users);
        context.SaveChanges();
    }
}

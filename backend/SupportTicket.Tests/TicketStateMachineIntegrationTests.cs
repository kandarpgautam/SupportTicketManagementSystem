using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SupportTicket.Api.Data;
using SupportTicket.Api.DTOs;
using SupportTicket.Api.Models;

namespace SupportTicket.Tests;

public class TicketStateMachineIntegrationTests : IClassFixture<SupportTicketWebApplicationFactory>, IDisposable
{
    private readonly SupportTicketWebApplicationFactory _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() }
    };

    public TicketStateMachineIntegrationTests(SupportTicketWebApplicationFactory factory)
    {
        _factory = factory;
        _client = _factory.CreateClient();
    }

    [Theory]
    [InlineData(TicketStatus.Open, TicketStatus.InProgress)]
    [InlineData(TicketStatus.InProgress, TicketStatus.Resolved)]
    [InlineData(TicketStatus.Resolved, TicketStatus.Closed)]
    [InlineData(TicketStatus.Open, TicketStatus.Cancelled)]
    [InlineData(TicketStatus.InProgress, TicketStatus.Cancelled)]
    public async Task ValidStatusTransition_Succeeds(TicketStatus from, TicketStatus to)
    {
        var ticket = await CreateTicketAsync();
        await SetTicketStatusDirectlyAsync(ticket.Id, from);

        var response = await _client.PatchAsJsonAsync(
            $"/api/tickets/{ticket.Id}/status",
            new UpdateTicketStatusRequest(to));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var updated = await response.Content.ReadFromJsonAsync<TicketDto>(JsonOptions);
        Assert.NotNull(updated);
        Assert.Equal(to.ToString(), updated.Status);
    }

    [Theory]
    [InlineData(TicketStatus.Open, TicketStatus.Resolved)]
    [InlineData(TicketStatus.Open, TicketStatus.Closed)]
    [InlineData(TicketStatus.InProgress, TicketStatus.Open)]
    [InlineData(TicketStatus.InProgress, TicketStatus.Closed)]
    [InlineData(TicketStatus.Resolved, TicketStatus.Open)]
    [InlineData(TicketStatus.Resolved, TicketStatus.InProgress)]
    [InlineData(TicketStatus.Resolved, TicketStatus.Cancelled)]
    [InlineData(TicketStatus.Closed, TicketStatus.Open)]
    [InlineData(TicketStatus.Closed, TicketStatus.InProgress)]
    [InlineData(TicketStatus.Cancelled, TicketStatus.Open)]
    [InlineData(TicketStatus.Cancelled, TicketStatus.InProgress)]
    public async Task InvalidStatusTransition_ReturnsBadRequest(TicketStatus from, TicketStatus to)
    {
        var ticket = await CreateTicketAsync();
        await SetTicketStatusDirectlyAsync(ticket.Id, from);

        var response = await _client.PatchAsJsonAsync(
            $"/api/tickets/{ticket.Id}/status",
            new UpdateTicketStatusRequest(to));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var error = await response.Content.ReadFromJsonAsync<ErrorResponse>(JsonOptions);
        Assert.NotNull(error);
        Assert.Contains("Invalid status transition", error.Message);
    }

    [Fact]
    public async Task CreateTicket_WithInvalidUser_ReturnsBadRequest()
    {
        var request = new CreateTicketRequest(
            "Invalid user ticket",
            "Should fail validation",
            TicketPriority.Low,
            CreatedById: 999,
            AssignedToId: null);

        var response = await _client.PostAsJsonAsync("/api/tickets", request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task SearchAndFilter_ReturnsMatchingTickets()
    {
        await CreateTicketAsync("Login issue", "User cannot login");
        await CreateTicketAsync("Billing question", "Invoice mismatch");

        var response = await _client.GetAsync("/api/tickets?keyword=login&status=Open");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var tickets = await response.Content.ReadFromJsonAsync<List<TicketDto>>(JsonOptions);
        Assert.NotNull(tickets);
        Assert.Single(tickets);
        Assert.Contains("Login", tickets[0].Title);
    }

    private async Task<TicketDto> CreateTicketAsync(
        string title = "Test ticket",
        string description = "Test description")
    {
        var request = new CreateTicketRequest(
            title,
            description,
            TicketPriority.Medium,
            CreatedById: 1,
            AssignedToId: 2);

        var response = await _client.PostAsJsonAsync("/api/tickets", request);
        response.EnsureSuccessStatusCode();

        var ticket = await response.Content.ReadFromJsonAsync<TicketDto>(JsonOptions);
        return ticket!;
    }

    private async Task SetTicketStatusDirectlyAsync(int ticketId, TicketStatus status)
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var ticket = await db.Tickets.FindAsync(ticketId);
        Assert.NotNull(ticket);
        ticket.Status = status;
        ticket.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
    }

    public void Dispose()
    {
        _client.Dispose();
    }
}

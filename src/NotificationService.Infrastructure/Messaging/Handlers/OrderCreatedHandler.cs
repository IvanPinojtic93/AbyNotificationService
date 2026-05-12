using Microsoft.Extensions.Logging;
using NotificationService.Application.Common;
using NotificationService.Application.Common.CQRS;
using NotificationService.Application.Features.Notifications.Commands.NotifyOrderCreated;
using NotificationService.Domain.Events;
using System.Text.Json;

namespace NotificationService.Infrastructure.Messaging.Handlers;

public sealed class OrderCreatedHandler(
    ICommandHandler<NotifyOrderCreatedCommand, Result> commandHandler,
    ILogger<OrderCreatedHandler> logger) : IMessageHandler
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public static string RoutingKey => "order.created";

    public async Task HandleAsync(string body, CancellationToken cancellationToken)
    {
        OrderCreatedEvent? evt;
        try { evt = JsonSerializer.Deserialize<OrderCreatedEvent>(body, JsonOptions); }
        catch (JsonException ex) { logger.LogWarning(ex, "Could not deserialize order.created event."); return; }
        if (evt is null) { logger.LogWarning("Could not deserialize order.created event."); return; }
        await commandHandler.HandleAsync(new NotifyOrderCreatedCommand(evt), cancellationToken);
    }
}

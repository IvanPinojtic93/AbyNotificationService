using Microsoft.Extensions.Logging;
using NotificationService.Application.Common;
using NotificationService.Application.Common.CQRS;
using NotificationService.Application.Features.Notifications.Commands.NotifyUserRegistered;
using NotificationService.Domain.Events;
using System.Text.Json;

namespace NotificationService.Infrastructure.Messaging.Handlers;

public sealed class UserRegisteredHandler(
    ICommandHandler<NotifyUserRegisteredCommand, Result> commandHandler,
    ILogger<UserRegisteredHandler> logger) : IMessageHandler
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public static string RoutingKey => "user.registered";

    public async Task HandleAsync(string body, CancellationToken cancellationToken)
    {
        UserRegisteredEvent? evt;
        try { evt = JsonSerializer.Deserialize<UserRegisteredEvent>(body, JsonOptions); }
        catch (JsonException ex) { logger.LogWarning(ex, "Could not deserialize user.registered event."); return; }
        if (evt is null) { logger.LogWarning("Could not deserialize user.registered event."); return; }
        await commandHandler.HandleAsync(new NotifyUserRegisteredCommand(evt), cancellationToken);
    }
}

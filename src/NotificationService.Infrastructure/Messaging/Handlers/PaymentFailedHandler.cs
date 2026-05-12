using Microsoft.Extensions.Logging;
using NotificationService.Application.Common;
using NotificationService.Application.Common.CQRS;
using NotificationService.Application.Features.Notifications.Commands.NotifyPaymentResult;
using NotificationService.Domain.Events;
using System.Text.Json;

namespace NotificationService.Infrastructure.Messaging.Handlers;

public sealed class PaymentFailedHandler(
    ICommandHandler<NotifyPaymentResultCommand, Result> commandHandler,
    ILogger<PaymentFailedHandler> logger) : IMessageHandler
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public static string RoutingKey => "payment.failed";

    public async Task HandleAsync(string body, CancellationToken cancellationToken)
    {
        PaymentRawEvent? raw;
        try { raw = JsonSerializer.Deserialize<PaymentRawEvent>(body, JsonOptions); }
        catch (JsonException ex) { logger.LogWarning(ex, "Could not deserialize payment.failed event."); return; }
        if (raw is null) { logger.LogWarning("Could not deserialize payment.failed event."); return; }
        await commandHandler.HandleAsync(new NotifyPaymentResultCommand(new PaymentResultEvent(raw.OrderId, false)), cancellationToken);
    }
}

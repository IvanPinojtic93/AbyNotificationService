using Microsoft.Extensions.Logging;
using NotificationService.Application.Common;
using NotificationService.Application.Common.CQRS;
using NotificationService.Domain.Events;

namespace NotificationService.Application.Features.Notifications.Commands.NotifyPaymentResult;

public record NotifyPaymentResultCommand(PaymentResultEvent Event);

public sealed class NotifyPaymentResultCommandHandler(
    ILogger<NotifyPaymentResultCommandHandler> logger)
    : ICommandHandler<NotifyPaymentResultCommand, Result>
{
    public Task<Result> HandleAsync(NotifyPaymentResultCommand command, CancellationToken cancellationToken = default)
    {
        var evt = command.Event;

        if (string.IsNullOrWhiteSpace(evt.OrderId))
        {
            logger.LogWarning("Payment result event has no orderId; skipping.");
            return Task.FromResult(Result.Fail("Missing OrderId."));
        }

        if (evt.Success)
            logger.LogInformation(
                "[NOTIFY] Payment succeeded for order {OrderId} — dispatch confirmation sent.", evt.OrderId);
        else
            logger.LogInformation(
                "[NOTIFY] Payment failed for order {OrderId} — failure notification sent.", evt.OrderId);

        return Task.FromResult(Result.Ok());
    }
}

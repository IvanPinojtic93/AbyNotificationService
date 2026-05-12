using Microsoft.Extensions.Logging;
using NotificationService.Application.Common;
using NotificationService.Application.Common.CQRS;
using NotificationService.Domain.Events;

namespace NotificationService.Application.Features.Notifications.Commands.NotifyOrderCreated;

public record NotifyOrderCreatedCommand(OrderCreatedEvent Event);

public sealed class NotifyOrderCreatedCommandHandler(
    ILogger<NotifyOrderCreatedCommandHandler> logger)
    : ICommandHandler<NotifyOrderCreatedCommand, Result>
{
    public Task<Result> HandleAsync(NotifyOrderCreatedCommand command, CancellationToken cancellationToken = default)
    {
        var evt = command.Event;

        if (string.IsNullOrWhiteSpace(evt.Email))
        {
            logger.LogWarning("order.created event has no email address; skipping.");
            return Task.FromResult(Result.Fail("Missing email address."));
        }

        logger.LogInformation(
            "[NOTIFY] Order confirmation → {Email} | OrderId: {OrderId} | Total: {Total:C}",
            evt.Email, evt.OrderId, evt.Total);

        return Task.FromResult(Result.Ok());
    }
}

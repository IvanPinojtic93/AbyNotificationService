using Microsoft.Extensions.Logging;
using NotificationService.Application.Common;
using NotificationService.Application.Common.CQRS;
using NotificationService.Domain.Events;

namespace NotificationService.Application.Features.Notifications.Commands.NotifyUserRegistered;

public record NotifyUserRegisteredCommand(UserRegisteredEvent Event);

public sealed class NotifyUserRegisteredCommandHandler(
    ILogger<NotifyUserRegisteredCommandHandler> logger)
    : ICommandHandler<NotifyUserRegisteredCommand, Result>
{
    public Task<Result> HandleAsync(NotifyUserRegisteredCommand command, CancellationToken cancellationToken = default)
    {
        var evt = command.Event;

        if (string.IsNullOrWhiteSpace(evt.Email))
        {
            logger.LogWarning("user.registered event has no email address; skipping.");
            return Task.FromResult(Result.Fail("Missing email address."));
        }

        logger.LogInformation(
            "[NOTIFY] Welcome email → {Email} (username: {Username})",
            evt.Email, evt.Username);

        return Task.FromResult(Result.Ok());
    }
}

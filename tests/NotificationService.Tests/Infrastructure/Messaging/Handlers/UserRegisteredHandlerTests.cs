using Microsoft.Extensions.Logging;
using NotificationService.Application.Common;
using NotificationService.Application.Common.CQRS;
using NotificationService.Application.Features.Notifications.Commands.NotifyUserRegistered;
using NotificationService.Domain.Events;
using NotificationService.Infrastructure.Messaging.Handlers;
using System.Text.Json;

namespace NotificationService.Tests.Infrastructure.Messaging.Handlers;

public class UserRegisteredHandlerTests
{
    private readonly ICommandHandler<NotifyUserRegisteredCommand, Result> _commandHandler;
    private readonly UserRegisteredHandler _handler;

    public UserRegisteredHandlerTests()
    {
        _commandHandler = Substitute.For<ICommandHandler<NotifyUserRegisteredCommand, Result>>();
        var logger = Substitute.For<ILogger<UserRegisteredHandler>>();
        _handler = new UserRegisteredHandler(_commandHandler, logger);
    }

    [Fact]
    public void RoutingKey_HasExpectedValue()
    {
        UserRegisteredHandler.RoutingKey.Should().Be("user.registered");
    }

    [Fact]
    public async Task HandleAsync_ValidBody_CallsCommandHandler()
    {
        var body = JsonSerializer.Serialize(new UserRegisteredEvent("john", "john@test.com"));

        await _handler.HandleAsync(body, CancellationToken.None);

        await _commandHandler.Received(1)
            .HandleAsync(Arg.Any<NotifyUserRegisteredCommand>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HandleAsync_InvalidBody_DoesNotCallCommandHandler()
    {
        await _handler.HandleAsync("not-json", CancellationToken.None);

        await _commandHandler.DidNotReceive()
            .HandleAsync(Arg.Any<NotifyUserRegisteredCommand>(), Arg.Any<CancellationToken>());
    }
}

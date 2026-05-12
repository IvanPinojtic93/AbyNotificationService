using Microsoft.Extensions.Logging;
using NotificationService.Application.Common;
using NotificationService.Application.Common.CQRS;
using NotificationService.Application.Features.Notifications.Commands.NotifyOrderCreated;
using NotificationService.Domain.Events;
using NotificationService.Infrastructure.Messaging.Handlers;
using System.Text.Json;

namespace NotificationService.Tests.Infrastructure.Messaging.Handlers;

public class NotificationOrderCreatedHandlerTests
{
    private readonly ICommandHandler<NotifyOrderCreatedCommand, Result> _commandHandler;
    private readonly OrderCreatedHandler _handler;

    public NotificationOrderCreatedHandlerTests()
    {
        _commandHandler = Substitute.For<ICommandHandler<NotifyOrderCreatedCommand, Result>>();
        var logger = Substitute.For<ILogger<OrderCreatedHandler>>();
        _handler = new OrderCreatedHandler(_commandHandler, logger);
    }

    [Fact]
    public void RoutingKey_HasExpectedValue()
    {
        OrderCreatedHandler.RoutingKey.Should().Be("order.created");
    }

    [Fact]
    public async Task HandleAsync_ValidBody_CallsCommandHandler()
    {
        var body = JsonSerializer.Serialize(
            new OrderCreatedEvent("ord-1", "john", "john@test.com", 19.99, "123 Main St"));

        await _handler.HandleAsync(body, CancellationToken.None);

        await _commandHandler.Received(1)
            .HandleAsync(Arg.Any<NotifyOrderCreatedCommand>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HandleAsync_InvalidBody_DoesNotCallCommandHandler()
    {
        await _handler.HandleAsync("not-json", CancellationToken.None);

        await _commandHandler.DidNotReceive()
            .HandleAsync(Arg.Any<NotifyOrderCreatedCommand>(), Arg.Any<CancellationToken>());
    }
}

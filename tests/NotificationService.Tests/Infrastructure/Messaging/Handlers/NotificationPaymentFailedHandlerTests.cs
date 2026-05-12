using Microsoft.Extensions.Logging;
using NotificationService.Application.Common;
using NotificationService.Application.Common.CQRS;
using NotificationService.Application.Features.Notifications.Commands.NotifyPaymentResult;
using NotificationService.Domain.Events;
using NotificationService.Infrastructure.Messaging.Handlers;

namespace NotificationService.Tests.Infrastructure.Messaging.Handlers;

public class NotificationPaymentFailedHandlerTests
{
    private readonly ICommandHandler<NotifyPaymentResultCommand, Result> _commandHandler;
    private readonly PaymentFailedHandler _handler;

    public NotificationPaymentFailedHandlerTests()
    {
        _commandHandler = Substitute.For<ICommandHandler<NotifyPaymentResultCommand, Result>>();
        var logger = Substitute.For<ILogger<PaymentFailedHandler>>();
        _handler = new PaymentFailedHandler(_commandHandler, logger);
    }

    [Fact]
    public void RoutingKey_HasExpectedValue()
    {
        PaymentFailedHandler.RoutingKey.Should().Be("payment.failed");
    }

    [Fact]
    public async Task HandleAsync_ValidBody_CallsCommandHandlerWithSuccessFalse()
    {
        var body = """{"orderId":"ord-1"}""";

        await _handler.HandleAsync(body, CancellationToken.None);

        await _commandHandler.Received(1)
            .HandleAsync(
                Arg.Is<NotifyPaymentResultCommand>(c => !c.Event.Success),
                Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HandleAsync_InvalidBody_DoesNotCallCommandHandler()
    {
        await _handler.HandleAsync("not-json", CancellationToken.None);

        await _commandHandler.DidNotReceive()
            .HandleAsync(Arg.Any<NotifyPaymentResultCommand>(), Arg.Any<CancellationToken>());
    }
}

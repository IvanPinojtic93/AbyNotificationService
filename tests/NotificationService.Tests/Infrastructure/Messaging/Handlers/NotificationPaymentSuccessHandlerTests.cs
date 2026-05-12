using Microsoft.Extensions.Logging;
using NotificationService.Application.Common;
using NotificationService.Application.Common.CQRS;
using NotificationService.Application.Features.Notifications.Commands.NotifyPaymentResult;
using NotificationService.Domain.Events;
using NotificationService.Infrastructure.Messaging.Handlers;

namespace NotificationService.Tests.Infrastructure.Messaging.Handlers;

public class NotificationPaymentSuccessHandlerTests
{
    private readonly ICommandHandler<NotifyPaymentResultCommand, Result> _commandHandler;
    private readonly PaymentSuccessHandler _handler;

    public NotificationPaymentSuccessHandlerTests()
    {
        _commandHandler = Substitute.For<ICommandHandler<NotifyPaymentResultCommand, Result>>();
        var logger = Substitute.For<ILogger<PaymentSuccessHandler>>();
        _handler = new PaymentSuccessHandler(_commandHandler, logger);
    }

    [Fact]
    public void RoutingKey_HasExpectedValue()
    {
        PaymentSuccessHandler.RoutingKey.Should().Be("payment.success");
    }

    [Fact]
    public async Task HandleAsync_ValidBody_CallsCommandHandlerWithSuccessTrue()
    {
        var body = """{"orderId":"ord-1"}""";

        await _handler.HandleAsync(body, CancellationToken.None);

        await _commandHandler.Received(1)
            .HandleAsync(
                Arg.Is<NotifyPaymentResultCommand>(c => c.Event.Success),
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

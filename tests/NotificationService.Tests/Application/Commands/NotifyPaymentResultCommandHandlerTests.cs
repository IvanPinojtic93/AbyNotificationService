using Microsoft.Extensions.Logging;
using NotificationService.Application.Common;
using NotificationService.Application.Features.Notifications.Commands.NotifyPaymentResult;
using NotificationService.Domain.Events;

namespace NotificationService.Tests.Application.Commands;

public class NotifyPaymentResultCommandHandlerTests
{
    private readonly NotifyPaymentResultCommandHandler _handler;

    public NotifyPaymentResultCommandHandlerTests()
    {
        var logger = Substitute.For<ILogger<NotifyPaymentResultCommandHandler>>();
        _handler = new NotifyPaymentResultCommandHandler(logger);
    }

    [Fact]
    public async Task HandleAsync_ValidEvent_Success_ReturnsOk()
    {
        var command = new NotifyPaymentResultCommand(new PaymentResultEvent("order-1", true));

        var result = await _handler.HandleAsync(command);

        result.IsSuccess.Should().BeTrue();
        result.Error.Should().BeNull();
    }

    [Fact]
    public async Task HandleAsync_ValidEvent_Failure_ReturnsOk()
    {
        var command = new NotifyPaymentResultCommand(new PaymentResultEvent("order-1", false));

        var result = await _handler.HandleAsync(command);

        result.IsSuccess.Should().BeTrue();
        result.Error.Should().BeNull();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task HandleAsync_BlankOrderId_ReturnsFail(string orderId)
    {
        var command = new NotifyPaymentResultCommand(new PaymentResultEvent(orderId, true));

        var result = await _handler.HandleAsync(command);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be("Missing OrderId.");
    }

    [Fact]
    public async Task HandleAsync_NullOrderId_ReturnsFail()
    {
        var command = new NotifyPaymentResultCommand(new PaymentResultEvent(null!, true));

        var result = await _handler.HandleAsync(command);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be("Missing OrderId.");
    }
}

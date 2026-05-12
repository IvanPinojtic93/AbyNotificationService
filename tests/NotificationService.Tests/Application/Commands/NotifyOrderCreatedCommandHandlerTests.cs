using Microsoft.Extensions.Logging;
using NotificationService.Application.Common;
using NotificationService.Application.Features.Notifications.Commands.NotifyOrderCreated;
using NotificationService.Domain.Events;

namespace NotificationService.Tests.Application.Commands;

public class NotifyOrderCreatedCommandHandlerTests
{
    private readonly ILogger<NotifyOrderCreatedCommandHandler> _logger;
    private readonly NotifyOrderCreatedCommandHandler _handler;

    public NotifyOrderCreatedCommandHandlerTests()
    {
        _logger = Substitute.For<ILogger<NotifyOrderCreatedCommandHandler>>();
        _handler = new NotifyOrderCreatedCommandHandler(_logger);
    }

    [Fact]
    public async Task HandleAsync_ValidEvent_ReturnsOk()
    {
        var evt = new OrderCreatedEvent("order-1", "alice", "alice@example.com", 99.99, "1 Main St");
        var command = new NotifyOrderCreatedCommand(evt);

        var result = await _handler.HandleAsync(command);

        result.IsSuccess.Should().BeTrue();
        result.Error.Should().BeNull();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task HandleAsync_BlankEmail_ReturnsFail(string email)
    {
        var evt = new OrderCreatedEvent("order-1", "alice", email, 99.99, "1 Main St");
        var command = new NotifyOrderCreatedCommand(evt);

        var result = await _handler.HandleAsync(command);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be("Missing email address.");
    }

    [Fact]
    public async Task HandleAsync_NullEmail_ReturnsFail()
    {
        var evt = new OrderCreatedEvent("order-1", "alice", null!, 99.99, "1 Main St");
        var command = new NotifyOrderCreatedCommand(evt);

        var result = await _handler.HandleAsync(command);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be("Missing email address.");
    }

    [Fact]
    public async Task HandleAsync_ZeroTotal_ValidEmail_ReturnsOk()
    {
        var evt = new OrderCreatedEvent("order-2", "bob", "bob@example.com", 0.0, "");
        var command = new NotifyOrderCreatedCommand(evt);

        var result = await _handler.HandleAsync(command);

        result.IsSuccess.Should().BeTrue();
    }
}

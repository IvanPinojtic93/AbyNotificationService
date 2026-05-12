using Microsoft.Extensions.Logging;
using NotificationService.Application.Common;
using NotificationService.Application.Features.Notifications.Commands.NotifyUserRegistered;
using NotificationService.Domain.Events;

namespace NotificationService.Tests.Application.Commands;

public class NotifyUserRegisteredCommandHandlerTests
{
    private readonly NotifyUserRegisteredCommandHandler _handler;

    public NotifyUserRegisteredCommandHandlerTests()
    {
        var logger = Substitute.For<ILogger<NotifyUserRegisteredCommandHandler>>();
        _handler = new NotifyUserRegisteredCommandHandler(logger);
    }

    [Fact]
    public async Task HandleAsync_ValidEvent_ReturnsOk()
    {
        var command = new NotifyUserRegisteredCommand(new UserRegisteredEvent("alice", "alice@example.com"));

        var result = await _handler.HandleAsync(command);

        result.IsSuccess.Should().BeTrue();
        result.Error.Should().BeNull();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task HandleAsync_BlankEmail_ReturnsFail(string email)
    {
        var command = new NotifyUserRegisteredCommand(new UserRegisteredEvent("alice", email));

        var result = await _handler.HandleAsync(command);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be("Missing email address.");
    }

    [Fact]
    public async Task HandleAsync_NullEmail_ReturnsFail()
    {
        var command = new NotifyUserRegisteredCommand(new UserRegisteredEvent("alice", null!));

        var result = await _handler.HandleAsync(command);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be("Missing email address.");
    }

    [Fact]
    public async Task HandleAsync_ValidEvent_DoesNotReturnError()
    {
        var command = new NotifyUserRegisteredCommand(new UserRegisteredEvent("bob", "bob@example.com"));

        var result = await _handler.HandleAsync(command);

        result.IsSuccess.Should().BeTrue();
    }
}

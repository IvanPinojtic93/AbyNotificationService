namespace NotificationService.Domain.Events;

public record UserRegisteredEvent(string Username, string Email);

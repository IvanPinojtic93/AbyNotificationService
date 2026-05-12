namespace NotificationService.Domain.Events;

public record PaymentResultEvent(string OrderId, bool Success);

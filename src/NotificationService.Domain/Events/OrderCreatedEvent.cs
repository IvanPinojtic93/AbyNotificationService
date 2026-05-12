namespace NotificationService.Domain.Events;

public record OrderCreatedEvent(
    string OrderId,
    string Username,
    string Email,
    double Total,
    string DeliveryAddress);

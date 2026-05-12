namespace NotificationService.Infrastructure.Messaging.Handlers;

// Local DTO to extract orderId from payment events without leaking RabbitMQ shapes into Domain
internal sealed record PaymentRawEvent(string OrderId);

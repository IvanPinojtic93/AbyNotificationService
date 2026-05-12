using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NotificationService.Infrastructure.Messaging;
using NotificationService.Infrastructure.Messaging.Handlers;
using NotificationService.Infrastructure.Settings;

namespace NotificationService.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<RabbitMqSettings>(configuration.GetSection("RabbitMQ"));

        // Message handlers
        services.AddKeyedScoped(typeof(IMessageHandler), UserRegisteredHandler.RoutingKey, typeof(UserRegisteredHandler));
        services.AddKeyedScoped(typeof(IMessageHandler), OrderCreatedHandler.RoutingKey, typeof(OrderCreatedHandler));
        services.AddKeyedScoped(typeof(IMessageHandler), PaymentSuccessHandler.RoutingKey, typeof(PaymentSuccessHandler));
        services.AddKeyedScoped(typeof(IMessageHandler), PaymentFailedHandler.RoutingKey, typeof(PaymentFailedHandler));

        services.AddHostedService<RabbitMqConsumer>();

        return services;
    }
}

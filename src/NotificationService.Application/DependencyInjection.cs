using Microsoft.Extensions.DependencyInjection;
using NotificationService.Application.Common;
using NotificationService.Application.Common.CQRS;
using NotificationService.Application.Features.Notifications.Commands.NotifyOrderCreated;
using NotificationService.Application.Features.Notifications.Commands.NotifyPaymentResult;
using NotificationService.Application.Features.Notifications.Commands.NotifyUserRegistered;

namespace NotificationService.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ICommandHandler<NotifyUserRegisteredCommand, Result>, NotifyUserRegisteredCommandHandler>();
        services.AddScoped<ICommandHandler<NotifyOrderCreatedCommand, Result>, NotifyOrderCreatedCommandHandler>();
        services.AddScoped<ICommandHandler<NotifyPaymentResultCommand, Result>, NotifyPaymentResultCommandHandler>();

        return services;
    }
}

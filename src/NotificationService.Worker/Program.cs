using NotificationService.Application;
using NotificationService.Infrastructure;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

await builder.Build().RunAsync();

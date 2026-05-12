FROM mcr.microsoft.com/dotnet/runtime:10.0 AS base
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["src/NotificationService.Worker/NotificationService.Worker.csproj",               "src/NotificationService.Worker/"]
COPY ["src/NotificationService.Application/NotificationService.Application.csproj",     "src/NotificationService.Application/"]
COPY ["src/NotificationService.Domain/NotificationService.Domain.csproj",               "src/NotificationService.Domain/"]
COPY ["src/NotificationService.Infrastructure/NotificationService.Infrastructure.csproj","src/NotificationService.Infrastructure/"]
RUN dotnet restore "src/NotificationService.Worker/NotificationService.Worker.csproj"
COPY . .
RUN dotnet build "src/NotificationService.Worker/NotificationService.Worker.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "src/NotificationService.Worker/NotificationService.Worker.csproj" \
    -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "NotificationService.Worker.dll"]
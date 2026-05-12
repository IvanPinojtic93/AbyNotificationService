# Notification Service

Sends notifications (e.g. order confirmation emails) in response to payment and order events received via RabbitMQ. Built with ASP.NET Core and MassTransit.

This service has **no HTTP endpoints** — it is event-driven only.

## Message Flow

```
payment-service  →  PaymentSucceeded / PaymentFailed  →  notification-service
```

## Configuration — `.env`

Copy `.env.example` to `.env` before starting:

```
cp .env.example .env
```

Key variables:

| Variable      | Description                    |
|---------------|--------------------------------|
| `RABBITMQ_*`  | RabbitMQ connection details    |

## Running

```powershell
docker compose up -d --build
```

To start all services together, use the script in `gateway/`:

```powershell
..\gateway\start-all.ps1
```

## Debugging locally

1. Start all other services via Docker: `..\gateway\start-all.ps1`
2. Copy `.env.example` to `.env`.
3. Make sure `RABBITMQ_HOST` points to `localhost`.
4. Run the service from VS Code (`F5`) or:
   ```powershell
   cd src/NotificationService.API
   dotnet run
   ```

> Trigger a checkout via the cart service using the Postman collection at `gateway/webshop.postman_collection.json` — **Cart → Checkout** — to see the full event chain reach this service.

## Testing

```powershell
dotnet test tests/NotificationService.Tests/
```

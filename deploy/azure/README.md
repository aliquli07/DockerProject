# Azure deployment readiness

This repository is prepared for container-first Azure deployment with three images:

- `freelanceaze-api`
- `freelanceaze-worker`
- `freelanceaze-frontend`

The backend API and worker are built from this repository. The frontend image is built from the separate frontend repository and injected with `APP_API_BASE_URL` at container startup.

## Recommended Azure target

For the cleanest separation and easiest scaling:

- Azure Container Registry for images
- Azure Container Apps for:
  - API container app with ingress enabled
  - Worker container app with ingress disabled
  - Frontend container app with ingress enabled
- Azure SQL Database for the primary database
- Azure Cache / Service Bus can be added later if the platform grows
- RabbitMQ can run in a managed VM/container for now, or be replaced later with Azure Service Bus if needed

## Required environment variables

API container:

- `ConnectionStrings__SqlServer`
- `JwtSettings__Issuer`
- `JwtSettings__Audience`
- `JwtSettings__SecretKey`
- `AppUrlSettings__FrontendBaseUrl`
- `EmailSettings__Host`
- `EmailSettings__Port`
- `EmailSettings__UserName`
- `EmailSettings__Password`
- `EmailSettings__FromEmail`
- `EmailSettings__FromName`
- `EmailSettings__EnableSsl`
- `RabbitMqSettings__Enabled`
- `RabbitMqSettings__Host`
- `RabbitMqSettings__Port`
- `RabbitMqSettings__UserName`
- `RabbitMqSettings__Password`
- `RabbitMqSettings__VirtualHost`
- `RabbitMqSettings__ExchangeName`
- `RabbitMqSettings__OrderDocumentQueueName`
- `RabbitMqSettings__OrderDocumentRoutingKey`
- `PaymentGatewaySettings__ProviderName`
- `PaymentGatewaySettings__SandboxAutoApprove`
- `PaymentGatewaySettings__PendingCardLast4`
- `PaymentGatewaySettings__FailureCardLast4`
- `PaymentGatewaySettings__WebhookSecret`

Worker container:

- `ConnectionStrings__SqlServer`
- `RabbitMqSettings__Enabled`
- `RabbitMqSettings__Host`
- `RabbitMqSettings__Port`
- `RabbitMqSettings__UserName`
- `RabbitMqSettings__Password`
- `RabbitMqSettings__VirtualHost`
- `RabbitMqSettings__ExchangeName`
- `RabbitMqSettings__OrderDocumentQueueName`
- `RabbitMqSettings__OrderDocumentRoutingKey`

Frontend container:

- `APP_API_BASE_URL`

## Build and push outline

1. Build backend images from this repository:
   - `docker build -f FreelanceAze_Backend.Api/Dockerfile -t <acr>.azurecr.io/freelanceaze-api:<tag> .`
   - `docker build -f FreelanceAze_Backend.Worker/Dockerfile -t <acr>.azurecr.io/freelanceaze-worker:<tag> .`
2. Build frontend image from the frontend repository:
   - `docker build -t <acr>.azurecr.io/freelanceaze-frontend:<tag> .`
3. Push all images to Azure Container Registry.
4. Create/update Container Apps using those images and the environment variables above.

## Notes

- Azure subscription/login is only required when you actually deploy.
- For local development, use `docker-compose.yml` with a local `.env` file copied from `.env.example`.
- Current startup still applies EF migrations automatically. For multi-instance production rollout, consider moving migrations to a dedicated release step later.

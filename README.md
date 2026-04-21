# job-tracker-app-contact-service

Manages contacts associated with job requisitions including role types and agency relationships.

## Technology
- .NET 8 Web API
- C#
- PostgreSQL
- Docker

## Getting started

```bash
dotnet restore
dotnet build
dotnet run --project src/ContactService.Api
```

## Running with Docker

```bash
docker build -t job-tracker-app-contact-service .
docker run -p 5002:5002 job-tracker-app-contact-service
```

## Environment variables

| Variable | Description |
|----------|-------------|
| `ConnectionStrings__DefaultConnection` | PostgreSQL connection string |
| `Auth0__Domain` | Auth0 domain |
| `Auth0__Audience` | Auth0 API audience |
| `Kafka__BootstrapServers` | Kafka broker address |

## Project structure

```
src/
  ContactService.Api/          # Web API entry point, controllers, middleware
  ContactService.Core/         # Domain models, interfaces, business logic
  ContactService.Infrastructure/ # Data access, Kafka, external integrations
tests/
  ContactService.UnitTests/
  ContactService.IntegrationTests/
```

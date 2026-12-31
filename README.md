# DonationHub

DonationHub is an ASP.NET Core Web API for a donation platform. The solution is organized using Clean Architecture principles and currently contains the core domain model for campaigns, categories, donations, and payment tracking, together with a working authentication and user-profile API.

> **Implementation scope:** The repository includes domain entities and EF Core persistence mappings for campaigns, donations, and payment-related records. The HTTP controller currently exposes authentication endpoints only. Campaign-management, donation-management, and Stripe checkout/webhook endpoints are not present in the inspected source and are therefore not documented as available API operations.

## Contents

- [Overview](#overview)
- [Implemented capabilities](#implemented-capabilities)
- [Technology stack](#technology-stack)
- [Solution architecture](#solution-architecture)
- [Project structure](#project-structure)
- [Domain model](#domain-model)
- [Authentication API](#authentication-api)
- [Configuration](#configuration)
- [Prerequisites](#prerequisites)
- [Getting started](#getting-started)
- [Database and migrations](#database-and-migrations)
- [Running the API](#running-the-api)
- [API documentation](#api-documentation)
- [Validation and error handling](#validation-and-error-handling)
- [Development notes](#development-notes)
- [Current limitations and next steps](#current-limitations-and-next-steps)

## Overview

DonationHub is designed around a donation workflow:

1. Users register and authenticate.
2. Campaigns belong to categories and have fundraising goals and end dates.
3. Donors can be associated with donations.
4. Donations move through payment-related states.
5. Successful donations can increase a campaign's raised amount.
6. Payment-related records support checkout attempts, idempotency, and processed provider events.

The current codebase implements the authentication flow and the underlying domain/persistence building blocks. The complete campaign and payment workflows still need their application handlers, API endpoints, and provider integration.

## Implemented capabilities

### Authentication and identity

- User registration.
- User login.
- JWT bearer authentication.
- Short-lived access-token configuration.
- Refresh-token issuance and rotation logic.
- Refresh-token revocation through logout.
- Authenticated current-user profile endpoint.
- Role seeding and initial administrator seeding.
- Preferred-language property on the user profile.

### Domain and persistence foundations

- Campaign entity with bilingual title and description fields.
- Category entity with Arabic and English names and descriptions.
- Donation entity with pending, succeeded, and failed states.
- Money value object with amount and currency.
- Payment-attempt entity.
- Idempotency record entity.
- Processed Stripe event entity.
- Refresh-token persistence.
- EF Core entity configurations and an initial database migration.
- Auditing and soft-delete infrastructure.

### API infrastructure

- URL-segment API versioning (`v1`).
- OpenAPI document generation.
- Scalar API reference in Development.
- Central exception handling.
- Problem Details responses.
- FluentValidation integration through a MediatR pipeline behavior.

## Technology stack

| Area | Technology |
|---|---|
| Runtime | .NET 10 |
| Web API | ASP.NET Core Web API |
| Language | C# |
| Architecture | Clean Architecture |
| Request dispatching | MediatR 12.5 |
| Validation | FluentValidation 12 |
| ORM | Entity Framework Core 10 |
| Database provider | SQL Server |
| Identity | ASP.NET Core Identity |
| Authentication | JWT Bearer |
| API versioning | Asp.Versioning |
| API description | OpenAPI |
| API reference UI | Scalar.AspNetCore |
| Dependency injection | Built-in .NET DI |

## Solution architecture

The solution is split into four main projects:

```text
DonationHub/
├── API/
├── Application/
├── Domain/
├── Infrastructure/
└── DonationHub.slnx
```

The dependency direction follows Clean Architecture:

```text
              ┌─────────────────────┐
              │         API         │
              │ Controllers, HTTP   │
              └──────────┬──────────┘
                         │
                         ▼
              ┌─────────────────────┐
              │     Application     │
              │ Use cases, CQRS,    │
              │ validation, ports   │
              └──────────┬──────────┘
                         │
                         ▼
              ┌─────────────────────┐
              │       Domain        │
              │ Entities, value     │
              │ objects, rules      │
              └─────────────────────┘

              ┌─────────────────────┐
              │   Infrastructure    │
              │ EF Core, Identity,  │
              │ repositories, JWT   │
              └──────────┬──────────┘
                         │
                Implements application
                     abstractions
```

### Domain

Contains business concepts and rules. It does not depend on the API or Infrastructure projects.

Notable contents:

- `Entities/`: Campaign, Category, Donation, PaymentAttempt, and supporting entities.
- `ValueObjects/`: Money.
- `Enums/`: campaign, donation, payment-attempt, language, and role values.
- `Abstractions/`: Result and Error types.
- `Entities/Base/`: base entity, auditable entity, and soft-deletable entity types.

### Application

Contains use cases and application contracts.

Notable contents:

- `Features/Auth/Commands/`: register, login, refresh-token, and logout commands and handlers.
- `Features/Auth/Queries/`: current-user profile query.
- `Abstractions/Interfaces/`: repository, identity, JWT, current-user, and unit-of-work contracts.
- `Behaviors/ValidationBehavior.cs`: validation pipeline behavior.
- `Implementations/Services/`: refresh-token application service.

### Infrastructure

Implements persistence and external technical concerns.

Notable contents:

- `Data/AppDbContext.cs`: EF Core context and entity configuration discovery.
- `Data/Configurations/`: entity mappings.
- `Data/Interceptors/`: auditing and soft-delete interceptors.
- `Data/Seeders/`: role and administrator seeders.
- `Identity/`: custom ASP.NET Core Identity user.
- `Implementations/Repositories/`: repository implementations.
- `Implementations/Services/`: identity, JWT, refresh-token generation, and hashing services.
- `Migrations/`: EF Core migration history.
- `Options/`: strongly typed configuration options.

### API

The HTTP entry point.

Notable contents:

- `Controllers/AuthController.cs`: authentication and profile routes.
- `Requests/Auth/`: request DTOs.
- `Extensions/`: authentication and HTTP result mapping.
- `Services/CurrentUserService.cs`: current authenticated-user access.
- `GlobalExceptionHandler.cs`: centralized exception handling.
- `Program.cs`: application composition and middleware pipeline.

## Project structure

A simplified view of the repository:

```text
DonationHub.slnx
│
├── API
│   ├── Controllers
│   │   └── AuthController.cs
│   ├── Requests
│   │   └── Auth
│   ├── Extensions
│   ├── Services
│   ├── Program.cs
│   └── appsettings.json
│
├── Application
│   ├── Abstractions
│   │   └── Interfaces
│   ├── Behaviors
│   │   └── ValidationBehavior.cs
│   ├── Features
│   │   └── Auth
│   │       ├── Commands
│   │       └── Queries
│   ├── Implementations
│   └── DependencyInjection.cs
│
├── Domain
│   ├── Abstractions
│   ├── Entities
│   ├── Enums
│   ├── Interfaces
│   └── ValueObjects
│
└── Infrastructure
    ├── Data
    │   ├── Configurations
    │   ├── Development
    │   ├── Interceptors
    │   └── Seeders
    ├── Identity
    ├── Implementations
    │   ├── Repositories
    │   └── Services
    ├── Migrations
    └── Options
```

## Domain model

### Campaign

A campaign contains:

- Arabic and English titles.
- Optional Arabic and English descriptions.
- Optional banner file name.
- Goal amount and raised amount, represented by `Money`.
- UTC end date.
- Category identifier and creator user identifier.
- Campaign status.
- SQL Server row-version property for optimistic concurrency.
- Soft-delete support through its base entity.

The domain factory validates required titles, positive goal amount, future end date, category ID, creator ID, and creation time. A new campaign starts with an active status and a zero raised amount in the goal currency.

The `Donate` domain operation accepts only a successful donation belonging to the campaign, checks the amount and currency, rejects expired or completed campaigns, and updates the raised amount. Reaching or exceeding the goal marks the campaign as completed.

### Category

A category stores Arabic and English names and optional descriptions. Its factory validates both names and the creation timestamp. Category records use soft deletion.

### Donation

A donation records:

- Campaign ID.
- Donor user ID.
- Amount (`Money`).
- Donation status.
- Optional completion timestamp.
- Optional failure reason.
- Optional receipt number and receipt file name.

A newly created donation starts as `Pending`. The domain exposes operations to mark it as succeeded or failed and to attach a receipt file after successful completion. Invalid state transitions return domain errors.

### Money

`Money` is a value object used for monetary values. Campaign goal/raised amounts and donation/payment amounts use this type so that amount and currency are handled together.

### Payment and reliability records

| Entity | Purpose represented by the model |
|---|---|
| `PaymentAttempt` | A payment attempt associated with a donation, including checkout-session and payment-intent identifiers, amount, status, and failure code. |
| `IdempotencyRecord` | Stores a request key, request hash, response status/body, user ID, and expiry. |
| `ProcessedStripeEvent` | Stores a provider event ID, event type, and processing timestamp to track processed events. |
| `RefreshToken` | Stores refresh-token lifecycle information for authentication. |

These models provide persistence foundations. Their presence does not mean that a Stripe integration or public payment endpoints are already implemented.

## Authentication API

The API uses the versioned route prefix:

```text
/api/v1/auth
```

### Endpoint summary

| Method | Endpoint | Authentication | Description |
|---|---|---|---|
| POST | `/api/v1/auth/register` | Public | Registers a donor account. |
| POST | `/api/v1/auth/login` | Public | Authenticates a user. |
| POST | `/api/v1/auth/refresh` | Public | Exchanges a refresh token for refreshed authentication credentials. |
| POST | `/api/v1/auth/logout` | Public | Revokes the supplied refresh token. |
| GET | `/api/v1/auth/me` | Bearer token | Returns the current user's profile. |

### Register

`POST /api/v1/auth/register`

Example request:

```json
{
  "email": "donor@example.com",
  "fullName": "Example Donor",
  "password": "Use-A-Strong-Password",
  "prefferLanguage": "EN"
}
```

The request property is spelled `prefferLanguage` in the current DTO. The registration controller defaults the language to `EN`, attempts to parse the supplied enum value, and creates the account with the `Donor` role.

On success, the controller returns `201 Created` with the created user identifier.

### Login

`POST /api/v1/auth/login`

Example request:

```json
{
  "email": "donor@example.com",
  "password": "Use-A-Strong-Password"
}
```

The request is dispatched to the login command handler. The response contains the authentication result DTO defined by the application layer.

### Refresh token

`POST /api/v1/auth/refresh`

Example request:

```json
{
  "refreshToken": "YOUR_REFRESH_TOKEN"
}
```

The refresh command delegates to the refresh-token flow. The application contains refresh-token service logic and infrastructure persistence for refresh tokens.

### Logout

`POST /api/v1/auth/logout`

Example request:

```json
{
  "refreshToken": "YOUR_REFRESH_TOKEN"
}
```

The logout command revokes the supplied refresh token through the application flow.

### Current user profile

`GET /api/v1/auth/me`

This endpoint requires a valid access token.

Example header:

```http
Authorization: Bearer YOUR_ACCESS_TOKEN
```

The endpoint dispatches a profile query and returns the current user's profile DTO.

### Authentication lifecycle

The configured access-token lifetime is 15 minutes, while the configured refresh-token lifetime is 7 days.

```text
Register / Login
      │
      ▼
Access token + Refresh token
      │
      ├── Access token ──► Call protected endpoints
      │
      └── Refresh token ─► POST /auth/refresh
                              │
                              ▼
                       Refreshed credentials

Logout ─────────────────► POST /auth/logout
                              │
                              ▼
                       Refresh token revoked
```

Use the actual response DTOs and token values returned by the API; do not assume a response property layout that is not defined by the corresponding DTO.

## Configuration

The API reads configuration from the standard ASP.NET Core configuration providers.

The repository's `API/appsettings.json` contains these sections:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "YOUR_SQL_SERVER_CONNECTION_STRING"
  },
  "RefreshToken": {
    "ExpiryDays": 7
  },
  "Jwt": {
    "Issuer": "Donation hub",
    "Audience": "Donation hub clients",
    "AccessTokenExpiryMinutes": 15
  },
  "AdminData": {
    "Email": "admin@example.com",
    "FullName": "Administrator"
  }
}
```

This is an illustrative configuration shape. Keep the actual JWT key and administrator password in a secure configuration provider, not in source control.

### Connection string

`ConnectionStrings:DefaultConnection` must point to a SQL Server instance that the API can access.

For local development, use User Secrets or environment variables to override machine-specific values.

### JWT settings

The `Jwt` section is bound to `JwtOptions` and validated on application startup. Configure all required options, including the signing key, through a secure local or deployment configuration source.

Do not commit production signing keys.

### Refresh-token settings

`RefreshToken:ExpiryDays` controls the configured refresh-token lifetime. The repository's current configuration uses 7 days.

### Administrator seed settings

The application runs `RoleSeeder` and `AdminDataSeeder` during startup. The administrator seeder reads `SeedAdminOptions`, checks whether the configured email already exists, and creates an administrator account when it does not.

Provide the administrator password through a secure configuration source. Do not rely on a committed default password.

## Prerequisites

Install the following:

- .NET 10 SDK.
- SQL Server (local or remote).
- A SQL Server database/login with permission to create or update the application schema.
- Git (if cloning the repository).

Verify the SDK:

```bash
dotnet --version
```

The API project targets `net10.0`.

## Getting started

### 1. Clone the repository

```bash
git clone https://github.com/Kareem-Zein/DonationHub.git
cd DonationHub
```

### 2. Configure local secrets

Initialize User Secrets for the API project:

```bash
dotnet user-secrets init --project API/API.csproj
```

Set the SQL Server connection string:

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<YOUR_SQL_SERVER_CONNECTION_STRING>" --project API/API.csproj
```

Set the JWT signing key using the configuration key expected by `JwtOptions`:

```bash
dotnet user-secrets set "Jwt:Key" "<LONG_RANDOM_SECRET_KEY>" --project API/API.csproj
```

Set the administrator seed password using the property name defined by `SeedAdminOptions`:

```bash
dotnet user-secrets set "AdminData:Password" "<STRONG_ADMIN_PASSWORD>" --project API/API.csproj
```

The administrator email and full name can also be overridden through User Secrets:

```bash
dotnet user-secrets set "AdminData:Email" "admin@example.com" --project API/API.csproj
dotnet user-secrets set "AdminData:FullName" "DonationHub Administrator" --project API/API.csproj
```

If the option property names or required configuration differ in your local branch, use the corresponding definitions in `Infrastructure/Options/JwtOptions.cs` and `Infrastructure/Options/SeedAdminOptions.cs`.

### 3. Restore dependencies

```bash
dotnet restore DonationHub.slnx
```

### 4. Build the solution

```bash
dotnet build DonationHub.slnx
```

### 5. Run the API

```bash
dotnet run --project API/API.csproj
```

In Development, the application applies pending EF Core migrations at startup, then seeds roles and the initial administrator account.

## Database and migrations

The project uses Entity Framework Core with SQL Server.

The `AppDbContext` inherits from `IdentityDbContext` and includes DbSets for:

- Campaigns.
- Categories.
- Donations.
- Idempotency records.
- Payment attempts.
- Processed Stripe events.
- Refresh tokens.

Entity configurations are discovered from the Infrastructure assembly through `ApplyConfigurationsFromAssembly`.

### Existing migration

The repository includes an initial migration:

```text
Infrastructure/Migrations/20261117134019_InitCreate.cs
```

### Development migration behavior

In the current `Program.cs`, `DbMigrator.MigrateAsync` is called only when the environment is `Development`. This means the API automatically applies pending migrations during local Development startup.

Do not use automatic startup migrations as a production deployment strategy without an explicit operational review. Production schema changes should be applied through a controlled deployment process.

### Creating a migration

If the EF Core CLI tool is not installed:

```bash
dotnet tool install --global dotnet-ef
```

Create a migration:

```bash
dotnet ef migrations add <MigrationName> \
  --project Infrastructure/Infrastructure.csproj \
  --startup-project API/API.csproj \
  --output-dir Migrations
```

Apply migrations manually:

```bash
dotnet ef database update \
  --project Infrastructure/Infrastructure.csproj \
  --startup-project API/API.csproj
```

Run these commands from the solution root. Ensure the startup project's configuration can resolve the database connection string.

## Running the API

Run with the Development environment:

```bash
dotnet run --project API/API.csproj --environment Development
```

The exact URL depends on the active launch profile and its `applicationUrl` setting in `API/Properties/launchSettings.json`.

When running in Development:

- OpenAPI documents are mapped.
- Scalar API reference is enabled.
- Pending EF Core migrations are applied at startup.
- Roles and the initial administrator are seeded.

The OpenAPI and Scalar endpoints are intentionally configured inside the Development environment block. Do not assume they are exposed in Production.

## API documentation

When the API is running in Development, use the Scalar API reference exposed by the application to inspect the generated API documentation and execute requests.

The application configures API versioning with:

- Default API version: `1.0`.
- URL-segment version reader.
- Version reporting in responses.
- Version-specific OpenAPI document names such as `v1`.

The API currently maps the authentication controller. The generated API document is the authoritative reference for the routes available in the running build.

## Validation and error handling

The application uses FluentValidation and a MediatR pipeline behavior to validate application requests.

The API also customizes model-state validation responses. Invalid model state is converted into a Problem Details response containing:

- A title and HTTP status.
- A stable error `code`.
- An `errors` collection with validation/binding codes and messages.
- A `traceId` extension.
- The request method and path in the `instance` field when it is not already set.

A centralized `GlobalExceptionHandler` is registered through ASP.NET Core's exception-handling services.

Domain operations use the project's `Result` and `Error` abstractions to represent successful operations and failures without relying exclusively on exceptions for expected business-rule failures.

## Development notes

### Dependency injection

Application and Infrastructure services are registered through their respective dependency-injection extension methods:

- `Application/DependencyInjection.cs`
- `Infrastructure/Extensions/DependencyInjection.cs`

The API also registers the current-user service, HTTP context accessor, time provider, authentication, controllers, and API versioning.

### CQRS and MediatR

Authentication operations are represented as commands and queries:

- Commands change application state (registration, login/token operations, logout).
- The profile query retrieves the authenticated user's profile.

The API controller delegates to MediatR rather than containing the use-case implementation.

### Auditing and soft deletion

Infrastructure contains EF Core interceptors for auditing and soft deletion. Campaign and Category derive from the soft-deletable base entity. The Campaign and Category configurations apply query filters so deleted records are excluded from normal EF Core queries.

### Concurrency

Campaign includes a row-version property configured as a SQL Server row version. This provides a persistence-level concurrency token for updates to campaign data.

## Current limitations and next steps

The following are useful implementation tasks, not claims about existing endpoints:

- Add campaign commands, queries, handlers, validators, and API endpoints.
- Add category management endpoints and authorization policies.
- Implement the donation creation and lifecycle use cases.
- Integrate Stripe Checkout and verify webhook signatures.
- Make webhook processing idempotent using the payment-event and idempotency records.
- Define transaction boundaries between successful donations and campaign raised-amount updates.
- Add receipt generation and secure receipt-file storage.
- Add automated unit and integration test projects.
- Add structured observability, health checks, and deployment configuration.
- Add pagination, filtering, and sorting for campaign and donation queries.
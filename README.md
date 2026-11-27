# DonationHub

**DonationHub** is a donation management and crowdfunding platform built with **ASP.NET Core Web API**, **.NET 10**, and **Clean Architecture**.

The platform is designed to support user authentication, role-based authorization, category management, campaign management, and the foundation for donation and payment processing.

The solution emphasizes maintainability, separation of concerns, domain-driven design principles, and testability.

---

## Table of Contents

- [Overview](#overview)
- [Technologies](#technologies)
- [Prerequisites](#prerequisites)
- [Getting Started](#getting-started)
- [Configuration](#configuration)
- [Database Migrations](#database-migrations)
- [Running the Application](#running-the-application)
- [API Documentation](#api-documentation)
- [Main API Features](#main-api-features)
- [Authentication and Authorization](#authentication-and-authorization)
- [Default Data Seeding](#default-data-seeding)
- [Project Structure](#project-structure)
- [Architectural Decisions & Rationale](#architectural-decisions--rationale)
- [Testing](#testing)
- [Development Notes](#development-notes)

---

# Overview

DonationHub is structured using Clean Architecture to separate business rules, application use cases, infrastructure implementations, and API concerns.

The system is organized around business features and uses CQRS with MediatR to separate write operations from read operations.

Its architecture focuses on:

- Keeping business rules independent of infrastructure and frameworks.
- Organizing application logic around business features.
- Maintaining clear responsibilities between commands and queries.
- Centralizing validation and error handling.
- Protecting data consistency through domain rules and concurrency control.
- Supporting independent unit testing of domain and application logic.

---

# Technologies

| Technology            | Purpose                             |
| --------------------- | ----------------------------------- |
| C# / .NET 10          | Main development platform           |
| ASP.NET Core Web API  | HTTP API development                |
| Entity Framework Core | Object-relational mapping           |
| SQL Server            | Relational database                 |
| ASP.NET Core Identity | User and role management            |
| JWT Bearer            | API authentication                  |
| MediatR               | Request dispatching and CQRS        |
| FluentValidation      | Request validation                  |
| xUnit                 | Unit testing                        |
| Moq                   | Dependency mocking                  |
| FluentAssertions      | Readable test assertions            |
| Scalar / OpenAPI      | API documentation, where configured |

---

# Prerequisites

Make sure you have the following installed:

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- SQL Server
- Visual Studio 2022 or a compatible IDE
- Entity Framework Core CLI tools

Install the EF Core CLI tool if you do not already have it:

```bash
dotnet tool install --global dotnet-ef
```

If the tool is already installed, update it to match the EF Core version used by the project:

```bash
dotnet tool update --global dotnet-ef
```

---

# Getting Started

## 1. Clone the Repository

```bash
git clone <repository-url>
cd DonationHub
```

## 2. Configure the Database Connection

The application uses SQL Server.

Update the `DefaultConnection` value in `DonationHub.Api/appsettings.json` to match your local SQL Server configuration.

Example:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.;Database=DonationHubDb;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

Adjust the server name and authentication settings according to your local SQL Server installation.

## 3. Configure User Secrets

The API project uses .NET User Secrets to keep sensitive development settings outside source control.

The project already has a `UserSecretsId` configured, so you do not need to initialize User Secrets again.

From the solution root, configure the following values:

```bash
dotnet user-secrets set "Jwt:SecretKey" "<your-jwt-secret>" --project DonationHub.Api/DonationHub.Api.csproj

dotnet user-secrets set "SeedAdmin:Email" "<admin-email>" --project DonationHub.Api/DonationHub.Api.csproj

dotnet user-secrets set "SeedAdmin:Password" "<admin-password>" --project DonationHub.Api/DonationHub.Api.csproj

dotnet user-secrets set "SeedAdmin:FullName" "<admin-full-name>" --project DonationHub.Api/DonationHub.Api.csproj
```

For development testing, configure the Campaign Manager and Donor accounts:

```bash
dotnet user-secrets set "DevelopmentSeedUsers:CampaignManager:Email" "<campaign-manager-email>" --project DonationHub.Api/DonationHub.Api.csproj

dotnet user-secrets set "DevelopmentSeedUsers:CampaignManager:Password" "<campaign-manager-password>" --project DonationHub.Api/DonationHub.Api.csproj

dotnet user-secrets set "DevelopmentSeedUsers:CampaignManager:FullName" "<campaign-manager-full-name>" --project DonationHub.Api/DonationHub.Api.csproj

dotnet user-secrets set "DevelopmentSeedUsers:Donor:Email" "<donor-email>" --project DonationHub.Api/DonationHub.Api.csproj

dotnet user-secrets set "DevelopmentSeedUsers:Donor:Password" "<donor-password>" --project DonationHub.Api/DonationHub.Api.csproj

dotnet user-secrets set "DevelopmentSeedUsers:Donor:FullName" "<donor-full-name>" --project DonationHub.Api/DonationHub.Api.csproj
```

Use a JWT secret key containing at least 32 characters.

**Important:**

- Development seed users are created only when the application runs in the Development environment.
- Never commit passwords, JWT secrets, or other sensitive configuration values to source control.
- The seeded Admin account is assigned the Admin role.
- Development seed accounts are assigned their corresponding roles.

---

# Database Migrations

The project uses Entity Framework Core with SQL Server.

The database context is:

`DonationHub.Infrastructure.Persistence.DonationHubDbContext`

To apply existing migrations and create or update the database, run:

```bash
dotnet ef database update --project DonationHub.Infrastructure/DonationHub.Infrastructure.csproj --startup-project DonationHub.Api/DonationHub.Api.csproj --context DonationHubDbContext
```

To list existing migrations:

```bash
dotnet ef migrations list --project DonationHub.Infrastructure/DonationHub.Infrastructure.csproj --startup-project DonationHub.Api/DonationHub.Api.csproj --context DonationHubDbContext
```

To check whether the current EF Core model contains changes that have not been included in a migration:

```bash
dotnet ef migrations has-pending-model-changes --project DonationHub.Infrastructure/DonationHub.Infrastructure.csproj --startup-project DonationHub.Api/DonationHub.Api.csproj --context DonationHubDbContext
```

To create a new migration when database model changes are introduced:

```bash
dotnet ef migrations add <MigrationName> --project DonationHub.Infrastructure/DonationHub.Infrastructure.csproj --startup-project DonationHub.Api/DonationHub.Api.csproj --context DonationHubDbContext
```

To apply the newly created migration:

```bash
dotnet ef database update --project DonationHub.Infrastructure/DonationHub.Infrastructure.csproj --startup-project DonationHub.Api/DonationHub.Api.csproj --context DonationHubDbContext
```

---

# Running the Application

Run the API project from the solution root:

```bash
dotnet run --project DonationHub.Api/DonationHub.Api.csproj
```

Alternatively, set `DonationHub.Api` as the startup project in Visual Studio and run the application.

The application uses the configured launch profile and environment settings.

---

# API Documentation

The API exposes OpenAPI documentation for describing its HTTP endpoints.

Use the API documentation interface configured by the application to:

- Explore available endpoints.
- Inspect request parameters and response schemas.
- Send HTTP requests.
- Test authentication-protected endpoints.

For protected endpoints:

1. Register or log in to obtain an access token.
2. Copy the returned JWT access token.
3. Use the Bearer authentication option in the API documentation interface.
4. Enter the access token.
5. Execute the protected endpoint.

---

# Main API Features

The API is organized around the following controllers:

| Controller | Responsibility |
| -------------------- | ------------------------------------------ |
| `AuthController` | Authentication and user-related operations |
| `CategoryController` | Category management |
| `CampaignController` | Campaign management |

The API route prefixes are defined at the controller level. Authentication and Category endpoints use the `/api/v1` prefix, while Campaign endpoints use `/api/campaigns`.

## Authentication

| Method | Endpoint | Access |
| ------ | ----------------------- | ------------- |
| POST | `/api/v1/auth/register` | Anonymous |
| POST | `/api/v1/auth/login` | Anonymous |
| POST | `/api/v1/auth/refresh` | Anonymous |
| POST | `/api/v1/auth/logout` | Authenticated |
| GET | `/api/v1/auth/me` | Authenticated |
| POST | `/api/v1/admin/staff` | Admin |

## Categories

| Method | Endpoint | Access |
| ------ | ------------------------- | --------- |
| GET | `/api/v1/categories` | Anonymous |
| GET | `/api/v1/categories/{id}` | Anonymous |
| POST | `/api/v1/categories` | Admin |
| PUT | `/api/v1/categories/{id}` | Admin |
| DELETE | `/api/v1/categories/{id}` | Admin |

## Campaigns

Campaign management endpoints are exposed through `CampaignController`.

| Method | Endpoint | Access |
| ------ | --------------------------------------------- | --------- |
| POST | `/api/campaigns` | Admin |
| GET | `/api/campaigns` | Anonymous |
| GET | `/api/campaigns/{id:guid}` | Anonymous |
| PUT | `/api/campaigns/{id:guid}` | Admin |
| GET | `/api/campaigns/success-stories` | Anonymous |
| DELETE | `/api/campaigns/{id:guid}` | Admin |
| PUT | `/api/campaigns/{id:guid}/banner` | Admin |
| DELETE | `/api/campaigns/{id:guid}/banner` | Admin |

Campaign operations include:

- Creating campaigns.
- Retrieving all campaigns.
- Retrieving a campaign by its identifier.
- Updating campaign information.
- Deleting campaigns.
- Retrieving completed campaigns as success stories.
- Setting and removing campaign banners.

**Additional behavior:**

- When creating a campaign, the creator's user ID is taken from the authenticated user's claims rather than being trusted from the request.
- Campaign retrieval endpoints support Arabic and English responses through the `Accept-Language` request header.

The application layer contains separate use cases for:

- Creating campaigns.
- Updating campaigns.
- Deleting campaigns.
- Setting and removing campaign banners.
- Retrieving all campaigns.
- Retrieving a campaign by its identifier.
- Retrieving completed campaigns.

---

# Authentication and Authorization

The project uses ASP.NET Core Identity and JWT Bearer authentication.

Authentication features include:

- User registration and login.
- Email uniqueness validation.
- Password validation.
- JWT access token generation.
- Configurable access token expiration.
- Refresh token generation and expiration.
- Hashed refresh token storage.
- Refresh token rotation.
- Logout and current-user retrieval.
- Administrative staff account creation.

Passwords must contain at least 8 characters, including:

- At least one uppercase letter.
- At least one lowercase letter.
- At least one numeric character.

## User Roles

The system defines the following roles:

- **Admin:** Responsible for administrative operations, category management, and staff account creation.
- **CampaignManager:** Intended for campaign management operations.
- **Donor:** The default role assigned to newly registered users.

Role-based authorization is used to restrict access to protected operations.

---

# Default Data Seeding

On application startup:

- Required Identity roles are seeded.
- The configured Admin account is created if it does not already exist.
- Development test accounts are seeded in the Development environment.
- Default bilingual categories are added if they do not already exist.

Seeding operations are designed to avoid creating duplicate records when the application starts repeatedly.

---

# Project Structure

The solution follows Clean Architecture and uses feature-oriented organization within the Application layer.

```text
DonationHub/
│
├── DonationHub.Api/
│   ├── Controllers/
│   ├── Exceptions/
│   ├── Extensions/
│   ├── Program.cs
│   └── appsettings.json
│
├── DonationHub.Application/
│   ├── Abstractions/
│   │   ├── Repositories/
│   │   └── Services/
│   ├── Behaviors/
│   ├── Errors/
│   ├── Exceptions/
│   ├── Features/
│   │   ├── Authentication/
│   │   │   ├── Commands/
│   │   │   └── Queries/
│   │   ├── Campaigns/
│   │   │   ├── Commands/
│   │   │   └── Queries/
│   │   ├── Categories/
│   │   │   ├── Commands/
│   │   │   └── Queries/
│   │   └── Donations/
│   └── DependencyInjection.cs
│
├── DonationHub.Domain/
│   ├── Campaigns/
│   ├── Categories/
│   ├── Donations/
│   ├── IdempotencyRecords/
│   ├── PaymentAttempts/
│   ├── ProcessedStripeEvents/
│   ├── RefreshTokens/
│   └── Common/
│       ├── Errors/
│       ├── Results/
│       └── ValueObjects/
│
├── DonationHub.Infrastructure/
│   ├── Identity/
│   ├── Options/
│   ├── Persistence/
│   │   ├── Configurations/
│   │   └── Interceptors/
│   ├── Repositories/
│   │   └── Shared/
│   ├── Migrations/
│   └── DependencyInjection.cs
│
├── DonationHub.UnitTests/
│   ├── Abstractions/
│   ├── Factories/
│   ├── Application.Tests/
│   │   ├── Authentication/
│   │   ├── Behaviors/
│   │   └── Campaigns/
│   └── Domain.Tests/
│       ├── Campaigns/
│       └── Categories/
│
├── DonationHub.slnx
└── README.md
```

## Layer Responsibilities

### Domain

Contains the core business model and rules:

- Domain entities.
- Entity state transitions and business invariants.
- Value Objects such as `Money`.
- Domain errors.
- Result and error abstractions.
- Shared domain contracts.

The Domain layer does not depend on Application, Infrastructure, or API.

### Application

Contains application use cases and orchestration logic:

- Commands and Queries.
- MediatR handlers.
- FluentValidation validators.
- Pipeline behaviors.
- Repository and service abstractions.
- Application errors.
- Application-specific exceptions.

### Infrastructure

Contains implementations of external and persistence-related concerns:

- Entity Framework Core DbContext.
- Entity configurations.
- Database migrations.
- Repository implementations.
- Unit of Work implementation.
- ASP.NET Core Identity integration.
- JWT token services.
- Strongly typed configuration options.
- Persistence interceptors.

### API

Acts as the HTTP entry point:

- Controllers.
- HTTP request and response handling.
- Global exception handling.
- Result-to-HTTP response extensions.
- Dependency composition and application startup.

### UnitTests

Contains automated unit tests for domain and application behavior, along with reusable test data factories.

---

# Architectural Decisions & Rationale

This section documents the main architectural decisions made during the development of DonationHub and explains the reasoning behind them.

## 1. Clean Architecture

**Decision:**

Organize the solution into four separate projects:

- Domain
- Application
- Infrastructure
- API

**Rationale:**

- **Separation of Concerns:** Each layer has a clearly defined responsibility.
- **Maintainability:** Changes in one layer are less likely to affect unrelated parts of the system.
- **Testability:** Business logic can be tested independently of infrastructure concerns.
- **Flexibility:** Infrastructure implementations can be changed without modifying core business logic.

**Trade-off:**

Clean Architecture introduces additional projects, abstractions, and setup compared to a simpler layered application. This additional structure is accepted to improve long-term maintainability and separation of responsibilities.

## 2. Dependency Direction

**Decision:**

Enforce the following project dependencies:

- Domain: No dependencies on other application layers.
- Application: Depends only on Domain.
- Infrastructure: Depends on Application and Domain.
- API: Depends on Application and Infrastructure.

**Rationale:**

- Keeps the Domain independent from frameworks and external technologies.
- Prevents business logic from becoming coupled to database or API implementation details.
- Makes the system easier to maintain, test, and extend.
- Ensures that dependencies point toward the core business logic.

## 3. Feature-Based Organization (Vertical Slice Architecture)

**Decision:**

Organize Application functionality by business feature rather than placing all commands, handlers, and validators in global technical folders.

For example:

```text
Features/
├── Authentication/
│   ├── Commands/
│   └── Queries/
├── Campaigns/
│   ├── Commands/
│   └── Queries/
└── Categories/
    ├── Commands/
    └── Queries/
```

**Rationale:**

- Keeps related use cases close to their business feature.
- Makes feature-specific logic easier to locate.
- Reduces navigation across unrelated technical folders.
- Allows individual features to evolve with less impact on others.

**Trade-off:**

Grouping Commands and Queries inside each feature is a hybrid organization rather than placing every use case in a completely independent vertical slice. It preserves feature cohesion while maintaining consistency across the project.

## 4. CQRS with MediatR

**Decision:**

Separate write operations (Commands) from read operations (Queries), and use MediatR to dispatch requests to their respective handlers.

**Rationale:**

- **Clear Responsibilities:** Commands modify system state, while Queries retrieve data.
- **Maintainability:** Each operation has its own focused handler.
- **Extensibility:** MediatR supports pipeline behaviors for cross-cutting concerns.
- **Reduced Controller Complexity:** Controllers delegate application operations instead of containing business logic.

## 5. Domain-Driven Design Principles

**Decision:**

Keep business rules and domain behavior inside the Domain layer rather than placing them in controllers or infrastructure services.

**Rationale:**

- Centralizes business rules.
- Prevents duplicated business logic.
- Ensures entities protect their own invariants.
- Keeps business behavior independent of technical implementation details.

## 6. Factory Methods for Entity Creation

**Decision:**

Use controlled factory methods such as `Category.Create()` and `Campaign.Create()` instead of exposing unrestricted entity construction.

**Rationale:**

- Ensures entities are created in valid states.
- Centralizes domain validation.
- Prevents invalid objects from being created through unrestricted property assignment.
- Provides a consistent creation process.

## 7. Encapsulation in Domain Entities

**Decision:**

Use private setters and controlled domain methods instead of exposing public setters for entity properties.

**Rationale:**

- Prevents arbitrary external state modification.
- Ensures changes pass through business rules.
- Protects domain consistency.
- Makes state transitions explicit and easier to understand.

## 8. Value Objects

**Decision:**

Represent concepts defined by their values rather than unique identity as Value Objects.

For example, `Money` encapsulates monetary values and their associated currency.

**Rationale:**

- Encapsulates related values and validation rules.
- Avoids unnecessary entity identity.
- Encourages immutability and consistency.
- Keeps related business rules close to the data they protect.

## 9. Result Pattern

**Decision:**

Use the Result Pattern to represent successful and failed application operations explicitly instead of relying on exceptions for expected failures.

**Rationale:**

- Separates expected business failures from unexpected system exceptions.
- Makes operation outcomes explicit in method return types.
- Avoids using exceptions for normal application flow.
- Supports consistent error handling across handlers and controllers.

## 10. Centralized Error Definitions

**Decision:**

Define reusable error codes, messages, and error types in dedicated error classes instead of repeatedly creating error definitions throughout the codebase.

**Rationale:**

- Avoids scattering error codes and messages across handlers.
- Ensures consistent error definitions.
- Makes errors easier to locate, maintain, and update.
- Provides a centralized source for identifying and handling failures.

## 11. Separation of Domain Errors and Application Errors

**Decision:**

Maintain separate error definitions for the Domain and Application layers.

Domain errors represent violations of business rules and domain invariants, while Application errors represent failures related to application use cases and workflows.

**Rationale:**

- **Separation of Responsibilities:** Each layer owns the errors related to its responsibilities.
- **Dependency Direction:** Prevents the Domain layer from depending on Application-specific concepts.
- **Domain Independence:** Keeps the Domain focused on business rules.
- **Clear Error Ownership:** Makes it easier to identify where an error originates.
- **Maintainability:** Simplifies error management as the application grows.

## 12. ErrorType-to-HTTP Status Mapping

**Decision:**

Map application error types to HTTP status codes through a centralized API-level mechanism.

**Rationale:**

- Keeps HTTP-specific concerns out of Domain and Application.
- Ensures similar errors produce consistent HTTP responses.
- Avoids duplicating status-code mapping logic across controllers.
- Makes API error handling easier to maintain.

## 13. Result Extension Methods Instead of a BaseController

**Decision:**

Use extension methods to convert `Result` and `Result<T>` objects into `IActionResult` responses.

**Rationale:**

- Avoids requiring controllers to inherit from a shared base controller.
- Keeps response-mapping logic reusable and centralized.
- Reduces duplication.
- Avoids introducing an unnecessary inheritance dependency.

## 14. MediatR Validation Pipeline Behavior

**Decision:**

Implement a generic `ValidationBehavior<TRequest, TResponse>` using FluentValidation to validate requests before their handlers execute.

**Rationale:**

- Centralizes request validation.
- Keeps handlers focused on application operations.
- Ensures invalid requests are rejected consistently.
- Allows validators to be added without modifying the pipeline implementation.

## 15. Separation of Input Validation from Business Rules

**Decision:**

Use FluentValidation for request-level input validation while keeping business invariants inside the Domain layer and application workflow checks inside the appropriate handlers.

**Rationale:**

- Separates input validation from business rules.
- Prevents unnecessary duplication.
- Ensures domain invariants remain protected regardless of where an entity is used.
- Keeps validation responsibilities clear.

## 16. Dependency Injection Registration

**Decision:**

Register Application and Infrastructure services through separate dependency injection extension methods.

**Rationale:**

- Keeps service registration organized within the layer that owns the services.
- Prevents `Program.cs` from becoming overloaded with implementation details.
- Keeps the composition root cleaner.
- Simplifies adding or changing services.

## 17. Entity Framework Core Configuration Classes

**Decision:**

Use separate `IEntityTypeConfiguration<TEntity>` classes for database mapping and register configurations through `ApplyConfigurationsFromAssembly()`.

**Rationale:**

- Keeps database mapping separate from domain entity definitions.
- Avoids cluttering entities with persistence-specific configuration.
- Organizes mapping rules by entity.
- Makes database configuration easier to maintain and extend.

## 18. Repository and Unit of Work Patterns

**Decision:**

Define repository abstractions in Application, implement them in Infrastructure, and use Unit of Work to coordinate persistence operations.

**Rationale:**

- Keeps Application logic independent of concrete persistence implementations.
- Provides a consistent abstraction for accessing and modifying domain entities.
- Coordinates related changes within a persistence operation.
- Makes persistence implementation easier to modify.

## 19. Soft Delete

**Decision:**

Use soft deletion through `ISoftDeletable`, `SoftDeleteInterceptor`, and EF Core global query filters.

**Rationale:**

- Preserves records instead of permanently deleting them.
- Supports auditing and potential recovery.
- Prevents deleted records from appearing in normal queries.
- Centralizes deletion behavior instead of implementing it separately in every repository operation.

## 20. TimeProvider for Time Management

**Decision:**

Use the .NET `TimeProvider` abstraction instead of directly calling `DateTime.UtcNow` in time-dependent application and domain workflows.

**Rationale:**

- Makes time-dependent behavior easier to test.
- Allows controlled time in unit tests.
- Avoids coupling business logic to the system clock.
- Provides a consistent approach to retrieving UTC timestamps.

## 21. Optimistic Concurrency with RowVersion

**Decision:**

Use SQL Server `RowVersion` as a concurrency token for entities that require concurrency protection.

**Rationale:**

- Detects conflicting updates made by multiple users.
- Prevents one user's changes from silently overwriting another user's changes.
- Allows concurrency conflicts to be handled explicitly.
- Supports safer updates in concurrent environments.

## 22. ASP.NET Core Identity in Infrastructure

**Decision:**

Keep ASP.NET Core Identity implementation in Infrastructure rather than making the Domain layer depend on Identity framework types.

**Rationale:**

- Prevents the Domain layer from depending on an external authentication framework.
- Keeps authentication implementation details within the infrastructure boundary.
- Allows the authentication implementation to change without redesigning the Domain model.

## 23. Separate Domain User References from Identity Implementation

**Decision:**

Keep user references in the Domain model as `Guid` identifiers rather than referencing the Infrastructure Identity user class.

**Rationale:**

- Maintains independence between Domain and ASP.NET Core Identity.
- Avoids introducing infrastructure dependencies into business entities.
- Keeps user-related business references simple and technology-independent.

## 24. Refresh Token Rotation

**Decision:**

Use refresh token rotation, store hashed refresh tokens, and replace the old token when a new one is issued.

**Rationale:**

- Reduces the risk associated with storing or exposing raw refresh tokens.
- Limits the usefulness of previously issued tokens after rotation.
- Supports better session security and token lifecycle management.

## 25. Strongly Typed Options and Startup Validation

**Decision:**

Represent configuration sections using dedicated Options classes such as `JwtOptions`, `SeedAdminOptions`, and `DonationOptions`.

Validate required configuration values during application startup.

**Rationale:**

- Provides strongly typed access to configuration.
- Avoids scattering configuration keys throughout the application.
- Detects missing or invalid configuration early.
- Helps prevent the application from starting with invalid required settings.

## 26. Separation of API and Application Responsibilities

**Decision:**

Keep controllers responsible for handling HTTP requests and responses, while delegating application operations to MediatR handlers.

**Rationale:**

- Keeps controllers thin and focused on the API boundary.
- Prevents application logic from becoming coupled to ASP.NET Core.
- Makes application operations easier to test.
- Supports reuse of application operations from different entry points.

## 27. Unit Testing Strategy

**Decision:**

Use xUnit, Moq, and FluentAssertions to test domain and application behavior independently of external infrastructure.

Organize tests by the component being tested, separating Domain tests from Application tests.

**Rationale:**

- **xUnit:** Provides the testing framework.
- **Moq:** Allows external dependencies to be mocked.
- **FluentAssertions:** Makes test assertions more readable.
- **AAA Pattern:** Organizes tests into Arrange, Act, and Assert sections.
- **Isolation:** Allows domain rules and application workflows to be tested without requiring a live database.
- **Maintainability:** Keeps tests organized around domain concepts and application features.

The testing strategy focuses on business rules, validation, handlers, and pipeline behavior rather than testing framework internals or simple property getters.

---

# Testing

The solution contains a dedicated `DonationHub.UnitTests` project.

The tests are organized into:

```text
DonationHub.UnitTests/
├── Abstractions/
├── Factories/
├── Application.Tests/
│   ├── Authentication/
│   ├── Behaviors/
│   └── Campaigns/
└── Domain.Tests/
    ├── Campaigns/
    └── Categories/
```

## Testing Frameworks

- **xUnit:** Unit testing framework.
- **Moq:** Mocking dependencies such as repositories, Unit of Work, and TimeProvider.
- **FluentAssertions:** Expressive assertions.
- **Test Data Factories:** Reusable test data creation.

## Running Tests

From the solution root:

```bash
dotnet test DonationHub.UnitTests/DonationHub.UnitTests.csproj
```

To build the entire solution:

```bash
dotnet build DonationHub.slnx
```

The unit tests cover scenarios such as:

- Campaign domain validation and state transitions.
- Category deletion business rules.
- Campaign progress and remaining days calculations.
- Request validation.
- Campaign creation and update handlers.
- Authentication-related handler behavior.
- Validation pipeline behavior.
- Error handling and concurrency-related application outcomes.

---

# Sprint Contents

## Sprint 1 — Foundation, Identity, and Categories

- Established the Clean Architecture solution structure.
- Configured project dependencies and dependency injection.
- Integrated SQL Server and Entity Framework Core.
- Implemented ASP.NET Core Identity integration.
- Added user registration and login.
- Implemented JWT access tokens and refresh token management.
- Added logout and current-user operations.
- Implemented role-based authorization.
- Added administrative staff account creation.
- Implemented bilingual category management.
- Configured database migrations and default data seeding.
- Added API documentation and authentication support.

## Sprint 2 — Application Features and Testing

- Expanded the application feature structure.
- Implemented CQRS with MediatR.
- Added campaign management commands and queries.
- Implemented campaign creation, updates, deletion, and banner operations.
- Added campaign retrieval and completed campaign queries.
- Enhanced domain business rules and validation.
- Introduced centralized application validation through FluentValidation and MediatR pipeline behaviors.
- Improved application error handling and Result Pattern usage.
- Added optimistic concurrency handling for campaign updates.
- Expanded reusable test data factories.
- Added unit tests for domain entities, validators, handlers, and pipeline behaviors.
- Reviewed and verified database migration consistency.

---

**Note:** This README describes the current architectural organization and documented development scope. Features and integrations that are still under development should not be considered production-ready solely because their domain entities or supporting infrastructure components exist.

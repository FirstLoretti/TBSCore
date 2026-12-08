[![CI](https://github.com/FirstLoretti/TBSCore/actions/workflows/ci.yml/badge.svg)](https://github.com/FirstLoretti/TBSCore/actions/workflows/ci.yml)

# TBSCore — Turn-Based Strategy Game Backend Engine

Backend engine for a turn-based grand strategy game (inspired by *Total War*), built with **ASP.NET Core (.NET 10)**, **Clean Architecture**, **Domain-Driven Design (DDD)**, and **CQRS**.

## Architecture

```mermaid
flowchart TB
    Client([HTTP Client / Scalar OpenAPI])

    subgraph WebApi["TBSCore.WebApi (Presentation)"]
        Controllers["Thin REST Controllers"]
        Middleware["GlobalExceptionHandler & Serilog"]
        Auth["JWT Bearer Auth"]
    end

    subgraph Application["TBSCore.Application (Use Cases)"]
        MediatR["MediatR Pipeline (Logging & Validation)"]
        Handlers["CQRS Command, Query & Event Handlers"]
        Interfaces["Repository & Security Abstractions"]
    end

    subgraph Domain["TBSCore.Domain (Core Business Logic)"]
        Aggregates["Controller-Agnostic Rich Aggregates (Player / AI)<br/>Campaign, Faction, City (Buildings),<br/>Army (Units), Diplomacy (Relations & Offers)"]
        Events["Domain Events (AggregateRoot)"]
        Services["Domain Services<br/>(WorldInitializer, AutoBattle, StatsCalculator)"]
        Primitives["Domain Primitives<br/>(Strongly-Typed IDs, Domain Errors & Result)"]
        Configs["Data-Driven Catalogs & Presets (JSON)"]

        subgraph AIEngine["Modular Utility AI Engine"]
            Orchestrator["AiTurnOrchestrator"]
            Weights["Pre-Cached Personalities & Weights"]

            subgraph Modules["Decoupled Decision Modules"]
                Constructor["AiConstructor"]
                Recruiter["AiRecruiter"]
                Diplomat["AiDiplomacy"]
            end

            Orchestrator --> Modules
            Weights -.->|tunes utility| Modules
        end
    end

    subgraph Infrastructure["TBSCore.Infrastructure (Persistence & Security)"]
        EFCore["EF Core + AppDbContext + UnitOfWork"]
        Repositories["Aggregate-Root Repositories (Tracking / No-Tracking)"]
        Indexes["Composite & Single DB Indexes"]
        Security["JwtTokenProvider, RefreshTokenGenerator & PasswordHasher"]
    end

    DB[(PostgreSQL 15)]

    Client -->|HTTP / REST| Middleware
    Middleware --> Auth --> Controllers
    Controllers -->|Commands / Queries| MediatR
    MediatR --> Handlers
    Handlers --> Aggregates
    Handlers --> Services
    Handlers --> Orchestrator
    Aggregates -->|raises| Events
    Services --> Aggregates
    Orchestrator --> Aggregates
    Configs -.->|configures| Services
    Configs -.->|initializes| Weights
    Handlers -.->|uses interfaces| Interfaces
    Infrastructure -.->|implements| Interfaces
    EFCore --> Repositories --> Indexes --> DB
```

## Architecture Highlights

- **Controller-Agnostic Rich Aggregates (DDD):** Core entities (`Campaign`, `Faction`, `City`, `Army`, `Diplomacy`) enforce business invariants and encapsulate child entities (`Units`, `Buildings`), remaining completely agnostic to whether actions are triggered by a player or an AI agent.
- **In-Memory AI Simulation with Incremental Context Refresh (Zero N+1):** At the end of a turn, the campaign snapshot is batch-loaded once into `CampaignWorldState`. `AiTurnOrchestrator` and its decoupled utility modules (`AiConstructor`, `AiRecruiter`, `AiDiplomacy`) execute all decisions purely in memory, while `RefreshFactionContext` incrementally recomputes faction metrics (`CitiesCount`, `MilitaryPower`) after each faction's turn so subsequent AI agents react to up-to-date world state within a single atomic transaction.
- **Synchronous Domain Events:** Aggregates raise domain events (`AggregateRoot`) dispatched via MediatR within the same ACID transaction before `SaveChangesAsync`, ensuring immediate state consistency across aggregates (e.g., economy income and construction refunds).
- **Fail-Fast Configuration Validation:** Game balance, unit/building catalogs, and AI personality weights are externalized into JSON (`FrozenDictionary` catalogs) and strictly validated at startup (`required` + `UnmappedMemberHandling.Disallow`), failing fast on any schema mismatch.
- **Authentication & RFC 7807 Error Handling:** JWT Bearer authentication with **Refresh Token Rotation** and token reuse detection; Result Pattern mapped cleanly to RFC 7807 `ProblemDetails` alongside structured **Serilog** logging with sensitive data redaction.
- **97% Line / 91.1% Branch Test Coverage (199 Tests):** Pragmatic test pyramid powered by the **Object Mother** pattern (`TestData`) - exhaustive unit tests across the entire domain and application logic, paired with a single happy-path integration/E2E test per handler and API endpoint against a shared **PostgreSQL Testcontainer** (`ICollectionFixture` + `WebApplicationFactory`) reset between tests via **Respawn**.

![Code Coverage Report](docs/coverage-report.jpg)

## Tech Stack

- **Platform & Web:** .NET 10, ASP.NET Core Web API, Scalar (OpenAPI)
- **Architecture & Patterns:** Clean Architecture, DDD, CQRS, MediatR, Result Pattern, Domain Events, Strongly-Typed IDs, Utility AI, Repository & Unit of Work
- **Database & ORM:** PostgreSQL 15, Entity Framework Core, Npgsql
- **Validation & Logging:** FluentValidation, Serilog
- **Security:** JWT Bearer, BCrypt.Net
- **Testing & DevOps:** xUnit, FluentAssertions, NSubstitute, Testcontainers, WebApplicationFactory, Respawn, Docker

## Getting Started

1. **Start PostgreSQL:**
   ```bash
   docker compose up -d
   ```

2. **Run Web API**
   ```bash
   dotnet run --project src/TBSCore.WebApi
   ```

3. **Open Scalar API UI:**
   `http://localhost:5273/scalar/v1`

## Roadmap (v2.0)

- **Resource-Based Authorization:** Introduce `CampaignParticipant` and a MediatR `AuthorizationBehavior` to enforce per-faction ownership in multiplayer sessions without polluting domain entities.
- **Real-Time Notifications:** Integrate **SignalR** to push turn completion, combat outcomes, and diplomacy offers to connected clients in real time.
- **Optimistic Concurrency & Campaign Snapshots:** Add PostgreSQL xmin optimistic concurrency tokens across all aggregates and a dedicated read-only snapshot endpoint for full UI state initialization.
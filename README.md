# .NET Clean Code Boilerplate

A professional-grade .NET reference project demonstrating **Clean Architecture**, **Domain-Driven Design (DDD)**, and **CQRS** patterns for building maintainable, scalable, and testable applications.

## 🎯 What This Project Does

This is a **technical boilerplate repository** designed to showcase industry best practices for .NET application architecture. It provides a production-ready template with properly layered code, comprehensive test coverage, and clear separation of concerns—perfect for use as a reference or starting point for new enterprise .NET projects.

## ✨ Why Use This Boilerplate?

- **Clean Architecture** - Properly layered solution (Domain → Application → Infrastructure → API)
- **Domain-Driven Design** - DDD patterns including aggregates, entities, value objects, and domain events
- **CQRS Pattern** - Command Query Responsibility Segregation with MediatR for clean separation
- **Event Sourcing** - Marten-based event store with PostgreSQL for event-driven architectures
- **Comprehensive Testing** - Unit and integration test examples demonstrating CQRS testing patterns
- **Production-Ready Structure** - Standardized response handling, validation, logging, and error management
- **Docker Integration** - Local development environment with Docker Compose (PostgreSQL included)
- **Code Quality** - Roslyn analyzers (`Microsoft.CodeAnalysis.NetAnalyzers`) and AsyncFixer for consistent code standards

## 🚀 Quick Start

### Prerequisites

- **.NET 10 SDK** or later ([download](https://dotnet.microsoft.com/download))
- **Docker & Docker Compose** (for local PostgreSQL with event store)
- A code editor (Visual Studio, VS Code, or Rider)

### Installation & Setup

1. **Clone the repository:**
   ```bash
   git clone <repository-url>
   cd DotnetCleanCodeBoilerplate
   ```

2. **Restore packages:**
   ```bash
   dotnet restore
   ```

3. **Start the local development environment:**
   ```bash
   docker-compose up -d
   ```

4. **Build the solution:**
   ```bash
   dotnet build
   ```

5. **Run tests to verify setup:**
   ```bash
   dotnet test
   ```

### Project Structure

```
DotnetCleanCodeBoilerplate/
├── src/
│   ├── Service.Domain/              # Domain layer - core business logic, entities, aggregates
│   ├── Service.Application/         # Application layer - CQRS handlers, DTOs, use cases
│   ├── Service.Infrastructure/      # Infrastructure layer - persistence, event store, DI setup
│   └── Service.API/                 # API layer - HTTP endpoints, minimal API
├── tests/
│   ├── Service.Domain.Tests/        # Unit tests for domain logic
│   ├── Service.Application.Tests/   # Integration tests for CQRS handlers
│   ├── Service.Infrastructure.Tests/ # Integration tests for persistence and event store
│   └── Service.API.Tests/           # Integration tests for API endpoints
├── .github/
│   ├── agent.md            # Agent identity and responsibilities
│   ├── project.md          # Project context and decisions
│   ├── user_preference.md  # Development standards and conventions
│   ├── memories/           # Work logs and architectural decisions
│   └── prompts/            # Reusable AI prompts for development
├── docker-compose.yml      # Local PostgreSQL + event store
└── README.md               # This file
```

## 📚 Architecture Overview

### Layered Architecture

```
┌─────────────────────────────┐
│     API Layer               │  HTTP endpoints, Minimal API
├─────────────────────────────┤
│   Application Layer         │  CQRS, DTOs, Use Cases
├─────────────────────────────┤
│   Infrastructure Layer      │  Database, Event Store, DI
├─────────────────────────────┤
│     Domain Layer            │  Entities, Aggregates, Value Objects
└─────────────────────────────┘
```

### Key Patterns Used

- **CQRS**: Commands modify state, Queries retrieve data (handled by MediatR)
- **DDD**: Aggregates, entities, value objects, and domain events
- **Event Sourcing**: Marten event store for event-driven workflows
- **Repository Pattern**: Domain-driven persistence abstractions
- **Result<T> Pattern**: Standardized API response wrapper for success/error handling

### Technology Stack

| Layer | Technology | Purpose |
|-------|-----------|---------|
| API | Minimal API (.NET) | Lightweight HTTP framework |
| CQRS | MediatR | Command/Query dispatching |
| Domain Events | Marten | Event sourcing foundation |
| Data | Entity Framework Core | ORM for repositories |
| Event Store | Marten | PostgreSQL-based event store |
| Validation | FluentValidation | Business rule validation |
| Mapping | AutoMapper | DTO ↔ Entity mapping |
| Testing | xUnit + Moq | Unit and integration tests |
| Analysis | Roslyn `NetAnalyzers`, AsyncFixer | Code quality enforcement |

## 💻 Usage Examples

### Running the Application

```bash
dotnet run --project src/Service.API
```

The API will be available at `https://localhost:7279` or `http://localhost:5238`. In the
Development environment, this also opens the Swagger UI at `/swagger`, which reads the
OpenAPI document generated at `/openapi/v1.json`.

### Running Tests

```bash
# Run all tests
dotnet test

# Run specific project tests
dotnet test tests/Service.Domain.Tests

# Run with coverage
dotnet test /p:CollectCoverage=true
```

### Stopping Local Development Environment

```bash
docker-compose down
```

## 📖 Documentation

For more detailed information, see:

- [.github/project.md](.github/project.md) - Project context and technical decisions
- [.github/user_preference.md](.github/user_preference.md) - Development standards and code conventions

## 🤝 Contributing

We welcome contributions! A dedicated `CONTRIBUTING.md` is planned; in the meantime, please
follow the development setup, code style, and testing conventions documented in
[.github/user_preference.md](.github/user_preference.md) before opening a pull request.

## 📝 Development Standards

This project enforces consistent code quality through:

- **Code Quality**: Roslyn analyzers (`Microsoft.CodeAnalysis.NetAnalyzers`) and AsyncFixer
- **Naming**: PascalCase for public members, camelCase for private/locals
- **Comments**: Self-documenting code with XML docs on public contracts only
- **Testing**: Unit tests (domain logic) + integration tests (CQRS handlers)
- **Async/Await**: Consistent async patterns; no `.Result` or `.Wait()`

See [.github/user_preference.md](.github/user_preference.md) for complete conventions.

## 🐛 Support & Help

For issues or questions:

1. **Check existing documentation** - A dedicated `ARCHITECTURE.md` is planned; in the meantime,
   see the architectural decision records in [.github/memories](.github/memories)
2. **Review test examples** - Look at test projects for usage patterns
3. **Check GitHub Issues** - Search for similar issues
4. **Reference code patterns** - Browse the Domain, Application, and Infrastructure layers

## 📋 License

This project is provided as a reference boilerplate. A `LICENSE` file is planned; until it is
added, no specific license is granted.

## 👤 Maintainers

This is a technical reference project maintained by the development team. For questions about
architecture or design patterns, refer to the [.github/memories](.github/memories) directory
for architectural decision records (a dedicated `ARCHITECTURE.md` is planned).

---

**Getting Started?** Begin with the [Quick Start](#-quick-start) section above, then explore the test projects to understand CQRS and DDD patterns in action.

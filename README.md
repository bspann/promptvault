# PromptVault

A production-ready .NET 10 API for storing, versioning, and organizing AI prompts.

**This is the companion repository for the blog series: [Clean Architecture in .NET 10: A Practical Guide](https://dev.to/spanntechwizard/clean-architecture-in-net-10-why-your-code-turns-into-spaghetti-and-how-to-prevent-it-3cam)**

[![.NET](https://img.shields.io/badge/.NET-10.0-512BD4)](https://dotnet.microsoft.com/)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)
[![Build](https://github.com/yourname/promptvault/actions/workflows/build.yml/badge.svg)](https://github.com/yourname/promptvault/actions)

---

## What Is This?

PromptVault is a REST API that lets you:
- 📝 **Store prompts** with metadata (title, model type, tags)
- 🔄 **Track versions** automatically when content changes
- 📁 **Organize into collections** (like folders for your prompts)
- 🔍 **Search** by content or tags

More importantly, it demonstrates **Clean Architecture** patterns in a real, runnable application—not just code snippets.

---

## Blog Series

This repo follows along with a 7-part blog series:

| Part | Topic | Branch |
|------|-------|--------|
| 0 | [Introduction: Why Your Code Turns Into Spaghetti](https://dev.to/spanntechwizard/clean-architecture-in-net-10-why-your-code-turns-into-spaghetti-and-how-to-prevent-it-3cam) | `main` (this branch) |
| 1 | [The Setup](#) | `part-1-setup` |
| 2 | [The Domain Layer](#) | `part-2-domain` |
| 3 | [The Application Layer](#) | `part-3-application` |
| 4 | [The Infrastructure Layer](#) | `part-4-infrastructure` |
| 5 | [The API Layer](#) | `part-5-api` |
| 6 | [Production Polish](#) | `part-6-production` |
| 7 | [Testing](#) | `part-7-testing` |

Each branch represents the state of the code at the end of that part. `main` is the complete application.

---

## Quick Start

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [SQL Server](https://www.microsoft.com/sql-server) (LocalDB, Docker, or full installation)
- Optional: [Docker](https://www.docker.com/) for containerized database

### Clone and Run

```bash
# Clone the repo
git clone https://github.com/yourname/promptvault.git
cd promptvault

# Restore dependencies
dotnet restore

# Update connection string in appsettings.json (or use Docker)
# Default: Server=localhost;Database=PromptVault;Trusted_Connection=True;

# Run database migrations
dotnet ef database update --project src/PromptVault.Infrastructure --startup-project src/PromptVault.API

# Run the API
dotnet run --project src/PromptVault.API
```

Open https://localhost:5001/swagger to see the API documentation.

### Using Docker (Recommended)

```bash
# Start SQL Server in Docker
docker compose up -d

# Run migrations
dotnet ef database update --project src/PromptVault.Infrastructure --startup-project src/PromptVault.API

# Run the API
dotnet run --project src/PromptVault.API
```

---

## Project Structure

```
PromptVault/
├── src/
│   ├── PromptVault.Domain/           # Entities, Value Objects, Business Rules
│   ├── PromptVault.Application/      # Commands, Queries, Handlers, DTOs
│   ├── PromptVault.Infrastructure/   # EF Core, Repositories, External Services
│   └── PromptVault.API/              # Controllers, Middleware, Startup
│
├── tests/
│   ├── PromptVault.UnitTests/        # Domain + Handler unit tests
│   └── PromptVault.IntegrationTests/ # Full API integration tests
│
├── docs/                              # Additional documentation
├── docker-compose.yml                 # Local development database
└── PromptVault.sln
```

### Layer Responsibilities

| Layer | Depends On | Contains |
|-------|------------|----------|
| **Domain** | Nothing | Entities, Value Objects, Domain logic |
| **Application** | Domain | Commands, Queries, Handlers, Interfaces |
| **Infrastructure** | Domain, Application | EF Core, Repository implementations |
| **API** | Application, Infrastructure | Controllers, DI setup, Middleware |

---

## API Endpoints

### Prompts

| Method | Endpoint | Description |
|--------|----------|-------------|
| `GET` | `/api/prompts` | List/search prompts |
| `GET` | `/api/prompts/{id}` | Get prompt by ID |
| `POST` | `/api/prompts` | Create a prompt |
| `PUT` | `/api/prompts/{id}` | Update a prompt |
| `DELETE` | `/api/prompts/{id}` | Delete a prompt |

### Collections

| Method | Endpoint | Description |
|--------|----------|-------------|
| `GET` | `/api/collections` | List collections |
| `GET` | `/api/collections/{id}` | Get collection with prompts |
| `POST` | `/api/collections` | Create a collection |
| `PUT` | `/api/collections/{id}` | Update a collection |
| `POST` | `/api/collections/{id}/prompts` | Add prompt to collection |

### Example: Create a Prompt

```bash
curl -X POST https://localhost:5001/api/prompts \
  -H "Content-Type: application/json" \
  -d '{
    "title": "Code Review Assistant",
    "content": "You are a senior developer reviewing code. Focus on bugs, performance, and readability.",
    "modelType": "gpt-4",
    "tags": ["code-review", "development"]
  }'
```

---

## Running Tests

```bash
# All tests
dotnet test

# Unit tests only
dotnet test tests/PromptVault.UnitTests

# Integration tests only (requires database)
dotnet test tests/PromptVault.IntegrationTests

# With coverage report
dotnet test --collect:"XPlat Code Coverage"
```

---

## Key Patterns Demonstrated

### Clean Architecture
- Dependency Inversion (interfaces in Application, implementations in Infrastructure)
- Separation of Concerns (each layer has one job)
- Testable Design (mock repositories, not databases)

### CQRS with MediatR
- Commands for write operations
- Queries for read operations
- Pipeline behaviors for cross-cutting concerns

### Domain-Driven Design (Lite)
- Entities with behavior (not anemic data bags)
- Value objects for domain concepts
- Encapsulated business rules

### Production Patterns
- Result pattern for error handling
- FluentValidation with MediatR pipeline
- Structured logging with Serilog
- Health checks

---

## Configuration

### appsettings.json

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=PromptVault;Trusted_Connection=True;TrustServerCertificate=True;"
  },
  "Caching": {
    "Enabled": true,
    "DefaultDurationMinutes": 5
  }
}
```

### Environment Variables

| Variable | Description | Default |
|----------|-------------|---------|
| `ConnectionStrings__DefaultConnection` | SQL Server connection string | (see appsettings.json) |
| `ASPNETCORE_ENVIRONMENT` | Environment name | `Development` |

---

## Contributing

This is an educational repository. Contributions that improve clarity or fix bugs are welcome!

1. Fork the repository
2. Create a feature branch (`git checkout -b fix/typo-in-readme`)
3. Commit your changes
4. Push to your fork
5. Open a Pull Request

See [CONTRIBUTING.md](CONTRIBUTING.md) for details.

---

## FAQ

**Q: Why so many projects for a simple API?**

A: Each project enforces architectural boundaries at compile time. You can't accidentally add EF Core references to the Domain project if they're separate. For small projects, this is overhead—we use it here for teaching purposes.

**Q: Can I use this as a template for my own projects?**

A: Yes! That's the point. Clone it, rename it, delete what you don't need.

**Q: Why MediatR instead of just service classes?**

A: MediatR provides a consistent pattern for commands/queries and enables pipeline behaviors (validation, logging) without modifying handlers. For small apps, services work fine too—we show that alternative in the blog.

**Q: The tests use a real database. Isn't that slow?**

A: Integration tests use Testcontainers to spin up a real SQL Server in Docker. It's slower than mocks but catches real bugs. Unit tests use mocks and run instantly.

---

## License

MIT License. See [LICENSE](LICENSE) for details.

---

## Acknowledgments

- [Clean Architecture](https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html) by Robert C. Martin
- [MediatR](https://github.com/jbogard/MediatR) by Jimmy Bogard
- [FluentValidation](https://fluentvalidation.net/) by Jeremy Skinner

---

*Built with ☕ and Clean Architecture*

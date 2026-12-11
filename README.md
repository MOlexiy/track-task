# TrackTask — Engineering Project & Task Tracker API

Backend architecture prototype for an engineering task tracker built with **.NET 8**, **ASP.NET Core Web API**, **PostgreSQL 16**, **Entity Framework Core 8**, and **Swagger / OpenAPI**, following **Clean Architecture** and **SOLID** principles.

> **Scope note:** The **Infrastructure layer** (PostgreSQL schema, Fluent API configurations, EF Core migrations, deterministic seed data, repositories, Unit of Work, mocked file storage, and DI wiring) is **fully implemented**. The **Application services** and **API controllers** expose complete contracts, DTOs, validation rules, JWT Bearer security definitions, and OpenAPI documentation while intentionally omitting business-logic implementations (endpoints return RFC 7807 `501 Not Implemented`).

---

## Quick Start (Docker Compose — Recommended)

### Prerequisites
- [Docker Desktop](https://www.docker.com/products/docker-desktop/) (with Docker Compose v2)

### Run
```bash
docker compose up --build
```

On startup, the API container automatically:
1. Waits for PostgreSQL to pass its health check.
2. Applies the `InitialCreate` EF Core migration (`Database.MigrateAsync()`).
3. Seeds realistic engineering sample data (users, projects, memberships, tasks, drawing attachments, and comments) if the database is empty.

### Endpoints
- **Swagger UI:** http://localhost:5080/swagger (root `/` redirects here)
- **OpenAPI JSON:** http://localhost:5080/swagger/v1/swagger.json
- **Health Check (verifies live PostgreSQL connection):** http://localhost:5080/api/v1/health
- **PostgreSQL (host port):** `localhost:5433` (configurable via `POSTGRES_PORT` / `API_PORT` in `.env`)

To stop and remove containers and the database volume:
```bash
docker compose down -v
```

---

## Local Development (Without Docker for API)

### Prerequisites
- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- PostgreSQL 16 (or start only the database via `docker compose up -d postgres`)

### Configure & Run
1. Update `ConnectionStrings:DefaultConnection` in `src/TrackTask.Api/appsettings.json` or set the environment variable:
   ```bash
   export ConnectionStrings__DefaultConnection="Host=localhost;Port=5432;Database=tracktask;Username=postgres;Password=postgres"
   ```
2. Build and run:
   ```bash
   dotnet restore
   dotnet run --project src/TrackTask.Api
   ```
3. Open http://localhost:5000/swagger.

### EF Core CLI Commands
A design-time `AppDbContextFactory` is included so `dotnet ef` works without starting the web host:
```bash
# Add a new migration
dotnet ef migrations add <MigrationName> --project src/TrackTask.Infrastructure --output-dir Persistence/Migrations

# Apply migrations manually
dotnet ef database update --project src/TrackTask.Infrastructure
```

---

## Architectural Decisions

### 1. Clean Architecture & Dependency Direction
```
TrackTask.Api  ──────────────►  TrackTask.Application  ──►  TrackTask.Domain
      │                                  ▲
      │ (Composition Root / DI only)     │ (Implements interfaces)
      └──────────► TrackTask.Infrastructure ┘
```

| Layer | Project | Responsibilities | Dependencies |
| --- | --- | --- | --- |
| **Domain** | `TrackTask.Domain` | Pure entities (`User`, `Project`, `ProjectMember`, `TaskItem`, `TaskAttachment`, `TaskComment`), enums, `BaseEntity`, `IAuditableEntity`. | None |
| **Application** | `TrackTask.Application` | Service interfaces (`IProjectService`, `ITaskService`, `IAttachmentService`, `ICommentService`, `IUserService`), repository & infrastructure abstractions (`I*Repository`, `IUnitOfWork`, `IFileStorageService`), DTOs, pagination & filter contracts. | `Domain` |
| **Infrastructure** | `TrackTask.Infrastructure` | `AppDbContext`, Fluent API entity configurations, EF Core migrations, `DatabaseSeeder`, PostgreSQL repositories, `UnitOfWork`, `MockFileStorageService`, DI registration (`AddInfrastructure`). | `Application`, EF Core, Npgsql |
| **API** | `TrackTask.Api` | REST controllers, JWT Bearer contract, Swashbuckle/OpenAPI setup with XML docs, RFC 7807 `GlobalExceptionHandler`, startup migration/seeding. | `Application`, `Infrastructure` |

### 2. SOLID Principles Applied
- **Single Responsibility (SRP):** Separate `IEntityTypeConfiguration<T>` per entity, focused repositories per aggregate/entity, dedicated extension methods for Swagger and Auth, and a dedicated `GlobalExceptionHandler`.
- **Open/Closed (OCP):** New storage providers (e.g., S3 / Azure Blob) can replace `MockFileStorageService` without changing Application or API code.
- **Interface Segregation (ISP):** Separate, scenario-focused service and repository interfaces instead of a monolithic generic repository or God service.
- **Dependency Inversion (DIP):** `Application` defines `I*Repository`, `IUnitOfWork`, and `IFileStorageService`; `Infrastructure` implements them and wires them via `AddInfrastructure(...)`.

### 3. Database Schema Design (PostgreSQL)

```mermaid
erDiagram
    users ||--o{ project_members : "participates"
    projects ||--o{ project_members : "has"
    users ||--o{ projects : "creates"
    projects ||--o{ tasks : "contains"
    users ||--o{ tasks : "assigned to"
    users ||--o{ tasks : "creates"
    tasks ||--o{ task_attachments : "has"
    users ||--o{ task_attachments : "uploads"
    tasks ||--o{ task_comments : "has"
    users ||--o{ task_comments : "authors"

    users {
        uuid id PK
        varchar email UK
        varchar full_name
        varchar job_title
        boolean is_active
        timestamptz created_at
        timestamptz updated_at
    }
    projects {
        uuid id PK
        varchar code UK
        varchar name
        varchar description
        varchar status
        uuid created_by_id FK
        timestamptz created_at
        timestamptz updated_at
    }
    project_members {
        uuid project_id PK,FK
        uuid user_id PK,FK
        varchar role
        timestamptz joined_at
    }
    tasks {
        uuid id PK
        uuid project_id FK
        varchar title
        varchar description
        varchar status
        varchar priority
        uuid assignee_id FK
        uuid created_by_id FK
        timestamptz deadline
        timestamptz created_at
        timestamptz updated_at
    }
    task_attachments {
        uuid id PK
        uuid task_id FK
        varchar file_name
        varchar content_type
        bigint size_bytes
        varchar storage_key UK
        varchar revision
        varchar description
        uuid uploaded_by_id FK
        timestamptz uploaded_at
    }
    task_comments {
        uuid id PK
        uuid task_id FK
        uuid author_id FK
        varchar body
        timestamptz created_at
        timestamptz updated_at
    }
```

Key PostgreSQL design highlights:
- **Naming:** Explicit `snake_case` tables and columns via Fluent API.
- **Keys & Constraints:** Composite PK `(project_id, user_id)` on `project_members`; unique indexes on `users.email`, `projects.code`, and `task_attachments.storage_key`; `CHECK` constraints (`size_bytes >= 0`, non-empty codes/titles/bodies).
- **Indexes:** Composite index `(project_id, status)` on `tasks` for board/list filtering; indexes on `tasks.assignee_id`, `tasks.deadline`, `project_members.user_id`, `task_attachments.task_id`, and `(task_id, created_at)` on `task_comments` for chronological pagination.
- **Delete Behaviors:** `Cascade` for owned children (`project -> tasks -> attachments/comments`, `project -> members`), `SetNull` for `tasks.assignee_id`, and `Restrict` for audit/creator foreign keys.
- **Enums:** Stored as readable strings (`character varying(32)`) and serialized as strings in JSON (`JsonStringEnumConverter`).

---

## Seeded Test Data Reference

When the app starts against an empty database, `DatabaseSeeder` inserts deterministic IDs for easy testing:

- **Users:**
  - `10000000-0000-0000-0000-000000000001` — Olena Kovalenko (Lead Structural Engineer)
  - `10000000-0000-0000-0000-000000000002` — Dmytro Shevchenko (Senior CAD / BIM Specialist)
  - `10000000-0000-0000-0000-000000000003` — Iryna Bondar (Electrical Systems Engineer)
  - `10000000-0000-0000-0000-000000000004` — Taras Melnyk (QA & Compliance Reviewer)
- **Projects:**
  - `20000000-0000-0000-0000-000000000001` — `BRG-2026` (*Dnipro Cable-Stayed Bridge Retrofit*)
  - `20000000-0000-0000-0000-000000000002` — `SUB-2026` (*Substation 110kV Modernization*)
- **Sample Tasks:** `30000000-0000-0000-0000-000000000001` through `...0005`
- **Sample Drawing Attachments:** `40000000-0000-0000-0000-000000000001` through `...0003`
- **Sample Comments:** `50000000-0000-0000-0000-000000000001` through `...0003`

---

## Frontend API Integration Summary

All details are available interactively in Swagger UI (`/swagger`):
- **Authentication:** `Authorization: Bearer <jwt-token>` required on all `/api/v1/*` endpoints except `GET /api/v1/health`.
- **Pagination:** Collection endpoints accept `?page=1&pageSize=20` and return `PagedResult<T>`.
- **Errors:** Standard RFC 7807 `ProblemDetails` (`400`, `401`, `403`, `404`, `409`, `501`).
- **Endpoint Groups:**
  - `Health`: `GET /api/v1/health`
  - `Users`: `GET /api/v1/users/me`, `GET /api/v1/users`, `GET /api/v1/users/{userId}`
  - `Projects & Members`: CRUD `/api/v1/projects`, member management `/api/v1/projects/{projectId}/members`
  - `Tasks`: List/create `/api/v1/projects/{projectId}/tasks`, CRUD & targeted `PATCH /status`, `PATCH /assignee` on `/api/v1/tasks/{taskId}`
  - `Attachments (metadata)`: List/get/attach/delete on `/api/v1/tasks/{taskId}/attachments`
  - `Comments`: Paginated list/create/edit/delete on `/api/v1/tasks/{taskId}/comments`

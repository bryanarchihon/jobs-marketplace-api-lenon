# JobMarketPlace

A marketplace for outsourcing jobs to subcontractors, backed by a RESTful HTTP API built with .NET 8.

## Problem Statement

The system enables **Customers** to create Jobs and **Contractors** to bid on them via Job Offers. A Customer can then accept a Job Offer, assigning the work to the winning Contractor.

### Domain Model

- **Customer** — First Name, Last Name, ID
- **Contractor** — Business Name, ID, Rating
- **Job** — ID (generated), Start Date, Due Date, Budget, Description, AcceptedBy
- **Job Offer** — A Contractor's bid on a Job with a proposed price

## Architecture

The solution follows **Clean Architecture** with four layers:

| Project | Responsibility |
|---|---|
| `JobMarketPlace.API` | Controllers, middleware, authentication, Swagger |
| `JobMarketPlace.Application` | Services, DTOs, validators (FluentValidation), interfaces |
| `JobMarketPlace.Domain` | Entities and enums (no dependencies) |
| `JobMarketPlace.Infrastructure` | Repositories, EF Core DbContext, LRU cache, data seeding |
| `JobMarketPlace.Tests` | Unit tests (xUnit + Moq) |

### Key Design Decisions

- **Decorator pattern** for caching — `CachedCustomerRepository` / `CachedContractorRepository` wrap in-memory repositories with an LRU cache layer.
- **LRU Cache** — Thread-safe, capacity-based Least Recently Used cache to support scaling to 100,000+ businesses and 10,000,000+ customers.
- **Concurrent data structures** — In-memory repositories use `ConcurrentDictionary` for thread safety.
- **Two-tier persistence** — Configurable via `UseInMemory` flag: in-memory stores for development, PostgreSQL (via EF Core + Npgsql) for production.

---

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- (Optional) [PostgreSQL](https://www.postgresql.org/) — only required if running with database persistence (not implemented)
- (Optional) [Docker](https://www.docker.com/) — for running PostgreSQL in a container

## Getting Started

### 1. Clone the Repository

```bash
git clone <repository-url>
cd JobMarketPlace
```

### 2. Restore Dependencies

```bash
dotnet restore
```

### 3. Build the Solution

```bash
dotnet build
```

### 4. Run the API

```bash
dotnet run --project src/JobMarketPlace.API
```

The API will start at **http://localhost:5023** and automatically open the **Swagger UI** in your browser.

If it doesn't open automatically, navigate to: http://localhost:5023/swagger

---

## Configuration

Configuration files are located in `src/JobMarketPlace.API/`:

### In-Memory Mode (Default — Development)

By default, the application runs with **in-memory persistence** and seeds sample data automatically:

- **1,000 Customers** (random first/last name combinations)
- **200 Contractors** (random business names with ratings)

This is controlled by `appsettings.Development.json`:

```json
{
  "PersistenceSettings": {
    "UseInMemory": true
  },
  "CacheSettings": {
    "Capacity": 10000
  }
}
```

### PostgreSQL Mode (Not Implemented)

To use PostgreSQL, set `UseInMemory` to `false` and provide a connection string:

```json
{
  "PersistenceSettings": {
    "UseInMemory": false
  },
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=marketplace;Username=postgres;Password=postgres"
  }
}
```

#### Running PostgreSQL with Docker (Not Implemented)

```bash
docker run -d \
  --name marketplace-db \
  -e POSTGRES_USER=postgres \
  -e POSTGRES_PASSWORD=postgres \
  -e POSTGRES_DB=marketplace \
  -p 5432:5432 \
  postgres:16
```

Then apply EF Core migrations (if any) or let the application initialize the schema.

---

## Authentication

The API uses **API Key** authentication via the `X-Api-Key` HTTP header.

### Seeded Users

| Name | API Key | Role | Description |
|---|---|---|---|
| Admin User | `admin-api-key-001` | Admin | Full access (create customers, manage all resources) |
| Basic User | `basic-api-key-001` | Basic | Standard access (search customers/contractors, manage jobs) |

### Using the API Key

Include the header in every request:

```
X-Api-Key: admin-api-key-001
```

In **Swagger UI**, endpoints that require authentication show a lock icon. Click **Authorize** and enter your API key to authenticate all requests.

---

## API Endpoints

### Customers

| Method | Endpoint | Auth | Description |
|---|---|---|---|
| `GET` | `/api/v1/customers?search={query}&page=1&pageSize=10` | Basic, Admin | Search customers by ID or partial last name |
| `GET` | `/api/v1/customers/{id}` | Basic, Admin | Get customer by ID |
| `POST` | `/api/v1/customers` | Admin | Create a new customer |

**Search example:**
```
GET /api/v1/customers?search=smi
→ Returns customers whose last name contains "smi" (e.g., Smith, Smithson)
```

### Contractors

| Method | Endpoint | Auth | Description |
|---|---|---|---|
| `GET` | `/api/v1/contractors?search={query}&page=1&pageSize=10` | Basic, Admin | Search contractors by ID or name |
| `GET` | `/api/v1/contractors/{id}` | Basic, Admin | Get contractor by ID |

### Jobs

| Method | Endpoint | Description |
|---|---|---|
| `POST` | `/api/v1/jobs` | Create a new job |
| `GET` | `/api/v1/jobs?page=1&pageSize=10` | List all jobs (paginated) |
| `GET` | `/api/v1/jobs/{id}` | Get job by ID |
| `PUT` | `/api/v1/jobs/{id}` | Update a job |
| `DELETE` | `/api/v1/jobs/{id}` | Delete a job |

### Job Offers

| Method | Endpoint | Description |
|---|---|---|
| `POST` | `/api/v1/joboffer` | Create a job offer (contractor bids on a job) |
| `GET` | `/api/v1/joboffer?jobId={id}` | List offers for a specific job |
| `GET` | `/api/v1/joboffer/{id}` | Get offer by ID |
| `PUT` | `/api/v1/joboffer/{id}/accept` | Accept a job offer (rejects other pending offers) |
| `DELETE` | `/api/v1/joboffer/{id}` | Delete a job offer |

---

## Running Tests

```bash
dotnet test
```

To run with code coverage:

```bash
dotnet test --collect:"XPlat Code Coverage"
```

The test project uses:
- **xUnit** — test framework
- **Moq** — mocking library
- **FluentValidation** — validator testing
- **Coverlet** — code coverage collection

---

## Project Structure

```
JobMarketPlace/
├── JobMarketPlace.sln
└── src/
    ├── JobMarketPlace.API/            # Web API layer
    │   ├── Authentication/            # API key auth, roles, user store
    │   ├── Controllers/               # REST endpoints
    │   ├── Middleware/                 # Auth & exception handling middleware
    │   └── Swagger/                   # Swagger configuration
    ├── JobMarketPlace.Application/    # Business logic layer
    │   ├── DTOs/                      # Request/response data transfer objects
    │   ├── Exceptions/                # Custom exceptions (NotFound, Conflict)
    │   ├── Interfaces/                # Repository & service contracts
    │   ├── Services/                  # Service implementations
    │   └── Validators/                # FluentValidation validators
    ├── JobMarketPlace.Domain/         # Domain layer
    │   ├── Entities/                  # Customer, Contractor, Job, JobOffer
    │   └── Enums/                     # Domain enumerations
    ├── JobMarketPlace.Infrastructure/ # Infrastructure layer
    │   ├── Caching/                   # LRU cache implementation
    │   └── Persistence/               # Repositories, DbContext, data seeder
    └── JobMarketPlace.Tests/          # Unit tests
        ├── Repositories/              # Repository tests
        └── Services/                  # Service tests
```

---

## Scalability Notes

The system is designed to handle **100,000 businesses** and **10,000,000 customers**:

- **LRU Cache** — Configurable capacity (default 10,000) caches frequently accessed Customer and Contractor records by ID, reducing repeated lookups.
- **Indexed search** — PostgreSQL mode uses database indexes on `LastName` (Customers) and `Name` (Contractors) for efficient partial-match queries.
- **Pagination** — All search/list endpoints support `page` and `pageSize` parameters to avoid large result sets.
- **Thread-safe in-memory stores** — `ConcurrentDictionary` ensures safe concurrent access without locking the entire collection.

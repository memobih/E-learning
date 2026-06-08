# E-Learning Enrollment Management System

A production-ready ASP.NET Core Web API built using Clean Architecture, CQRS (Command Query Responsibility Segregation), and Domain-Driven Design (DDD) principles. This system manages course catalogs, learner registrations, and course enrollments with a built-in manager approval workflow, audit logging, and simulation headers for role authorization.

---

## Project Overview

The **E-Learning Enrollment Management System** handles registration, lifecycle events, and compliance auditing for online corporate learning environments:

*   **Courses**: Academic modules containing descriptions, durations, state flags (`IsActive`), and flags indicating whether manager approval is required for enrollment.
*   **Learners**: Student entities uniquely identified by national IDs, structured with email details and department tags.
*   **Enrollments**: A transactional record mapping a Learner to a Course, implementing status state transitions (`PendingApproval`, `Approved`, `Rejected`).
*   **Approval Workflow**: When a course requires approval, enrollment attempts are held in a `PendingApproval` state. Managers can subsequently approve or reject the request, providing validation reasons for rejection.
*   **Audit Logging**: The system automatically captures audit histories of modifications. It tracks the previous state, new state, action name, timestamp, and identity of the actor initiating modifications.
*   **Role Simulation**: Since corporate setups frequently use identity gateways, authorization is simulated using request headers (`X-User-Role`, `X-User-Id`), avoiding full identity setup in local development environments.

---

## Architecture

This project is built using modern architectural patterns designed for scale, maintainability, and loose coupling:

*   **Clean Architecture**: Segregates business rules from database technologies, UI, and external frameworks. The core logic depends only on abstractions, allowing you to swap SQL Server or UI frameworks without touching business code.
*   **CQRS**: Commands (write actions) and Queries (read actions) are separated cleanly. This optimizes queries for read-heavy operations and enforces strict validation and transaction controls for commands.
*   **MediatR**: Implements the mediator pattern to decouple controllers from business handlers, reducing dependencies and keeping controller actions minimal.
*   **Repository Pattern & Unit of Work**: Abstracting EF Core details protects business handlers from querying details. The Unit of Work ensures that multiple repository changes are saved in a single database transaction.
*   **Specification Pattern**: Simplifies database queries by consolidating dynamic filtering, sorting, and pagination logic into reusable query specifications (`ISpecification<T>`).
*   **Result Pattern**: Replaces expensive exception throwing with a strongly typed `Result` or `Result<T>` wrapper, ensuring business failures remain standard control-flow operations rather than system interruptions.
*   **FluentValidation**: Decouples validation logic from use cases. Validation rules are declared class-by-class and automatically verified inside the pipeline.
*   **Global Exception Handling**: All unexpected framework-level exceptions are intercepted in one place, logged, and mapped to a normalized 500 error API structure.

---

## Project Structure

```text
E-Learning/
│
├── src/
│   ├── E-Learning.Domain/           # Enterprise core: Entities, Value Objects, Specs, Enums, Errors
│   │   ├── Entities/                # Course, Learner, Enrollment, AuditLog
│   │   ├── Enums/                   # EnrollmentStatus
│   │   ├── Errors/                  # Centralized module errors (LearnerErrors, etc.)
│   │   ├── Repositories/            # Repository and Unit of Work interfaces
│   │   └── Shared/                  # Result, Error, ValidationError models
│   │
│   ├── E-Learning.Application/      # Business logic: CQRS features, Behaviors, DTOs
│   │   ├── Behaviors/               # Validation, Authorization, UnhandledException behaviors
│   │   ├── DTOs/                    # Output response models
│   │   └── Features/                # Handlers, Commands, Queries, Validators grouped by domain
│   │
│   ├── E-Learning.Infrastructure/   # DB context, Specifications evaluator, Interceptors, Migrations
│   │   ├── Persistence/             # EF Core DbContext, seeders, repository implementations
│   │   └── Specifications/          # Query specification evaluator
│   │
│   └── E-Learning.Api/              # Delivery mechanism: Controllers, Middlewares, Extensions
│       ├── Controllers/             # API Endpoints inheriting ApiControllerBase
│       ├── Middlewares/             # GlobalExceptionMiddleware
│       └── Models/                  # Standard ApiResponse model
│
├── E-Learning.slnx                  # Solution file
└── E-Learning.http                  # HTTP test requests
```

### Layer Responsibilities

1.  **Domain**: Contains all entity definitions, business state rules, interface abstractions, specifications, and the centralized static error definitions catalog. It has zero external dependencies.
2.  **Application**: Defines application use cases (CQRS handlers), validation logic, data mappings, and pipeline behaviors. It depends solely on the Domain layer.
3.  **Infrastructure**: Implements database interactions using EF Core, handles database seed scripts, migrations, and hosts the Audit Logging DbContext Interceptor.
4.  **API**: Configures ASP.NET Core services, registers middleware, parses request headers for simulated authorization, and normalizes output serialization formats.

---

## Features

*   **Course Management**: Create, update, toggle active status, and set approval flags.
*   **Learner Management**: Register learners with unique national identification validation.
*   **Enrollment Requests**: Initiate enrollment requests that evaluate course state and duplicate limits.
*   **Approval Workflow**: Provides transition controls for managers to approve or reject pending requests.
*   **Filtering**: Advanced specifications to filter records by GUIDs, dates, or status values.
*   **Pagination**: Page-by-page rendering with dynamic metadata properties returned in header structures.
*   **Audit Logging**: Interceptors log transactional states, modifications, and user footprints automatically.
*   **Role Simulation**: Simulates role gates using custom header properties.
*   **Validation**: Pipeline-wide automatic command checks using FluentValidation.
*   **Error Handling**: Centralized error catalog and pipeline behaviors that return failures without runtime exceptions.

---

## Database

The project uses **SQL Server LocalDB** or standard SQL Server.

### Creating & Applying Migrations

Run these commands from the root directory:

*   **Create a Migration**:
    ```bash
    dotnet ef migrations add <MigrationName> --project src/E-Learning.Infrastructure --startup-project src/E-Learning.Api
    ```
*   **Apply Migrations**:
    ```bash
    dotnet ef database update --project src/E-Learning.Infrastructure --startup-project src/E-Learning.Api
    ```

---

## Running The Project

### 1. Clone the Repository
```bash
git clone <repository-url>
cd E-learning
```

### 2. Configure the Connection String
Modify `src/E-Learning.Api/appsettings.json` and set your local SQL Server instance:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=ELearningDb;Trusted_Connection=True;MultipleActiveResultSets=true"
}
```

### 3. Apply Migrations & Seed Data
Apply the migrations to create the database:
```bash
dotnet ef database update --project src/E-Learning.Infrastructure --startup-project src/E-Learning.Api
```

### 4. Run the API
```bash
dotnet run --project src/E-Learning.Api
```
The API will start and display the port (e.g. `http://localhost:5162` or `https://localhost:7109`).

---

## Swagger

Once the API is running, you can access the Swagger UI interface here:
*   URL Format: `https://localhost:<port>/swagger` (e.g., [https://localhost:7109/swagger](https://localhost:7109/swagger))

Use the **Authorize** button on the page to set the request headers for your calls.

---

## Role Simulation

Simulated authorization is evaluated through headers. The following roles govern specific gates:

| Role Header (`X-User-Role`) | User ID Header (`X-User-Id`) | Allowed Endpoint Operations |
| :--- | :--- | :--- |
| **Admin** | Any GUID | Full Course Management (`POST`, `PUT`, `DELETE` courses) |
| **Learner** | Any GUID | Create Course Enrollments (`POST` enrollments) |
| **Manager** | Any GUID | Approve/Reject Decisions (`POST` enrollment decisions) |

*GET endpoints (Course lists, Learners, Enrollments) are open to all roles.*

---

## Pagination

Pagination options are supplied using query parameters:
*   `PageNumber`: The target index page (default is `1`).
*   `PageSize`: The size count of elements per page (default is `10`).

### X-Pagination Header
Successful paginated endpoints attach metadata to the **`X-Pagination`** response header:
```json
{
  "currentPage": 1,
  "totalPages": 5,
  "pageSize": 10,
  "totalCount": 47,
  "hasPrevious": false,
  "hasNext": true
}
```

---

## Filtering

You can filter enrollments with query parameters:
*   `learnerId`: Filter by learner GUID.
*   `courseId`: Filter by course GUID.
*   `status`: Filter by status enum integer (`0 = PendingApproval`, `1 = Approved`, `2 = Rejected`).
*   `fromDate`: Filter logs starting from date (`YYYY-MM-DD`).
*   `toDate`: Filter logs ending at date (`YYYY-MM-DD`).

Example query: `GET /api/enrollments?status=0&fromDate=2026-06-01`

---

## Sample Requests

### Create Course
*   **Request**: `POST /api/courses`
    ```json
    {
      "title": ".NET Core Patterns",
      "description": "Enterprise API design principles",
      "durationHours": 32,
      "requiresApproval": true,
      "isActive": true
    }
    ```
*   **Success Response** (201 Created):
    ```json
    {
      "success": true,
      "data": "a1b2c3d4-e5f6-7a8b-9c0d-1e2f3a4b5c6d"
    }
    ```

### Create Learner
*   **Request**: `POST /api/learners`
    ```json
    {
      "fullName": "Alice Smith",
      "email": "alice.smith@domain.com",
      "nationalId": "1098765432",
      "department": "Engineering"
    }
    ```
*   **Validation Failure Response** (400 Bad Request):
    ```json
    {
      "success": false,
      "code": "2001",
      "message": "Validation failed",
      "errors": [
        {
          "propertyName": "Email",
          "errorMessage": "The Email format is invalid."
        }
      ]
    }
    ```

### Create Enrollment
*   **Request**: `POST /api/enrollments`
    ```json
    {
      "learnerId": "11111111-2222-3333-4444-555555555555",
      "courseId": "99999999-8888-7777-6666-555555555555"
    }
    ```
*   **Failure Response - Course Inactive** (400 Bad Request):
    ```json
    {
      "success": false,
      "code": "4005",
      "message": "Cannot enroll in an inactive course."
    }
    ```

### Approve Enrollment
*   **Request**: `POST /api/enrollments/88888888-9999-aaaa-bbbb-cccccccccccc/decision`
    ```json
    {
      "decision": 1,
      "reason": "Meets team training requirements"
    }
    ```
*   **Success Response** (200 OK):
    ```json
    {
      "success": true,
      "data": {}
    }
    ```

---

## Assumptions

1.  **Identity Simulation**: It is assumed that authorization headers are injected by an API gateway or upstream proxy.
2.  **UTC Timestamps**: All datetimes are stored in UTC format.
3.  **Active Status**: Inactive courses prevent new enrollments but do not alter or delete existing historical records.

---

## Future Improvements

*   **JWT Authentication**: Replace simulated headers with standard tokens issued by an identity server.
*   **ASP.NET Core Identity Integration**: Support registering and managing real application user accounts.
*   **Distributed Caching**: Cache course catalogs and enrollment states using Redis.
*   **Event-Driven Notifications**: Emit domain events to brokers (like RabbitMQ) to notify students when courses are approved or rejected.
*   **Background Jobs**: Integrate Hangfire to clean up abandoned registrations.
*   **Test Suite**: Add xUnit unit tests for domain logic and WebApplicationFactory integration tests.

---

## Technical Decisions

*   **Result Pattern & Exceptions**: MediatR pipeline behaviors intercept errors gracefully, returning structured `Result` objects instead of using costly exception flow control.
*   **Audit Interceptor**: Rather than cluttering business use cases with audit code, an EF Core SaveChanges interceptor automatically generates audit trails.
*   **System.Text.Json Conditionals**: The response wrapper ignores null fields, ensuring payload responses remain compact and clean.

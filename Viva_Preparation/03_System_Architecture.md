# System architecture

```mermaid
flowchart LR
  U[Browser user] --> R[React components and state]
  R --> F[api.js fetch]
  F -->|HTTP JSON or multipart| P[Vite or nginx proxy]
  P --> M[ASP.NET Core middleware]
  M --> C[Controller and DTO binding]
  C --> B[Workflow rules and visibility helpers]
  B --> E[EF Core AppDbContext]
  E --> S[(SQL Server)]
  C --> D[(API Uploads directory)]
  C -->|HTTP status and JSON or file| F
  F --> R
```

The browser boots at index.html and main.jsx. App.jsx owns the session, current page, selected project and server data. It renders components conditionally and passes callbacks as props. api.js centralizes headers, fetch, error extraction and downloading. The development proxy forwards /api to the local backend. In Compose, nginx serves the built frontend and proxies /api to the API service.

The controller actions own most business logic. JWT creation lives in JwtService. UserExtensions composes visibility filters and ProjectStaffing coordinates roster changes. AppDbContext is the boundary for relational access. DTOs are the HTTP contracts, and entities represent stored data. Upload bytes live on disk, with SQL storing metadata and the associated project, task or team.

A request reaches the pipeline, passes CORS processing and, where required, JWT authentication and endpoint authorization. MVC selects the controller action, binds arguments and applies API model checks. The controller checks ownership and domain rules, asks EF to run SQL, and returns an IActionResult. The client unwraps the response, raises errors or updates state to re-render. Authentication establishes identity. Authorization determines which actions and resource rows the identity can access.

Dependency injection means the host creates and provides collaborators. For example, the primary constructor of TasksController takes AppDbContext. This resembles constructor injection in Spring. The DbContext and JwtService are registered with scoped lifetimes, so request-scoped resolution is used. Middleware surrounds HTTP processing, similar conceptually to Spring Security's filter chain.

```mermaid
sequenceDiagram
  participant Browser as LoginScreen
  participant API as AuthController
  participant SQL as SQL Server
  participant JWT as JwtService
  Browser->>API: POST /api/auth/login
  API->>SQL: Find matching active user
  API->>API: BCrypt verifies supplied password
  API->>JWT: Create user claims and sign
  JWT-->>API: Signed token
  API-->>Browser: LoginResult
  Browser->>API: Later request with Bearer token
  API->>SQL: Recheck active account and role
  API-->>Browser: Scoped response after authorization
```

This arrangement supports a shared server API for browser and Postman use and keeps storage details away from the browser. The application is one backend and one frontend, with the domain boundaries expressed in controllers, helpers, models and DTOs. [Authorization](09_Authentication_and_Authorization.md) · [Database](07_Database_and_ER_Diagram.md)

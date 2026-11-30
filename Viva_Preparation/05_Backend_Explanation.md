# Backend and C# guide

1. Begin with [Program.cs](Backend_File_Explanations/Program.cs.md). Host creation reads layered configuration, validates or supplies a development signing key, registers services and builds the host. A temporary scope runs migrations and bootstraps the first Admin if needed. Development maps OpenAPI. Production adds HTTPS redirection. CORS, authentication and authorization precede controller execution.
2. Read [Login](Backend_File_Explanations/Controllers/AuthController.cs.md), [JWT](Backend_File_Explanations/Services/JwtService.cs.md) and [visibility](Backend_File_Explanations/Helpers/UserExtensions.cs.md).
3. Follow [Projects](Backend_File_Explanations/Controllers/ProjectsController.cs.md), [Teams](Backend_File_Explanations/Controllers/TeamsController.cs.md), [Tasks](Backend_File_Explanations/Controllers/TasksController.cs.md) and [staffing](Backend_File_Explanations/Helpers/ProjectStaffing.cs.md).
4. Use [AppDbContext](Backend_File_Explanations/Data/AppDbContext.cs.md) and [entities](Backend_File_Explanations/Models/Entities.cs.md) to map every query to tables. See the [API](08_API_Reference.md) for all controller actions.

| Concept | Where and how | Java or Spring comparison |
|---|---|---|
| Class, object and constructor | ProjectTask is a class. new ProjectTask creates an object. TasksController(AppDbContext db) is a primary constructor. | Class, new and constructor injection. |
| Property and access modifiers | public int Id { get; set; } exposes an auto-implemented property. Private helpers are internal to their class. | Getter/setter pair and Java access modifiers. |
| Interface and generics | IActionResult represents an action result. ICollection<ProjectTask>, DbSet<User> and Task<IActionResult> parameterize a type. | Interface contracts, Collection<T>, and CompletableFuture<T> as a rough async analogy. |
| Lambda and LINQ | t => t.ProjectId == projectId is a predicate. Where filters, Select projects, Any checks existence and GroupBy aggregates. | Java lambdas and streams. IQueryable also packs expressions for translation, unlike an in-memory stream. |
| Async / await / Task | await ToListAsync waits for database I/O. Task<IActionResult> yields a result when complete. Task alone signals completion. | Future-based I/O as an analogy. await describes continuation, with no requirement to dedicate a thread during I/O. |
| Attributes | HttpGet, Route, Authorize, FromQuery and Consumes supply framework metadata. | @GetMapping, @RequestParam and security annotations. |
| Model binding and validation | Route IDs, JSON and multipart populate arguments. ApiController handles binding/validation errors, while actions check cross-row domain rules. | @PathVariable, @RequestBody and Bean Validation plus domain checks. |
| Status and results | Ok is 200, CreatedAtAction is 201, NoContent is 204, BadRequest is 400, Unauthorized is 401, Forbid is 403, NotFound is 404, Conflict is 409. | ResponseEntity or annotated exception handlers. |
| DTO | C# positional records define compact read/write contracts in Dtos.cs. UserDto omits the password hash. | Java records and DTO projections. |
| Change tracking | DbSet exposes entity queries. Editing a tracked row followed by SaveChangesAsync persists it. ExecuteUpdateAsync in ChangePassword executes a direct update. | JPA persistence context and dirty checking, or a bulk JPQL operation. |
| Relationships and migrations | AppDbContext configures associations and delete behavior. Migration Up describes forward changes and Down rollback operations. | JPA mapping plus Flyway/Liquibase migration concepts. |
| Exceptions and rollback | Startup configuration can throw, and SaveTeam cleans disk files on failure before propagating. Transactions are disposed when early validation returns. | Exception propagation and transaction rollback in Spring. |

A good answer names the input, role, data scope, validation, table changes and response. For example, TasksController.Review accepts an approval flag, checks active project visibility and reviewer scope, updates ProjectTasks and History, then returns 204.

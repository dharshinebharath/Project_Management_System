# Database and ER diagram

This is the schema inferred from [entities](../backend.Api/Models/Entities.cs), [AppDbContext](../backend.Api/Data/AppDbContext.cs), [migration bodies](../backend.Api/Migrations) and the [EF model snapshot](../backend.Api/Migrations/AppDbContextModelSnapshot.cs). The live database was not queried. CLR initializers such as CreatedAt = DateTime.UtcNow are applied by the application, while the task priority default is mapped in SQL.

```mermaid
erDiagram
  USERS ||--o{ PROJECTS : manages
  USERS ||--o{ PROJECT_MEMBERS : joins
  PROJECTS ||--o{ PROJECT_MEMBERS : includes
  PROJECTS ||--o{ TEAMS : owns
  USERS ||--o{ TEAMS : leads
  TEAMS ||--o{ TEAM_MEMBERS : includes
  USERS ||--o{ TEAM_MEMBERS : joins
  PROJECTS ||--o{ PROJECT_TASKS : owns
  TEAMS o|--o{ PROJECT_TASKS : scopes
  USERS o|--o{ PROJECT_TASKS : assigned_to
  USERS o|--o{ PROJECT_TASKS : assigned_by
  USERS o|--o{ PROJECT_TASKS : reviewed_by
  PROJECT_TASKS ||--o{ TASK_COMMENTS : has
  USERS ||--o{ TASK_COMMENTS : authors
  PROJECTS ||--o{ HISTORY : records
  TEAMS o|--o{ HISTORY : scopes
  USERS ||--o{ HISTORY : performs
  PROJECTS ||--o{ FILES : owns
  TEAMS o|--o{ FILES : shares
  PROJECT_TASKS o|--o{ FILES : attaches
  USERS ||--o{ FILES : uploads
  PROJECTS ||--o{ REQUESTS : requests
  USERS ||--o{ REQUESTS : employee
  USERS ||--o{ REQUESTS : requester
```

| Table / Entity | Purpose and API context | Illustrative row values |
|---|---|---|
| Users / User | Identity for login, Admin maintenance and staffing | Id 24, Priya Demo, employee role 3, active, hash omitted |
| Projects / Project | Project lifecycle and Manager assignment | Id 12, Onboarding Portal, ManagerId 8, Status 1 |
| ProjectMembers / ProjectMember | Project roster used in visibility and requests | Id 59, ProjectId 12, UserId 24 |
| Teams / Team | Project subgroups and lead identity | Id 7, QA, ProjectId 12, TeamLeadId 9 |
| TeamMembers / TeamMember | Team roster used for assignment | TeamId 7, UserId 24 |
| ProjectTasks / ProjectTask | Task assignment, dates, review state and progress | Id 31, ProjectId 12, TeamId 7, AssignedToId 24, Status 4 |
| TaskComments / TaskComment | Planned task discussion storage | Id 101, TaskId 31, AuthorId 24, “Verified form validation” |
| History / ProjectHistory | Selected resource changes and team activity | Id 102, ProjectId 12, TeamId 7, PerformedById 9, action “Task approved” |
| Files / ProjectFile | Upload metadata; disk bytes remain outside SQL | Id 50, TaskId 31, ProjectId 12, FileName notes.txt, Size 230 |
| Requests / TeamRequest | Manager request for an employee, reviewed by Admin | Id 61, ProjectId 12, EmployeeId 25, RequestedById 8, Status 1 |

## Columns, keys, indexes and constraints

### Projects (Project)

Primary key **Id**. Indexes besides the key include **ManagerId**. [EF snapshot, around line 25](../backend.Api/Migrations/AppDbContextModelSnapshot.cs)

| Column | SQL Server type | Nullability | Key, reference or default |
|---|---|---|---|
| Id | int | NOT NULL | PK, Identity |
| Description | nvarchar(max) | NULL |  |
| EndDate | datetime2 | NULL |  |
| ManagerId | int | NOT NULL | FK → Users.Id (Manager; Restrict) |
| Name | nvarchar(max) | NOT NULL |  |
| StartDate | datetime2 | NOT NULL |  |
| Status | int | NOT NULL |  |

### Files (ProjectFile)

Primary key **Id**. Indexes besides the key include **ProjectId, TaskId, TeamId, UploadedById**. [EF snapshot, around line 59](../backend.Api/Migrations/AppDbContextModelSnapshot.cs)

| Column | SQL Server type | Nullability | Key, reference or default |
|---|---|---|---|
| Id | int | NOT NULL | PK, Identity |
| ContentType | nvarchar(max) | NOT NULL |  |
| FileName | nvarchar(max) | NOT NULL |  |
| ProjectId | int | NOT NULL | FK → Projects.Id (Project; Cascade) |
| Size | bigint | NOT NULL |  |
| StoredName | nvarchar(max) | NOT NULL |  |
| TaskId | int | NULL | FK → ProjectTasks.Id (Task; Restrict) |
| TeamId | int | NULL | FK → Teams.Id (Team; NoAction) |
| UploadedAt | datetime2 | NOT NULL |  |
| UploadedById | int | NOT NULL | FK → Users.Id (UploadedBy; Restrict) |

### History (ProjectHistory)

Primary key **Id**. Indexes besides the key include **PerformedById, ProjectId, TeamId**. [EF snapshot, around line 110](../backend.Api/Migrations/AppDbContextModelSnapshot.cs)

| Column | SQL Server type | Nullability | Key, reference or default |
|---|---|---|---|
| Id | int | NOT NULL | PK, Identity |
| Action | nvarchar(max) | NOT NULL |  |
| CreatedAt | datetime2 | NOT NULL |  |
| PerformedById | int | NOT NULL | FK → Users.Id (PerformedBy; Restrict) |
| ProjectId | int | NOT NULL | FK → Projects.Id (Project; Cascade) |
| TeamId | int | NULL | FK → Teams.Id (Team; NoAction) |

### ProjectMembers (ProjectMember)

Primary key **Id**. Indexes besides the key include **ProjectId, UserId**. [EF snapshot, around line 145](../backend.Api/Migrations/AppDbContextModelSnapshot.cs)

| Column | SQL Server type | Nullability | Key, reference or default |
|---|---|---|---|
| Id | int | NOT NULL | PK, Identity |
| JoinedAt | datetime2 | NOT NULL |  |
| ProjectId | int | NOT NULL | FK → Projects.Id (Project; Cascade) |
| UserId | int | NOT NULL | FK → Users.Id (User; Restrict) |

### ProjectTasks (ProjectTask)

Primary key **Id**. Indexes besides the key include **AssignedById, AssignedToId, ProjectId, ReviewedById, TeamId**. [EF snapshot, around line 171](../backend.Api/Migrations/AppDbContextModelSnapshot.cs)

| Column | SQL Server type | Nullability | Key, reference or default |
|---|---|---|---|
| Id | int | NOT NULL | PK, Identity |
| AssignedById | int | NULL | FK → Users.Id (AssignedBy; Restrict) |
| AssignedToId | int | NULL | FK → Users.Id (AssignedTo; Restrict) |
| Description | nvarchar(max) | NULL |  |
| DueDate | datetime2 | NULL |  |
| Priority | int | NOT NULL | Default 2 |
| ProjectId | int | NOT NULL | FK → Projects.Id (Project; Cascade) |
| ReviewedAt | datetime2 | NULL |  |
| ReviewedById | int | NULL | FK → Users.Id (ReviewedBy; Restrict) |
| StartDate | date | NULL |  |
| Status | int | NOT NULL |  |
| TeamId | int | NULL | FK → Teams.Id (Team; Restrict) |
| Title | nvarchar(max) | NOT NULL |  |

### TaskComments (TaskComment)

Primary key **Id**. Indexes besides the key include **AuthorId, TaskId**. [EF snapshot, around line 233](../backend.Api/Migrations/AppDbContextModelSnapshot.cs)

| Column | SQL Server type | Nullability | Key, reference or default |
|---|---|---|---|
| Id | int | NOT NULL | PK, Identity |
| AuthorId | int | NOT NULL | FK → Users.Id (Author; Restrict) |
| Content | nvarchar(max) | NOT NULL |  |
| CreatedAt | datetime2 | NOT NULL |  |
| TaskId | int | NOT NULL | FK → ProjectTasks.Id (Task; Cascade) |

### Teams (Team)

Primary key **Id**. Indexes besides the key include **ProjectId, TeamLeadId**. [EF snapshot, around line 263](../backend.Api/Migrations/AppDbContextModelSnapshot.cs)

| Column | SQL Server type | Nullability | Key, reference or default |
|---|---|---|---|
| Id | int | NOT NULL | PK, Identity |
| Name | nvarchar(max) | NOT NULL |  |
| ProjectId | int | NOT NULL | FK → Projects.Id (Project; Cascade) |
| TeamLeadId | int | NOT NULL | FK → Users.Id (TeamLead; Restrict) |

### TeamMembers (TeamMember)

Primary key **TeamId + UserId**. Indexes besides the key include **UserId**. [EF snapshot, around line 290](../backend.Api/Migrations/AppDbContextModelSnapshot.cs)

| Column | SQL Server type | Nullability | Key, reference or default |
|---|---|---|---|
| TeamId | int | NOT NULL | PK, FK → Teams.Id (Team; Cascade) |
| UserId | int | NOT NULL | PK, FK → Users.Id (User; Restrict) |
| JoinedAt | datetime2 | NOT NULL |  |

### Requests (TeamRequest)

Primary key **Id**. Indexes besides the key include **EmployeeId, ProjectId, RequestedById**. [EF snapshot, around line 308](../backend.Api/Migrations/AppDbContextModelSnapshot.cs)

| Column | SQL Server type | Nullability | Key, reference or default |
|---|---|---|---|
| Id | int | NOT NULL | PK, Identity |
| CreatedAt | datetime2 | NOT NULL |  |
| EmployeeId | int | NOT NULL | FK → Users.Id (Employee; Restrict) |
| Note | nvarchar(max) | NULL |  |
| ProjectId | int | NOT NULL | FK → Projects.Id (Project; Cascade) |
| RequestedById | int | NOT NULL | FK → Users.Id (RequestedBy; Restrict) |
| ReviewedAt | datetime2 | NULL |  |
| Status | int | NOT NULL |  |

### Users (User)

Primary key **Id**. Indexes besides the key include **Email (unique)**. [EF snapshot, around line 348](../backend.Api/Migrations/AppDbContextModelSnapshot.cs)

| Column | SQL Server type | Nullability | Key, reference or default |
|---|---|---|---|
| Id | int | NOT NULL | PK, Identity |
| CreatedAt | datetime2 | NOT NULL |  |
| Designation | nvarchar(max) | NULL |  |
| Email | nvarchar(450) | NOT NULL |  |
| FullName | nvarchar(max) | NOT NULL |  |
| IsActive | bit | NOT NULL |  |
| PasswordHash | nvarchar(max) | NOT NULL |  |
| Role | int | NOT NULL |  |

A primary key uniquely identifies a row. A foreign key requires that a referenced row exists unless the link is optional and null. Most links are one-to-many, such as one Project to many Teams. The two junction tables model many-to-many membership. The schema has no standalone one-to-one relationship. The composite TeamMembers key also blocks duplicate user/team pairs. ProjectMembers has its own Id and the duplicate business checks are in controllers. The email has a unique index. Indexes on foreign keys support lookups. Cascade rules remove selected dependent rows and restricted/no-action links can block a deletion. Separating profiles, projects, tasks and rosters reduces repeated user and project fields, while a historical Action string records human-readable events.

Migrations provide incremental upgrades. InitialCreate creates the base tables. Later steps add task review and comments, team associations, description, team resources, activity scope and start date. Startup calls MigrateAsync. The connection comes from ConnectionStrings:Default and can be overridden with ConnectionStrings__Default in the process environment. SSMS can inspect dbo tables and __EFMigrationsHistory in a demo database.

## EF-to-SQL examples for discussion

These examples show the intent of C# operations. The EF provider chooses the exact SQL and parameterization. They are study examples and were never executed.

```sql
-- UsersController.Create: application supplies a BCrypt hash.
INSERT dbo.Users (FullName, Email, PasswordHash, Role, Designation, IsActive, CreatedAt)
VALUES (@fullName, @email, @bcryptHash, 3, @designation, 1, SYSUTCDATETIME());

-- Manager project list starts with a scoped SQL predicate.
SELECT p.Id, p.Name, p.Status, u.FullName AS ManagerName
FROM dbo.Projects AS p JOIN dbo.Users AS u ON u.Id = p.ManagerId
WHERE p.ManagerId = @callerId AND p.Status IN (1, 2)
ORDER BY p.StartDate DESC;

-- Task creation after team membership, authorization and date checks.
INSERT dbo.ProjectTasks
    (ProjectId, TeamId, Title, AssignedToId, AssignedById, Status, DueDate, Priority)
VALUES (@projectId, @teamId, @title, @employeeId, @leadId, 1, @due, 2);

-- Project progress for a Manager. Lead and Employee add a task scope.
SELECT COALESCE(CAST(AVG(CASE WHEN Status = 3 THEN 100.0 ELSE 0.0 END) AS int), 0)
FROM dbo.ProjectTasks WHERE ProjectId = @projectId;
```

A LINQ Where builds an expression and SQL WHERE predicates. Select narrows columns or computes a DTO projection. AnyAsync typically becomes an existence check. ToListAsync executes and materializes rows. SaveChangesAsync writes tracked changes and assigns generated identities. EF configures the relationships, while SQL Server enforces relational integrity. [Backend guide](05_Backend_Explanation.md)

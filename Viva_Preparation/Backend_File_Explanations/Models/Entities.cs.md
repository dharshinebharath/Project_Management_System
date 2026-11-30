# backend.Api/Models/Entities.cs

[Open actual source](../../../backend.Api/Models/Entities.cs) · [Study index](../../00_START_HERE.md)

## Purpose

Define persistent rows and integer enum contracts for role, project state, request state, task state and priority.

## Dependencies, types and declarations

public properties carry scalar fields and navigations. int? and DateOnly? can represent missing values. null! suppresses a compiler warning for required navigation assigned by EF. Initialized ICollection objects let callers add relations before saving. UTC timestamps are CLR initializers.

- Line 1. **namespace backend.Api.Models;** supplies groups this file’s declarations.

## Connections and functions

public properties carry scalar fields and navigations. int? and DateOnly? can represent missing values. null! suppresses a compiler warning for required navigation assigned by EF. Initialized ICollection objects let callers add relations before saving. UTC timestamps are CLR initializers.

## Code walkthrough

### Namespace and dependencies (lines 1–2)

public properties carry scalar fields and navigations. int? and DateOnly? can represent missing values. null! suppresses a compiler warning for required navigation assigned by EF. Initialized ICollection objects let callers add relations before saving. UTC timestamps are CLR initializers.

~~~csharp
namespace backend.Api.Models;
~~~


### UserRole (lines 3–3)

public properties carry scalar fields and navigations. int? and DateOnly? can represent missing values. null! suppresses a compiler warning for required navigation assigned by EF. Initialized ICollection objects let callers add relations before saving. UTC timestamps are CLR initializers.

~~~csharp
public enum UserRole { Admin = 1, Manager = 2, Employee = 3, TeamLead = 4 }
~~~


### ProjectStatus (lines 4–4)

public properties carry scalar fields and navigations. int? and DateOnly? can represent missing values. null! suppresses a compiler warning for required navigation assigned by EF. Initialized ICollection objects let callers add relations before saving. UTC timestamps are CLR initializers.

~~~csharp
public enum ProjectStatus { Active = 1, Completed = 2, OnHold = 3 }
~~~


### RequestStatus (lines 5–6)

public properties carry scalar fields and navigations. int? and DateOnly? can represent missing values. null! suppresses a compiler warning for required navigation assigned by EF. Initialized ICollection objects let callers add relations before saving. UTC timestamps are CLR initializers.

~~~csharp
public enum RequestStatus { Pending = 1, Approved = 2, Rejected = 3 }
// Keep Completed at 3 so existing SQL rows marked Done remain completed.
~~~


### WorkStatus (lines 7–7)

public properties carry scalar fields and navigations. int? and DateOnly? can represent missing values. null! suppresses a compiler warning for required navigation assigned by EF. Initialized ICollection objects let callers add relations before saving. UTC timestamps are CLR initializers.

~~~csharp
public enum WorkStatus { Todo = 1, InProgress = 2, Completed = 3, InReview = 4 }
~~~


### TaskPriority (lines 8–9)

public properties carry scalar fields and navigations. int? and DateOnly? can represent missing values. null! suppresses a compiler warning for required navigation assigned by EF. Initialized ICollection objects let callers add relations before saving. UTC timestamps are CLR initializers.

~~~csharp
public enum TaskPriority { Low = 1, Normal = 2, High = 3 }
~~~


### User (lines 10–21)

public properties carry scalar fields and navigations. int? and DateOnly? can represent missing values. null! suppresses a compiler warning for required navigation assigned by EF. Initialized ICollection objects let callers add relations before saving. UTC timestamps are CLR initializers.

~~~csharp
public class User
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public UserRole Role { get; set; }
    public string? Designation { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
~~~


### Project (lines 22–36)

public properties carry scalar fields and navigations. int? and DateOnly? can represent missing values. null! suppresses a compiler warning for required navigation assigned by EF. Initialized ICollection objects let callers add relations before saving. UTC timestamps are CLR initializers.

~~~csharp
public class Project
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string? Description { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public ProjectStatus Status { get; set; } = ProjectStatus.Active;
    public int ManagerId { get; set; }
    public User Manager { get; set; } = null!;
    public ICollection<ProjectMember> Members { get; set; } = new List<ProjectMember>();
    public ICollection<Team> Teams { get; set; } = new List<Team>();
    public ICollection<ProjectTask> Tasks { get; set; } = new List<ProjectTask>();
}
~~~


### ProjectMember (lines 37–46)

public properties carry scalar fields and navigations. int? and DateOnly? can represent missing values. null! suppresses a compiler warning for required navigation assigned by EF. Initialized ICollection objects let callers add relations before saving. UTC timestamps are CLR initializers.

~~~csharp
public class ProjectMember
{
    public int Id { get; set; }
    public int ProjectId { get; set; }
    public Project Project { get; set; } = null!;
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public DateTime JoinedAt { get; set; } = DateTime.UtcNow;
}
~~~


### Team (lines 47–59)

public properties carry scalar fields and navigations. int? and DateOnly? can represent missing values. null! suppresses a compiler warning for required navigation assigned by EF. Initialized ICollection objects let callers add relations before saving. UTC timestamps are CLR initializers.

~~~csharp
public class Team
{
    public int Id { get; set; }
    public int ProjectId { get; set; }
    public Project Project { get; set; } = null!;
    public string Name { get; set; } = "";
    public int TeamLeadId { get; set; }
    public User TeamLead { get; set; } = null!;
    public ICollection<TeamMember> Members { get; set; } = new List<TeamMember>();
    public ICollection<ProjectTask> Tasks { get; set; } = new List<ProjectTask>();
    public ICollection<ProjectFile> Resources { get; set; } = new List<ProjectFile>();
}
~~~


### TeamMember (lines 60–68)

public properties carry scalar fields and navigations. int? and DateOnly? can represent missing values. null! suppresses a compiler warning for required navigation assigned by EF. Initialized ICollection objects let callers add relations before saving. UTC timestamps are CLR initializers.

~~~csharp
public class TeamMember
{
    public int TeamId { get; set; }
    public Team Team { get; set; } = null!;
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public DateTime JoinedAt { get; set; } = DateTime.UtcNow;
}
~~~


### ProjectTask (lines 69–91)

public properties carry scalar fields and navigations. int? and DateOnly? can represent missing values. null! suppresses a compiler warning for required navigation assigned by EF. Initialized ICollection objects let callers add relations before saving. UTC timestamps are CLR initializers.

~~~csharp
public class ProjectTask
{
    public int Id { get; set; }
    public int ProjectId { get; set; }
    public Project Project { get; set; } = null!;
    public string Title { get; set; } = "";
    public string? Description { get; set; }
    public int? TeamId { get; set; }
    public Team? Team { get; set; }
    public int? AssignedToId { get; set; }
    public User? AssignedTo { get; set; }
    public int? AssignedById { get; set; }
    public User? AssignedBy { get; set; }
    public WorkStatus Status { get; set; } = WorkStatus.Todo;
    public DateOnly? StartDate { get; set; }
    public DateTime? DueDate { get; set; }
    public TaskPriority Priority { get; set; } = TaskPriority.Normal;
    public int? ReviewedById { get; set; }
    public User? ReviewedBy { get; set; }
    public DateTime? ReviewedAt { get; set; }
    public ICollection<TaskComment> Comments { get; set; } = new List<TaskComment>();
}
~~~


### TaskComment (lines 92–102)

public properties carry scalar fields and navigations. int? and DateOnly? can represent missing values. null! suppresses a compiler warning for required navigation assigned by EF. Initialized ICollection objects let callers add relations before saving. UTC timestamps are CLR initializers.

~~~csharp
public class TaskComment
{
    public int Id { get; set; }
    public int TaskId { get; set; }
    public ProjectTask Task { get; set; } = null!;
    public int AuthorId { get; set; }
    public User Author { get; set; } = null!;
    public string Content { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
~~~


### ProjectHistory (lines 103–115)

public properties carry scalar fields and navigations. int? and DateOnly? can represent missing values. null! suppresses a compiler warning for required navigation assigned by EF. Initialized ICollection objects let callers add relations before saving. UTC timestamps are CLR initializers.

~~~csharp
public class ProjectHistory
{
    public int Id { get; set; }
    public int ProjectId { get; set; }
    public Project Project { get; set; } = null!;
    public int? TeamId { get; set; }
    public Team? Team { get; set; }
    public string Action { get; set; } = "";
    public int PerformedById { get; set; }
    public User PerformedBy { get; set; } = null!;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
~~~


### ProjectFile (lines 116–133)

public properties carry scalar fields and navigations. int? and DateOnly? can represent missing values. null! suppresses a compiler warning for required navigation assigned by EF. Initialized ICollection objects let callers add relations before saving. UTC timestamps are CLR initializers.

~~~csharp
public class ProjectFile
{
    public int Id { get; set; }
    public int ProjectId { get; set; }
    public Project Project { get; set; } = null!;
    public int? TeamId { get; set; }
    public Team? Team { get; set; }
    public int? TaskId { get; set; }
    public ProjectTask? Task { get; set; }
    public string FileName { get; set; } = "";
    public string StoredName { get; set; } = "";
    public string ContentType { get; set; } = "";
    public long Size { get; set; }
    public int UploadedById { get; set; }
    public User UploadedBy { get; set; } = null!;
    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
}
~~~


### TeamRequest (lines 134–148)

public properties carry scalar fields and navigations. int? and DateOnly? can represent missing values. null! suppresses a compiler warning for required navigation assigned by EF. Initialized ICollection objects let callers add relations before saving. UTC timestamps are CLR initializers.

~~~csharp
public class TeamRequest
{
    public int Id { get; set; }
    public int ProjectId { get; set; }
    public Project Project { get; set; } = null!;
    public int EmployeeId { get; set; }
    public User Employee { get; set; } = null!;
    public int RequestedById { get; set; }
    public User RequestedBy { get; set; } = null!;
    public string? Note { get; set; }
    public RequestStatus Status { get; set; } = RequestStatus.Pending;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ReviewedAt { get; set; }
}
~~~


## Entity relationships and field types

Read the [column-by-column database dictionary](../../07_Database_and_ER_Diagram.md) alongside this file. An integer FK field holds the referenced row identifier, while the object navigation lets EF compose queries and connect tracked objects. The Tasks collection on Project or Team represents many children. Task.StartDate uses DateOnly?; DueDate and ReviewedAt use DateTime?. User.PasswordHash contains a BCrypt representation and should remain out of response DTOs. Long Size preserves file byte counts. Boolean IsActive drives login eligibility. Workflow enum integers appear in SQL rows and typed API payloads.

## Practical example

Follow the relevant stage of the [demo project walkthrough](../../11_End_to_End_Workflows.md) and locate the linked block.

## Viva practice

**Why keep Completed as 3?** Earlier SQL rows used 3 for Done. Keeping 3 preserves their interpretation.

## Revision

public properties carry scalar fields and navigations. int? and DateOnly? can represent missing values. null! suppresses a compiler warning for required navigation assigned by EF. Initialized ICollection objects let callers add relations before saving. UTC timestamps are CLR initializers.

[API reference](../../08_API_Reference.md) · [Business rules](../../12_Business_Logic.md)

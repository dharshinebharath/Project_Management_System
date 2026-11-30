namespace backend.Api.Models;

public enum UserRole { Admin = 1, Manager = 2, Employee = 3, TeamLead = 4, QATester = 5 }
public enum ProjectStatus { Active = 1, Completed = 2, OnHold = 3 }
public enum RequestStatus { Pending = 1, Approved = 2, Rejected = 3 }
public enum DeadlineExtensionStatus { Pending = 1, Approved = 2, Rejected = 3 }
// Keep Completed at 3 so existing SQL rows marked Done remain completed.
public enum WorkStatus { Todo = 1, InProgress = 2, Completed = 3, InReview = 4, QaTesting = 5, QaChanges = 6, FinalReview = 7, Correction = 8 }
public enum TaskPriority { Low = 1, Normal = 2, High = 3 }
public enum BugStatus { Open = 1, Resolved = 2, Confirmed = 3 }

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

public class Project
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string? Description { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public DateTime? OriginalEndDate { get; set; }
    public DateTime? CompletedAt { get; set; }
    public ProjectStatus Status { get; set; } = ProjectStatus.Active;
    public int ManagerId { get; set; }
    public User Manager { get; set; } = null!;
    public ICollection<ProjectMember> Members { get; set; } = new List<ProjectMember>();
    public ICollection<Team> Teams { get; set; } = new List<Team>();
    public ICollection<ProjectTask> Tasks { get; set; } = new List<ProjectTask>();
    public ICollection<ProjectDeadlineExtension> DeadlineExtensions { get; set; } = new List<ProjectDeadlineExtension>();
}

public class ProjectDeadlineExtension
{
    public int Id { get; set; }
    public int ProjectId { get; set; }
    public Project Project { get; set; } = null!;
    public int RequestedById { get; set; }
    public User RequestedBy { get; set; } = null!;
    public DateTime OriginalDeadline { get; set; }
    public DateTime ProposedDeadline { get; set; }
    public string Reason { get; set; } = "";
    public DeadlineExtensionStatus Status { get; set; } = DeadlineExtensionStatus.Pending;
    public DateTime RequestedAt { get; set; } = DateTime.UtcNow;
    public int? ReviewedById { get; set; }
    public User? ReviewedBy { get; set; }
    public DateTime? ReviewedAt { get; set; }
}

public class ProjectMember
{
    public int Id { get; set; }
    public int ProjectId { get; set; }
    public Project Project { get; set; } = null!;
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public DateTime JoinedAt { get; set; } = DateTime.UtcNow;
}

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

public class TeamMember
{
    public int TeamId { get; set; }
    public Team Team { get; set; } = null!;
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public DateTime JoinedAt { get; set; } = DateTime.UtcNow;
}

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
    public bool RequiresQa { get; set; }
    public int? QaTesterId { get; set; }
    public User? QaTester { get; set; }
    public DateTime? QaPassedAt { get; set; }
    public ICollection<TaskComment> Comments { get; set; } = new List<TaskComment>();
}

public class TaskComment
{
    public int Id { get; set; }
    public int TaskId { get; set; }
    public ProjectTask Task { get; set; } = null!;
    public int AuthorId { get; set; }
    public User Author { get; set; } = null!;
    public string Content { get; set; } = "";
    public string Kind { get; set; } = "message";
    public List<TaskAttachment> Attachments { get; set; } = [];
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class TaskAttachment
{
    public int Id { get; set; }
    public int TaskCommentId { get; set; }
    public string FileName { get; set; } = "";
    public byte[] Data { get; set; } = [];
}

public class UserNotification
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public int ProjectId { get; set; }
    public int? TaskId { get; set; }
    public string Kind { get; set; } = "";
    public string Message { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ReadAt { get; set; }
}

public class TaskBug
{
    public int Id { get; set; }
    public int TaskId { get; set; }
    public ProjectTask Task { get; set; } = null!;
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public string? Severity { get; set; }
    public string? StepsToReproduce { get; set; }
    public string? ExpectedResult { get; set; }
    public string? ActualResult { get; set; }
    public BugStatus Status { get; set; } = BugStatus.Open;
    public int ReportedById { get; set; }
    public User ReportedBy { get; set; } = null!;
    public DateTime ReportedAt { get; set; } = DateTime.UtcNow;
    public int? ResolvedById { get; set; }
    public User? ResolvedBy { get; set; }
    public string? Resolution { get; set; }
    public DateTime? ResolvedAt { get; set; }
    public int? ConfirmedById { get; set; }
    public User? ConfirmedBy { get; set; }
    public string? QAComment { get; set; }
    public DateTime? ConfirmedAt { get; set; }
    public ICollection<BugMessage> Messages { get; set; } = new List<BugMessage>();
}

public class BugMessage
{
    public int Id { get; set; }
    public int BugId { get; set; }
    public TaskBug Bug { get; set; } = null!;
    public int AuthorId { get; set; }
    public User Author { get; set; } = null!;
    public string Content { get; set; } = "";
    public string? AttachmentFileName { get; set; }
    public string? AttachmentStoredName { get; set; }
    public long? AttachmentSize { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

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

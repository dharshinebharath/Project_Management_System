using backend.Api.Models;

namespace backend.Api.DTOs;

public record LoginDto(string Email, string Password);
public record LoginResult(string Token, int Id, string FullName, string Email, string Role);
public record ChangePasswordDto(string CurrentPassword, string NewPassword);

public record UserDto(int Id, string FullName, string Email, UserRole Role, string? Designation, bool IsActive);
public record UserCreateDto(string FullName, string Email, string Password, UserRole Role, string? Designation);
public record UserUpdateDto(string FullName, UserRole Role, string? Designation, bool IsActive, string? NewPassword);

public record ProjectSaveDto(string Name, string? Description, DateTime StartDate, DateTime? EndDate, ProjectStatus Status, int ManagerId);
public record ProjectListDto(int Id, string Name, ProjectStatus Status, DateTime StartDate, DateTime? EndDate,
                             DateTime? OriginalEndDate, DateTime? CompletedAt,
                             string ManagerName, int MemberCount, int Progress);
public record MemberDto(int UserId, string FullName, string Email, string? Designation, DateTime? JoinedAt, UserRole Role);
public record ProjectDetailDto(int Id, string Name, string? Description, DateTime StartDate, DateTime? EndDate,
                               DateTime? OriginalEndDate, DateTime? CompletedAt, ProjectStatus Status,
                               int ManagerId, string ManagerName, List<MemberDto> Members);
/// <summary>Represents a Project Manager's proposed project deadline extension.</summary>
public sealed record DeadlineExtensionCreateDto(string Reason, DateTime ProposedDeadline);
/// <summary>Represents an Admin's approval decision for a deadline extension.</summary>
public sealed record DeadlineExtensionReviewDto(bool Approve);
/// <summary>Represents a requested or reviewed project deadline extension.</summary>
public sealed record DeadlineExtensionDto(int Id, int ProjectId, string ProjectName, string ManagerName,
                                          DateTime OriginalDeadline, DateTime ProposedDeadline, string Reason,
                                          DeadlineExtensionStatus Status, string RequestedBy, DateTime RequestedAt,
                                          string? ReviewedBy, DateTime? ReviewedAt);
public record HistoryDto(int Id, string Action, string PerformedBy, DateTime CreatedAt);

public record AddMemberDto(int UserId);
public record AddMembersDto(int[] UserIds);
public record TaskCreateDto(string Title, int? AssignedToId, DateTime? DueDate = null,
                            TaskPriority Priority = TaskPriority.Normal, int? TeamId = null,
                            string? Description = null, DateOnly? StartDate = null, bool RequiresQa = false);
public record TaskBatchCreateDto(TaskCreateDto[] Tasks);
public record TaskStatusDto(WorkStatus Status);
public record TaskReviewDto(bool Approve = false, string? Action = null, string? Feedback = null, int? QaTesterId = null);
public record BugCreateDto(string Title, string Description, string? Severity = null,
                           string? StepsToReproduce = null, string? ExpectedResult = null, string? ActualResult = null);
public record BugResolveDto(string Resolution);
public record BugConfirmDto(bool Confirm, string? Comment);
public record BugMessageDto(int Id, int BugId, int AuthorId, string AuthorName, UserRole AuthorRole,
                            string Content, string? AttachmentFileName, long? AttachmentSize, DateTime CreatedAt);
public record BugDto(int Id, int TaskId, string Title, string Description, BugStatus Status,
                     int ReportedById, string ReportedBy, DateTime ReportedAt,
                     int? ResolvedById, string? ResolvedBy, string? Resolution, DateTime? ResolvedAt,
                     int? ConfirmedById, string? ConfirmedBy, string? QAComment, DateTime? ConfirmedAt,
                     string? Severity = null, string? StepsToReproduce = null,
                     string? ExpectedResult = null, string? ActualResult = null);
public record QaBugListDto(int Id, int ProjectId, string ProjectName, int TaskId, string TaskTitle,
                           string? AssignedToName, string Title, string Description, BugStatus Status,
                           int ReportedById, string ReportedBy, DateTime ReportedAt, string? Resolution, DateTime? ResolvedAt,
                           string? QAComment, DateTime? ConfirmedAt);
public record TaskDto(int Id, string Title, int? AssignedToId, string? AssignedToName, WorkStatus Status,
                      DateTime? DueDate, TaskPriority Priority, DateTime? ReviewedAt,
                      int? TeamId = null, string? TeamName = null, string? Description = null,
                      DateOnly? StartDate = null, bool RequiresQa = false, int? QaTesterId = null,
                      string? QaTesterName = null, DateTime? QaPassedAt = null, UserRole? AssigneeRole = null);

public record RequestCreateDto(int ProjectId, int EmployeeId, string? Note);
public record RequestReviewDto(bool Approve);
public record RequestDto(int Id, int ProjectId, string ProjectName, int EmployeeId, string EmployeeName,
                         string RequestedBy, string? Note, RequestStatus Status, DateTime CreatedAt);

public record FileDto(int Id, string FileName, long Size, string UploadedBy, DateTime UploadedAt,
                      int? TaskId = null);
public record ChartItem(string Label, int Value);
public record TeamCreateDto(string Name, int TeamLeadId, int[] EmployeeIds);
public record TeamUpdateDto(string Name, int TeamLeadId, int[] EmployeeIds);
public record TeamMemberSummaryDto(int UserId, string FullName, string Email, string? Designation, bool IsActive, UserRole Role);
public record TeamDto(int Id, int ProjectId, string Name, int TeamLeadId, string TeamLeadName,
                      string ProjectName, List<TeamMemberSummaryDto> Members, int TotalTasks, int PendingTasks,
                      int InProgressTasks, int ReviewTasks, int CompletedTasks, int OverdueTasks,
                      List<FileDto> Resources);

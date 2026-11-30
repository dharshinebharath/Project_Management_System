# backend.Api/DTOs/Dtos.cs

[Open actual source](../../../backend.Api/DTOs/Dtos.cs) · [Study index](../../00_START_HERE.md)

## Purpose

Define records that represent HTTP inputs and response projections.

## Dependencies, types and declarations

Password payloads are inbound records, while UserDto returns profile fields. HTTP login returns a string role and user records return the numeric enum. TaskCreateDto can express unspecified TeamId, priority defaults to Normal, and StartDate is date-only.

- Line 1. **using backend.Api.Models;** supplies entities and enums.
- Line 3. **namespace backend.Api.DTOs;** supplies groups this file’s declarations.

## Connections and functions

Password payloads are inbound records, while UserDto returns profile fields. HTTP login returns a string role and user records return the numeric enum. TaskCreateDto can express unspecified TeamId, priority defaults to Normal, and StartDate is date-only.

## Code walkthrough

### Namespace and dependencies (lines 1–4)

Password payloads are inbound records, while UserDto returns profile fields. HTTP login returns a string role and user records return the numeric enum. TaskCreateDto can express unspecified TeamId, priority defaults to Normal, and StartDate is date-only.

~~~csharp
using backend.Api.Models;

namespace backend.Api.DTOs;
~~~


### LoginDto (lines 5–5)

A positional record creates named contract properties. Enum fields carry numeric statuses, optional fields accept null, and collections represent arrays of related values.

~~~csharp
public record LoginDto(string Email, string Password);
~~~


### LoginResult (lines 6–6)

A positional record creates named contract properties. Enum fields carry numeric statuses, optional fields accept null, and collections represent arrays of related values.

~~~csharp
public record LoginResult(string Token, int Id, string FullName, string Email, string Role);
~~~


### ChangePasswordDto (lines 7–8)

A positional record creates named contract properties. Enum fields carry numeric statuses, optional fields accept null, and collections represent arrays of related values.

~~~csharp
public record ChangePasswordDto(string CurrentPassword, string NewPassword);
~~~


### UserDto (lines 9–9)

A positional record creates named contract properties. Enum fields carry numeric statuses, optional fields accept null, and collections represent arrays of related values.

~~~csharp
public record UserDto(int Id, string FullName, string Email, UserRole Role, string? Designation, bool IsActive);
~~~


### UserCreateDto (lines 10–10)

A positional record creates named contract properties. Enum fields carry numeric statuses, optional fields accept null, and collections represent arrays of related values.

~~~csharp
public record UserCreateDto(string FullName, string Email, string Password, UserRole Role, string? Designation);
~~~


### UserUpdateDto (lines 11–12)

A positional record creates named contract properties. Enum fields carry numeric statuses, optional fields accept null, and collections represent arrays of related values.

~~~csharp
public record UserUpdateDto(string FullName, UserRole Role, string? Designation, bool IsActive, string? NewPassword);
~~~


### ProjectSaveDto (lines 13–13)

A positional record creates named contract properties. Enum fields carry numeric statuses, optional fields accept null, and collections represent arrays of related values.

~~~csharp
public record ProjectSaveDto(string Name, string? Description, DateTime StartDate, DateTime? EndDate, ProjectStatus Status, int ManagerId);
~~~


### ProjectListDto (lines 14–15)

A positional record creates named contract properties. Enum fields carry numeric statuses, optional fields accept null, and collections represent arrays of related values.

~~~csharp
public record ProjectListDto(int Id, string Name, ProjectStatus Status, DateTime StartDate, DateTime? EndDate,
                             string ManagerName, int MemberCount, int Progress);
~~~


### MemberDto (lines 16–16)

A positional record creates named contract properties. Enum fields carry numeric statuses, optional fields accept null, and collections represent arrays of related values.

~~~csharp
public record MemberDto(int UserId, string FullName, string Email, string? Designation, DateTime JoinedAt);
~~~


### ProjectDetailDto (lines 17–18)

A positional record creates named contract properties. Enum fields carry numeric statuses, optional fields accept null, and collections represent arrays of related values.

~~~csharp
public record ProjectDetailDto(int Id, string Name, string? Description, DateTime StartDate, DateTime? EndDate,
                               ProjectStatus Status, int ManagerId, string ManagerName, List<MemberDto> Members);
~~~


### HistoryDto (lines 19–20)

A positional record creates named contract properties. Enum fields carry numeric statuses, optional fields accept null, and collections represent arrays of related values.

~~~csharp
public record HistoryDto(int Id, string Action, string PerformedBy, DateTime CreatedAt);
~~~


### AddMemberDto (lines 21–21)

A positional record creates named contract properties. Enum fields carry numeric statuses, optional fields accept null, and collections represent arrays of related values.

~~~csharp
public record AddMemberDto(int UserId);
~~~


### AddMembersDto (lines 22–22)

A positional record creates named contract properties. Enum fields carry numeric statuses, optional fields accept null, and collections represent arrays of related values.

~~~csharp
public record AddMembersDto(int[] UserIds);
~~~


### TaskCreateDto (lines 23–25)

A positional record creates named contract properties. Enum fields carry numeric statuses, optional fields accept null, and collections represent arrays of related values.

~~~csharp
public record TaskCreateDto(string Title, int? AssignedToId, DateTime? DueDate = null,
                            TaskPriority Priority = TaskPriority.Normal, int? TeamId = null,
                            string? Description = null, DateOnly? StartDate = null);
~~~


### TaskStatusDto (lines 26–26)

A positional record creates named contract properties. Enum fields carry numeric statuses, optional fields accept null, and collections represent arrays of related values.

~~~csharp
public record TaskStatusDto(WorkStatus Status);
~~~


### TaskReviewDto (lines 27–27)

A positional record creates named contract properties. Enum fields carry numeric statuses, optional fields accept null, and collections represent arrays of related values.

~~~csharp
public record TaskReviewDto(bool Approve);
~~~


### TaskDto (lines 28–32)

A positional record creates named contract properties. Enum fields carry numeric statuses, optional fields accept null, and collections represent arrays of related values.

~~~csharp
public record TaskDto(int Id, string Title, int? AssignedToId, string? AssignedToName, WorkStatus Status,
                      DateTime? DueDate, TaskPriority Priority, DateTime? ReviewedAt,
                      int? TeamId = null, string? TeamName = null, string? Description = null,
                      DateOnly? StartDate = null);
~~~


### RequestCreateDto (lines 33–33)

A positional record creates named contract properties. Enum fields carry numeric statuses, optional fields accept null, and collections represent arrays of related values.

~~~csharp
public record RequestCreateDto(int ProjectId, int EmployeeId, string? Note);
~~~


### RequestReviewDto (lines 34–34)

A positional record creates named contract properties. Enum fields carry numeric statuses, optional fields accept null, and collections represent arrays of related values.

~~~csharp
public record RequestReviewDto(bool Approve);
~~~


### RequestDto (lines 35–37)

A positional record creates named contract properties. Enum fields carry numeric statuses, optional fields accept null, and collections represent arrays of related values.

~~~csharp
public record RequestDto(int Id, int ProjectId, string ProjectName, int EmployeeId, string EmployeeName,
                         string RequestedBy, string? Note, RequestStatus Status, DateTime CreatedAt);
~~~


### FileDto (lines 38–39)

A positional record creates named contract properties. Enum fields carry numeric statuses, optional fields accept null, and collections represent arrays of related values.

~~~csharp
public record FileDto(int Id, string FileName, long Size, string UploadedBy, DateTime UploadedAt,
                      int? TaskId = null);
~~~


### ChartItem (lines 40–40)

A positional record creates named contract properties. Enum fields carry numeric statuses, optional fields accept null, and collections represent arrays of related values.

~~~csharp
public record ChartItem(string Label, int Value);
~~~


### TeamCreateDto (lines 41–41)

A positional record creates named contract properties. Enum fields carry numeric statuses, optional fields accept null, and collections represent arrays of related values.

~~~csharp
public record TeamCreateDto(string Name, int TeamLeadId, int[] EmployeeIds);
~~~


### TeamUpdateDto (lines 42–42)

A positional record creates named contract properties. Enum fields carry numeric statuses, optional fields accept null, and collections represent arrays of related values.

~~~csharp
public record TeamUpdateDto(string Name, int TeamLeadId, int[] EmployeeIds);
~~~


### TeamMemberSummaryDto (lines 43–43)

A positional record creates named contract properties. Enum fields carry numeric statuses, optional fields accept null, and collections represent arrays of related values.

~~~csharp
public record TeamMemberSummaryDto(int UserId, string FullName, string Email, string? Designation, bool IsActive);
~~~


### TeamDto (lines 44–48)

A positional record creates named contract properties. Enum fields carry numeric statuses, optional fields accept null, and collections represent arrays of related values.

~~~csharp
public record TeamDto(int Id, int ProjectId, string Name, int TeamLeadId, string TeamLeadName,
                      string ProjectName, List<TeamMemberSummaryDto> Members, int TotalTasks, int PendingTasks,
                      int InProgressTasks, int ReviewTasks, int CompletedTasks, int OverdueTasks,
                      List<FileDto> Resources);
~~~


## Contracts by caller

| Caller | Input record and key fields | Output record |
|---|---|---|
| LoginScreen / ProfilePage | LoginDto matches email/password. ChangePasswordDto supplies current and new passwords. | LoginResult carries session credentials and display data. UserDto supplies account profile. |
| TeamPage and UserForm | UserCreateDto has email/password and role. UserUpdateDto has the mutable profile and optional new password. | Create returns UserDto; update is 204. |
| ProjectForm and roster UI | ProjectSaveDto holds dates, status and Manager ID. AddMemberDto and AddMembersDto carry one or many user IDs. | ProjectListDto combines manager name, progress and count. ProjectDetailDto nests a MemberDto list. HistoryDto shows actor/action/time. |
| TaskForm and TaskDetailsModal | TaskCreateDto holds task content, assignment, priority and scheduling. TaskStatusDto carries an enum; TaskReviewDto carries a boolean decision. | TaskDto shows display labels through names and carries status, reviewer time, priority and dates. |
| Manager/Admin API | RequestCreateDto has project, Employee and note. RequestReviewDto carries approval. | RequestDto includes Employee, project and requester names and state. |
| TeamForm and dashboard | TeamCreateDto or TeamUpdateDto packs roster and lead IDs. Multipart wrappers construct these from fields. | TeamDto includes TeamMemberSummaryDto and FileDto lists plus counters. ChartItem pairs status label with a count. |

When JSON is bound, a field like assignedToId maps to the DTO's AssignedToId property. Status and role values are integers in enum-typed DTO properties; LoginResult intentionally uses a string Role.

## Practical example

Follow the relevant stage of the [demo project walkthrough](../../11_End_to_End_Workflows.md) and locate the linked block.

## Viva practice

**Why return UserDto rather than User?** It limits the response to fields the client needs, including omission of the password hash.

## Revision

Password payloads are inbound records, while UserDto returns profile fields. HTTP login returns a string role and user records return the numeric enum. TaskCreateDto can express unspecified TeamId, priority defaults to Normal, and StartDate is date-only.

[API reference](../../08_API_Reference.md) · [Business rules](../../12_Business_Logic.md)

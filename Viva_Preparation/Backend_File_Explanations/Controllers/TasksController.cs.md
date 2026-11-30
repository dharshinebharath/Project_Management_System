# backend.Api/Controllers/TasksController.cs

[Open actual source](../../../backend.Api/Controllers/TasksController.cs) · [Study index](../../00_START_HERE.md)

## Purpose

Read, assign, start, submit and review project work.

## Dependencies, types and declarations

Create is TeamLead-only and uses staffing coordination to choose a valid team. UpdateStatus distinguishes Manager changes from assignee transitions. Review rejects self-review by a Team Lead and stores the reviewer and time. EF writes status and history.

- Line 1. **using Microsoft.AspNetCore.Authorization;** supplies identity and role attributes.
- Line 2. **using Microsoft.AspNetCore.Mvc;** supplies controller types and route/model-binding attributes.
- Line 3. **using Microsoft.EntityFrameworkCore;** supplies LINQ query execution and EF model/provider operations.
- Line 4. **using backend.Api.Data;** supplies AppDbContext.
- Line 5. **using backend.Api.DTOs;** supplies HTTP data contracts.
- Line 6. **using backend.Api.Helpers;** supplies visibility, claims or staffing extensions.
- Line 7. **using backend.Api.Models;** supplies entities and enums.
- Line 9. **namespace backend.Api.Controllers;** supplies groups this file’s declarations.

## Connections and functions

- **GetAll** GET /api/projects/{projectId}/tasks. Roles Any. Input —. Result 200 TaskDto[], 404. Storage Projects and scoped ProjectTasks read. React caller App / ProjectView and lead workspace.
- **Create** POST /api/projects/{projectId}/tasks. Roles L. Input TaskCreateDto. Result 201 {id}, 400, 404. Storage ProjectTasks and History insert, roster checks. React caller ProjectView / TaskForm.
- **UpdateStatus** PUT /api/projects/{projectId}/tasks/{taskId}/status. Roles M,L,E. Input TaskStatusDto. Result 204, 400, 403, 404, 409. Storage ProjectTasks update and History insert. React caller TaskDetailsModal start or submit.
- **Review** PUT /api/projects/{projectId}/tasks/{taskId}/review. Roles M,L. Input TaskReviewDto. Result 204, 403, 404, 409. Storage ProjectTasks update and History insert. React caller TaskDetailsModal approve/return.
- **GetAll** (line 15). Require visible project, scope Employee to assignments and Lead to led-team tasks, order by due date and project to TaskDto.
- **Create** (line 32). Lock staffing and validate title, deadline, start ordering, priority and assignee. Find led team containing the employee or select the lead themself. Insert task and history, save/commit and return the new ID.
- **UpdateStatus** (line 81). Find active visible project and task, validate the enum, branch by caller role/assignment and permitted transitions. Apply status, clear review metadata when the target is outside InReview, add history and save.
- **Review** (line 130). Find task under a visible active project. For Lead require an owned team and another assignee. InReview is required. Change status to Completed or InProgress, set reviewer/time, record history and save.

## Code walkthrough

### Dependencies and class state (lines 1–13)

Create is TeamLead-only and uses staffing coordination to choose a valid team. UpdateStatus distinguishes Manager changes from assignee transitions. Review rejects self-review by a Team Lead and stores the reviewer and time. EF writes status and history.

~~~csharp
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using backend.Api.Data;
using backend.Api.DTOs;
using backend.Api.Helpers;
using backend.Api.Models;

namespace backend.Api.Controllers;

[ApiController, Route("api/projects/{projectId}/tasks"), Authorize]
public class TasksController(AppDbContext db) : ControllerBase
{
~~~


### GetAll (lines 14–30)

Require visible project, scope Employee to assignments and Lead to led-team tasks, order by due date and project to TaskDto.

~~~csharp
    [HttpGet]
    public async Task<IActionResult> GetAll(int projectId)
    {
        if (!await db.Projects.VisibleTo(User).AnyAsync(p => p.Id == projectId)) return NotFound();

        var tasks = db.ProjectTasks.Where(t => t.ProjectId == projectId);
        if (User.IsInRole(nameof(UserRole.Employee)))
            tasks = tasks.Where(t => t.AssignedToId == User.UserId());
        else if (User.IsInRole(nameof(UserRole.TeamLead)))
            tasks = tasks.Where(t => t.Team != null && t.Team.TeamLeadId == User.UserId());

        return Ok(await tasks.OrderBy(t => t.DueDate).Select(t => new TaskDto(
            t.Id, t.Title, t.AssignedToId, t.AssignedTo == null ? null : t.AssignedTo.FullName,
            t.Status, t.DueDate, t.Priority, t.ReviewedAt, t.TeamId,
            t.Team == null ? null : t.Team.Name, t.Description, t.StartDate)).ToListAsync());
    }
~~~


### Create (lines 31–79)

Lock staffing and validate title, deadline, start ordering, priority and assignee. Find led team containing the employee or select the lead themself. Insert task and history, save/commit and return the new ID.

~~~csharp
    [HttpPost, Authorize(Roles = "TeamLead")]
    public async Task<IActionResult> Create(int projectId, TaskCreateDto dto)
    {
        await using var transaction = await db.BeginUpdateAsync();
        if (!await db.Projects.VisibleTo(User).AnyAsync(p => p.Id == projectId && p.Status == ProjectStatus.Active))
            return NotFound();
        if (string.IsNullOrWhiteSpace(dto.Title)) return BadRequest("Task title is required");
        if (!dto.DueDate.HasValue) return BadRequest("Task deadline is required");
        if (dto.StartDate > DateOnly.FromDateTime(dto.DueDate.Value))
            return BadRequest("The deadline must be on or after the start date");
        if (dto.Description?.Length > 5000) return BadRequest("Task description must be 5000 characters or fewer");
        if (!Enum.IsDefined(dto.Priority)) return BadRequest("Invalid task priority");
        if (!dto.AssignedToId.HasValue) return BadRequest("Select a task assignee");
        var leadId = User.UserId();
        var assigneeId = dto.AssignedToId.Value;
        var teams = db.Teams.Where(team => team.ProjectId == projectId && team.TeamLeadId == leadId);
        if (dto.TeamId.HasValue) teams = teams.Where(team => team.Id == dto.TeamId);
        if (assigneeId != leadId)
            teams = teams.Where(team => team.Members.Any(member => member.UserId == assigneeId &&
                member.User.Role == UserRole.Employee && member.User.IsActive));
        var teamId = await teams.OrderBy(team => team.Id).Select(team => (int?)team.Id).FirstOrDefaultAsync();
        if (teamId is null)
            return BadRequest("Select yourself or an active employee on one of your teams");

        var task = new ProjectTask
        {
            ProjectId = projectId,
            Title = dto.Title.Trim(),
            Description = string.IsNullOrWhiteSpace(dto.Description) ? null : dto.Description.Trim(),
            AssignedToId = dto.AssignedToId,
            AssignedById = User.UserId(),
            TeamId = teamId,
            StartDate = dto.StartDate,
            DueDate = dto.DueDate,
            Priority = dto.Priority
        };
        db.ProjectTasks.Add(task);
        db.History.Add(new ProjectHistory
        {
            ProjectId = projectId,
            TeamId = task.TeamId,
            PerformedById = User.UserId(),
            Action = $"Task '{task.Title}' created"
        });
        await db.SaveChangesAsync();
        await transaction.CommitAsync();
        return CreatedAtAction(nameof(GetAll), new { projectId }, new { task.Id });
    }
~~~


### UpdateStatus (lines 80–128)

Find active visible project and task, validate the enum, branch by caller role/assignment and permitted transitions. Apply status, clear review metadata when the target is outside InReview, add history and save.

~~~csharp
    [HttpPut("{taskId}/status"), Authorize(Roles = "Manager,TeamLead,Employee")]
    public async Task<IActionResult> UpdateStatus(int projectId, int taskId, TaskStatusDto dto)
    {
        if (!await db.Projects.VisibleTo(User).AnyAsync(p => p.Id == projectId && p.Status == ProjectStatus.Active))
            return NotFound();
        if (!Enum.IsDefined(dto.Status)) return BadRequest("Invalid task status");

        var task = await db.ProjectTasks.FirstOrDefaultAsync(t => t.Id == taskId && t.ProjectId == projectId);
        if (task is null) return NotFound();

        if (!User.IsInRole(nameof(UserRole.Manager)))
        {
            if (task.AssignedToId != User.UserId()) return Forbid();
            if (task.Status == WorkStatus.Completed) return Conflict("Completed tasks cannot be reopened");
            if (task.Status == WorkStatus.InReview && dto.Status != WorkStatus.InReview)
                return Conflict("The task is waiting for review");
            if (task.Status == WorkStatus.Todo && dto.Status != WorkStatus.InProgress)
                return BadRequest("Start a task before changing its status");
            if (dto.Status == WorkStatus.InReview && task.Status != WorkStatus.InProgress)
                return BadRequest("Move the task to In Progress before submitting it for review");
            if (task.Status == WorkStatus.InProgress && dto.Status != WorkStatus.InReview)
                return BadRequest("Submit an in-progress task for review");
        }
        else if (dto.Status is WorkStatus.InReview or WorkStatus.Completed)
        {
            return BadRequest("Use the review endpoint to approve a task");
        }
        else if (task.Status == WorkStatus.Completed && dto.Status != WorkStatus.Completed)
        {
            return Conflict("Completed tasks cannot be reopened");
        }

        task.Status = dto.Status;
        if (dto.Status != WorkStatus.InReview)
        {
            task.ReviewedById = null;
            task.ReviewedAt = null;
        }
        db.History.Add(new ProjectHistory
        {
            ProjectId = projectId,
            TeamId = task.TeamId,
            PerformedById = User.UserId(),
            Action = $"Task '{task.Title}' status changed to {dto.Status}"
        });
        await db.SaveChangesAsync();
        return NoContent();
    }
~~~


### Review (lines 129–162)

Find task under a visible active project. For Lead require an owned team and another assignee. InReview is required. Change status to Completed or InProgress, set reviewer/time, record history and save.

~~~csharp
    [HttpPut("{taskId}/review"), Authorize(Roles = "Manager,TeamLead")]
    public async Task<IActionResult> Review(int projectId, int taskId, TaskReviewDto dto)
    {
        if (!await db.Projects.VisibleTo(User).AnyAsync(p => p.Id == projectId && p.Status == ProjectStatus.Active))
            return NotFound();
        var task = await db.ProjectTasks.FirstOrDefaultAsync(t => t.Id == taskId && t.ProjectId == projectId);
        if (task is null) return NotFound();
        if (User.IsInRole(nameof(UserRole.TeamLead)))
        {
            if (!await db.Teams.AnyAsync(team => team.Id == task.TeamId &&
                    team.TeamLeadId == User.UserId()))
                return Forbid();
            if (task.AssignedToId == User.UserId()) return Forbid();
        }
        if (task.Status != WorkStatus.InReview) return Conflict("Only tasks in review can be approved or rejected");

        task.Status = dto.Approve ? WorkStatus.Completed : WorkStatus.InProgress;
        task.ReviewedById = User.UserId();
        task.ReviewedAt = DateTime.UtcNow;

        var reviewAction = dto.Approve ? "approved" : "returned for changes";
        db.History.Add(new ProjectHistory
        {
            ProjectId = projectId,
            TeamId = task.TeamId,
            PerformedById = User.UserId(),
            Action = $"Task '{task.Title}' {reviewAction}"
        });

        await db.SaveChangesAsync();
        return NoContent();
    }
}
~~~


## Action-by-action dry run

| Action | Input and caller | Important statement and expected observation |
|---|---|---|
| GetAll | App sends projectId 12 for each selected Workspace or active Lead project. | The visibility query checks project membership first. An Employee assigned task 31 but not task 32 gets only task 31. The DueDate sort and TaskDto projection execute as a SQL query. |
| Create | Team Lead sends route projectId plus a TaskCreateDto with a title, due date and existing employee ID. | Select casts team.Id to nullable int so FirstOrDefaultAsync can signal no team. The TeamId criterion is optional. Add stages ProjectTask and History before SaveChangesAsync assigns the task ID. 201 points at GetAll and includes the new ID. |
| UpdateStatus | TaskDetailsModal sends status 2 for assigned task 31. | Matching project/task IDs are required and an assignee can only take the supported path. Starting yields 204. On a successful change away from review status, review markers are cleared. A Manager's allowed direct target states are Todo and InProgress, subject to the completed-task guard. |
| Review | Review button sends approve false on a task in state 4. | A Team Lead's Teams query checks ownership. Review fields are recorded even on rejection. Task 31 becomes 2 and can resubmit with status 4. An eligible second review with approve true yields status 3. |

Think of await using as async disposal. It ensures the staffing transaction is disposed on early exit. The input checks run before SaveChangesAsync, so a failed create does not persist the staged records. Review and status save the task and history together through the scoped DbContext.

## Practical example

Employee 24 starts task 31, submits, and sees Completed after authorized approval.

## Viva practice

**Who reviews a lead's self-assigned work?** The project Manager can review it.

## Revision

Create is TeamLead-only and uses staffing coordination to choose a valid team. UpdateStatus distinguishes Manager changes from assignee transitions. Review rejects self-review by a Team Lead and stores the reviewer and time. EF writes status and history.

[API reference](../../08_API_Reference.md) · [Business rules](../../12_Business_Logic.md)

# backend.Api/Controllers/DashboardController.cs

[Open actual source](../../../backend.Api/Controllers/DashboardController.cs) · [Study index](../../00_START_HERE.md)

## Purpose

Return read-only project, task, roster and file statistics.

## Dependencies, types and declarations

Summary groups visible projects/tasks. TeamLead focuses on active led teams and open-work counts. Project first checks scope and reports appropriate task and member counts plus visible files.

- Line 1. **using Microsoft.AspNetCore.Authorization;** supplies identity and role attributes.
- Line 2. **using Microsoft.AspNetCore.Mvc;** supplies controller types and route/model-binding attributes.
- Line 3. **using Microsoft.EntityFrameworkCore;** supplies LINQ query execution and EF model/provider operations.
- Line 4. **using backend.Api.Data;** supplies AppDbContext.
- Line 5. **using backend.Api.DTOs;** supplies HTTP data contracts.
- Line 6. **using backend.Api.Helpers;** supplies visibility, claims or staffing extensions.
- Line 7. **using backend.Api.Models;** supplies entities and enums.
- Line 9. **namespace backend.Api.Controllers;** supplies groups this file’s declarations.

## Connections and functions

- **Summary** GET /api/dashboard/summary. Roles Any. Input —. Result 200 project/task aggregates, user/manager counts per role. Storage Projects, ProjectTasks, Users aggregate. React caller App / Overview.
- **TeamLead** GET /api/dashboard/team-lead. Roles L. Input —. Result 200 active-team, roster, status, overdue and workload counts. Storage Teams, TeamMembers and ProjectTasks aggregate. React caller App / TeamLeadDashboard.
- **Project** GET /api/dashboard/project/{id}. Roles Any. Input —. Result 200 scoped task, member and file counts, 404. Storage Projects, tasks, memberships and Files aggregate. React caller App / ProjectView.
- **Summary** (line 16). Group visible projects and scoped tasks by status and compute Admin-only organization counters. Return values and chart labels in an anonymous object.
- **TeamLead** (line 52). Use active visible project IDs to select led teams, count status buckets, overdue tasks and unique employees.
- **Project** (line 78). Check project visibility. Apply caller task scope, aggregate work and members and count accessible files.

## Code walkthrough

### Dependencies and class state (lines 1–14)

Summary groups visible projects/tasks. TeamLead focuses on active led teams and open-work counts. Project first checks scope and reports appropriate task and member counts plus visible files.

~~~csharp
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using backend.Api.Data;
using backend.Api.DTOs;
using backend.Api.Helpers;
using backend.Api.Models;

namespace backend.Api.Controllers;

[ApiController, Route("api/[controller]"), Authorize]
public class DashboardController(AppDbContext db) : ControllerBase
{
    // Pie chart: how many projects are Active / Completed / OnHold
~~~


### Summary (lines 15–50)

Group visible projects and scoped tasks by status and compute Admin-only organization counters. Return values and chart labels in an anonymous object.

~~~csharp
    [HttpGet("summary")]
    public async Task<IActionResult> Summary()
    {
        var groups = await db.Projects.VisibleTo(User).GroupBy(p => p.Status)
            .Select(g => new { g.Key, Count = g.Count() }).ToListAsync();

        var chart = Enum.GetValues<ProjectStatus>()
            .Select(s => new ChartItem(s.ToString(), groups.FirstOrDefault(g => g.Key == s)?.Count ?? 0));

        var visibleProjectIds = db.Projects.VisibleTo(User).Select(p => p.Id);
        var taskQuery = db.ProjectTasks.Where(t => visibleProjectIds.Contains(t.ProjectId));
        if (User.IsInRole(nameof(UserRole.Employee)))
            taskQuery = taskQuery.Where(t => t.AssignedToId == User.UserId());
        else if (User.IsInRole(nameof(UserRole.TeamLead)))
            taskQuery = taskQuery.Where(t => t.Team != null && t.Team.TeamLeadId == User.UserId());
        var taskGroups = await taskQuery.GroupBy(t => t.Status)
            .Select(g => new { g.Key, Count = g.Count() }).ToListAsync();
        var taskChart = Enum.GetValues<WorkStatus>()
            .Select(s => new ChartItem(s.ToString(), taskGroups.FirstOrDefault(g => g.Key == s)?.Count ?? 0));

        var users = User.IsInRole("Admin")
            ? await db.Users.CountAsync(u => u.IsActive && u.Role != UserRole.Admin)
            : (int?)null;
        var projectManagers = User.IsInRole("Admin")
            ? await db.Users.CountAsync(user => user.Role == UserRole.Manager && user.IsActive)
            : (int?)null;

        return Ok(new
        {
            projectsByStatus = chart,
            tasksByStatus = taskChart,
            totalUsers = users,
            totalProjectManagers = projectManagers
        });
    }
~~~


### TeamLead (lines 51–76)

Use active visible project IDs to select led teams, count status buckets, overdue tasks and unique employees.

~~~csharp
    [HttpGet("team-lead"), Authorize(Roles = "TeamLead")]
    public async Task<IActionResult> TeamLead()
    {
        var userId = User.UserId();
        var projectIds = db.Projects.VisibleTo(User).Where(project => project.Status == ProjectStatus.Active)
            .Select(project => project.Id);
        var teams = db.Teams.Where(team => team.TeamLeadId == userId && projectIds.Contains(team.ProjectId));
        var teamIds = teams.Select(team => team.Id);
        var tasks = db.ProjectTasks.Where(task => task.TeamId.HasValue && teamIds.Contains(task.TeamId.Value));
        var today = DateTime.UtcNow;

        return Ok(new
        {
            totalTeamMembers = await db.TeamMembers.Where(member => teamIds.Contains(member.TeamId))
                .Select(member => member.UserId).Distinct().CountAsync(),
            totalTasks = await tasks.CountAsync(),
            pendingTasks = await tasks.CountAsync(task => task.Status == WorkStatus.Todo),
            inProgressTasks = await tasks.CountAsync(task => task.Status == WorkStatus.InProgress),
            reviewTasks = await tasks.CountAsync(task => task.Status == WorkStatus.InReview),
            completedTasks = await tasks.CountAsync(task => task.Status == WorkStatus.Completed),
            overdueTasks = await tasks.CountAsync(task => task.DueDate < today &&
                task.Status != WorkStatus.Completed)
        });
    }

    // Pie chart: task breakdown for one project + overall progress
~~~


### Project (lines 77–109)

Check project visibility. Apply caller task scope, aggregate work and members and count accessible files.

~~~csharp
    [HttpGet("project/{id}")]
    public async Task<IActionResult> Project(int id)
    {
        if (!await db.Projects.VisibleTo(User).AnyAsync(p => p.Id == id)) return NotFound();

        var projectTasks = db.ProjectTasks.Where(t => t.ProjectId == id);
        if (User.IsInRole(nameof(UserRole.TeamLead)))
            projectTasks = projectTasks.Where(task =>
                task.Team != null && task.Team.TeamLeadId == User.UserId());
        else if (User.IsInRole(nameof(UserRole.Employee)))
            projectTasks = projectTasks.Where(task => task.AssignedToId == User.UserId());
        var groups = await projectTasks
            .GroupBy(t => t.Status).Select(g => new { g.Key, Count = g.Count() }).ToListAsync();

        var tasks = Enum.GetValues<WorkStatus>()
            .Select(s => new ChartItem(s.ToString(), groups.FirstOrDefault(g => g.Key == s)?.Count ?? 0)).ToList();

        var total = tasks.Sum(t => t.Value);
        var done = tasks.First(t => t.Label == nameof(WorkStatus.Completed)).Value;

        return Ok(new
        {
            tasksByStatus = tasks,
            progress = total == 0 ? 0 : done * 100 / total,
            memberCount = User.IsInRole(nameof(UserRole.TeamLead))
                ? await db.TeamMembers.CountAsync(member =>
                    member.Team.ProjectId == id && member.Team.TeamLeadId == User.UserId())
                : await db.ProjectMembers.CountAsync(m => m.ProjectId == id),
            fileCount = await db.Files.VisibleTo(User).CountAsync(f => f.ProjectId == id)
        });
    }
}
~~~


## Read-only example

Suppose tasks are one Todo, two InProgress, one InReview and one Completed. An eligible Manager gets all five in the project breakdown and 20 percent progress. An Employee who sees two tasks including the Completed one gets 50 percent. Summary uses Enum.GetValues to include buckets even when there are no rows. TeamLead counts distinct TeamMembers user IDs across active eligible teams. Project's Lead member count counts membership rows, so the same person on multiple teams can influence the count.

## Practical example

One Todo and one Completed task in scope appear in their respective buckets.

## Viva practice

**Why can two users see different totals?** The server aggregates after role/resource filtering.

## Revision

Summary groups visible projects/tasks. TeamLead focuses on active led teams and open-work counts. Project first checks scope and reports appropriate task and member counts plus visible files.

[API reference](../../08_API_Reference.md) · [Business rules](../../12_Business_Logic.md)

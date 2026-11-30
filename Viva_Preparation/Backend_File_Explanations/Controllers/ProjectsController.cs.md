# backend.Api/Controllers/ProjectsController.cs

[Open actual source](../../../backend.Api/Controllers/ProjectsController.cs) · [Study index](../../00_START_HERE.md)

## Purpose

Manage project lifecycle, staffing and scoped history, and produce role-sensitive progress.

## Dependencies, types and declarations

Projects.GetAll projects completion via average of 100/0. Get scopes lead roster. History includes lead-specific filtering and limit. Create inserts project then history. Update rechecks staffing when activating. Membership changes coordinate under an application lock.
  
- Line 1. **using Microsoft.AspNetCore.Authorization;** supplies identity and role attributes.
- Line 2. **using Microsoft.AspNetCore.Mvc;** supplies controller types and route/model-binding attributes.
- Line 3. **using Microsoft.EntityFrameworkCore;** supplies LINQ query execution and EF model/provider operations.
- Line 4. **using backend.Api.Data;** supplies AppDbContext.
- Line 5. **using backend.Api.DTOs;** supplies HTTP data contracts.
- Line 6. **using backend.Api.Helpers;** supplies visibility, claims or staffing extensions.
- Line 7. **using backend.Api.Models;** supplies entities and enums.
- Line 9. **namespace backend.Api.Controllers;** supplies groups this file’s declarations.

## Connections and functions

- **GetAll** GET /api/projects. Roles Any. Input ?status (optional). Result 200 ProjectListDto[]. Storage Projects, Users, memberships, ProjectTasks read. React caller App workspace / ProjectsPage.
- **Get** GET /api/projects/{id}. Roles Any. Input —. Result 200 ProjectDetailDto, 404. Storage Projects, Users, memberships read. React caller App / ProjectView.
- **History** GET /api/projects/{id}/history. Roles A,M,L,E. Input —. Result 200 HistoryDto[], 404. Storage Projects and History read, scoped to relevant teams for lead. React caller App history / ProjectView.
- **Create** POST /api/projects. Roles A. Input ProjectSaveDto. Result 200 {id}, 400. Storage Manager check; insert Projects and History. React caller ProjectsPage / ProjectForm.
- **Update** PUT /api/projects/{id}. Roles A. Input ProjectSaveDto. Result 204, 400, 404, 409. Storage Projects update; check staffing; History insert. React caller ProjectView / ProjectForm.
- **Delete** DELETE /api/projects/{id}. Roles A. Input —. Result 204, 404. Storage Projects delete, subject to DB relations. React caller —.
- **AddMember** POST /api/projects/{id}/members. Roles A,M. Input AddMemberDto. Result 200 empty, 404, 409. Storage ProjectMembers/History insert, Users and staffing check. React caller —.
- **AddMembers** POST /api/projects/{id}/members/bulk. Roles M. Input AddMembersDto. Result 200 {addedCount}, 400, 404, 409. Storage ProjectMembers/History insert, check roster. React caller ProjectView / MemberForm.
- **RemoveMember** DELETE /api/projects/{id}/members/{userId}. Roles A,M. Input —. Result 204, 404, 409. Storage Remove TeamMembers and ProjectMembers; history insert and task check. React caller ProjectView.
- **Log** (line 14). Stage a History row with project ID, action string and caller ID. The caller controls saving.
- **GetAll** (line 18). Optionally filter ProjectStatus. Order by start date, project summary DTO and count roster or distinct led employees. Average completed task flags in the role-specific scope.
- **Get** (line 40). Project one visible project and associated members into DTOs. Limit lead roster to members of led teams. Return 404 if absent.
- **History** (line 55). Validate project visibility. Lead query scopes team and legacy entries, orders by time and ID, takes eight, then emits HistoryDto rows.
- **Create** (line 75). Validate Manager role and active account. Save project to get its ID. Stage project creation in history, save again and return ID.
- **Update** (line 98). Validate status and active Manager. Acquire staffing transaction, find project, verify both employee and lead conflicts on reactivation, apply edits, log/save/commit.
- **Delete** (line 128). Find project by ID. Mark it deleted and save. SQL relationships affect how dependent rows are treated.
- **AddMember** (line 139). Lock, check visible active project, duplicate member, active Employee and other active project. Stage link and history, save and commit.
- **AddMembers** (line 159). Distinct input IDs, reject empty input, then validate all selections. Skip existing project links, reject an all-existing request or other project conflicts, add links and history, return addedCount.
- **RemoveMember** (line 196). Lock, locate the membership, block open tasks, remove matching team memberships and project link, save history and commit.

## Code walkthrough

### Dependencies and class state (lines 1–13)

Projects.GetAll projects completion via average of 100/0. Get scopes lead roster. History includes lead-specific filtering and limit. Create inserts project then history. Update rechecks staffing when activating. Membership changes coordinate under an application lock.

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
public class ProjectsController(AppDbContext db) : ControllerBase
{
~~~


### Log (lines 14–16)

Stage a History row with project ID, action string and caller ID. The caller controls saving.

~~~csharp
    private void Log(int projectId, string action) =>
        db.History.Add(new ProjectHistory { ProjectId = projectId, Action = action, PerformedById = User.UserId() });
~~~


### GetAll (lines 17–38)

Optionally filter ProjectStatus. Order by start date, project summary DTO and count roster or distinct led employees. Average completed task flags in the role-specific scope.

~~~csharp
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] ProjectStatus? status)
    {
        var q = db.Projects.VisibleTo(User);
        if (status.HasValue) q = q.Where(p => p.Status == status);
        var userId = User.UserId();
        var isTeamLead = User.IsInRole(nameof(UserRole.TeamLead));
        var isEmployee = User.IsInRole(nameof(UserRole.Employee));

        var list = await q.OrderByDescending(p => p.StartDate).Select(p => new ProjectListDto(
            p.Id, p.Name, p.Status, p.StartDate, p.EndDate, p.Manager.FullName,
            isTeamLead
                ? p.Teams.Where(team => team.TeamLeadId == userId)
                    .SelectMany(team => team.Members).Select(member => member.UserId).Distinct().Count()
                : p.Members.Count,
            (int)(p.Tasks.Where(task => (!isTeamLead || task.Team != null && task.Team.TeamLeadId == userId) &&
                    (!isEmployee || task.AssignedToId == userId))
                .Average(task => task.Status == WorkStatus.Completed ? (double?)100 : 0) ?? 0)
        )).ToListAsync();
        return Ok(list);
    }
~~~


### Get (lines 39–53)

Project one visible project and associated members into DTOs. Limit lead roster to members of led teams. Return 404 if absent.

~~~csharp
    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
    {
        var userId = User.UserId();
        var isTeamLead = User.IsInRole(nameof(UserRole.TeamLead));
        var p = await db.Projects.VisibleTo(User).Where(x => x.Id == id).Select(x => new ProjectDetailDto(
            x.Id, x.Name, x.Description, x.StartDate, x.EndDate, x.Status, x.ManagerId, x.Manager.FullName,
            x.Members.Where(m => !isTeamLead || x.Teams.Any(t => t.TeamLeadId == userId &&
                    t.Members.Any(tm => tm.UserId == m.UserId)))
                .Select(m => new MemberDto(m.UserId, m.User.FullName, m.User.Email,
                    m.User.Designation, m.JoinedAt)).ToList()
        )).FirstOrDefaultAsync();
        return p is null ? NotFound() : Ok(p);
    }
~~~


### History (lines 54–73)

Validate project visibility. Lead query scopes team and legacy entries, orders by time and ID, takes eight, then emits HistoryDto rows.

~~~csharp
    [HttpGet("{id}/history"), Authorize(Roles = "Admin,Manager,TeamLead,Employee")]
    public async Task<IActionResult> History(int id)
    {
        if (!await db.Projects.VisibleTo(User).AnyAsync(p => p.Id == id)) return NotFound();
        var history = db.History.Where(entry => entry.ProjectId == id);
        var isTeamLead = User.IsInRole(nameof(UserRole.TeamLead));
        if (isTeamLead)
        {
            var leadId = User.UserId();
            history = history.Where(entry => entry.Team == null
                ? entry.PerformedById == leadId || entry.Action.StartsWith("Status changed: ")
                : entry.Team.TeamLeadId == leadId);
        }

        history = history.OrderByDescending(entry => entry.CreatedAt).ThenByDescending(entry => entry.Id);
        if (isTeamLead) history = history.Take(8);
        return Ok(await history.Select(entry => new HistoryDto(
            entry.Id, entry.Action, entry.PerformedBy.FullName, entry.CreatedAt)).ToListAsync());
    }
~~~


### Create (lines 74–96)

Validate Manager role and active account. Save project to get its ID. Stage project creation in history, save again and return ID.

~~~csharp
    [HttpPost, Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(ProjectSaveDto dto)
    {
        if (!await db.Users.AnyAsync(u => u.Id == dto.ManagerId &&
            u.Role == UserRole.Manager && u.IsActive))
            return BadRequest("Selected user is not an active manager");

        var p = new Project
        {
            Name = dto.Name,
            Description = dto.Description,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            Status = dto.Status,
            ManagerId = dto.ManagerId
        };
        db.Projects.Add(p);
        await db.SaveChangesAsync();
        Log(p.Id, $"Project '{p.Name}' created");
        await db.SaveChangesAsync();
        return Ok(new { p.Id });
    }
~~~


### Update (lines 97–126)

Validate status and active Manager. Acquire staffing transaction, find project, verify both employee and lead conflicts on reactivation, apply edits, log/save/commit.

~~~csharp
    [HttpPut("{id}"), Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(int id, ProjectSaveDto dto)
    {
        if (!Enum.IsDefined(dto.Status)) return BadRequest("Invalid project status");
        await using var transaction = await db.BeginUpdateAsync();
        var p = await db.Projects.FindAsync(id);
        if (p is null) return NotFound();
        if (!await db.Users.AnyAsync(u => u.Id == dto.ManagerId &&
            u.Role == UserRole.Manager && u.IsActive))
            return BadRequest("Selected user is not an active manager");
        if (p.Status != ProjectStatus.Active && dto.Status == ProjectStatus.Active)
        {
            var employees = await db.ProjectMembers.Where(member => member.ProjectId == id)
                .Select(member => member.UserId)
                .Union(db.TeamMembers.Where(member => member.Team.ProjectId == id).Select(member => member.UserId))
                .ToArrayAsync();
            var leads = await db.Teams.Where(team => team.ProjectId == id)
                .Select(team => team.TeamLeadId).Distinct().ToArrayAsync();
            if (await db.EmployeesHaveOtherActiveProject(id, employees) ||
                await db.LeadsHaveOtherActiveProject(id, leads))
                return Conflict("An employee or Team Lead already belongs to another active project");
        }
        if (p.Status != dto.Status) Log(id, $"Status changed: {p.Status} → {dto.Status}");
        p.Name = dto.Name; p.Description = dto.Description; p.StartDate = dto.StartDate;
        p.EndDate = dto.EndDate; p.Status = dto.Status; p.ManagerId = dto.ManagerId;
        await db.SaveChangesAsync();
        await transaction.CommitAsync();
        return NoContent();
    }
~~~


### Delete (lines 127–137)

Find project by ID. Mark it deleted and save. SQL relationships affect how dependent rows are treated.

~~~csharp
    [HttpDelete("{id}"), Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var p = await db.Projects.FindAsync(id);
        if (p is null) return NotFound();
        db.Projects.Remove(p);
        await db.SaveChangesAsync();
        return NoContent();
    }

    // Keep the single-member endpoint for existing integrations.
~~~


### AddMember (lines 138–157)

Lock, check visible active project, duplicate member, active Employee and other active project. Stage link and history, save and commit.

~~~csharp
    [HttpPost("{id}/members"), Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> AddMember(int id, AddMemberDto dto)
    {
        await using var transaction = await db.BeginUpdateAsync();
        if (!await db.Projects.VisibleTo(User).AnyAsync(p => p.Id == id && p.Status == ProjectStatus.Active))
            return NotFound();
        if (await db.ProjectMembers.AnyAsync(m => m.ProjectId == id && m.UserId == dto.UserId))
            return Conflict("Already a member");
        var emp = await db.Users.FirstOrDefaultAsync(u =>
            u.Id == dto.UserId && u.Role == UserRole.Employee && u.IsActive);
        if (emp is null) return NotFound("Active employee not found");
        if (await db.EmployeesHaveOtherActiveProject(id, [emp.Id]))
            return Conflict("This employee already belongs to another active project");
        db.ProjectMembers.Add(new ProjectMember { ProjectId = id, UserId = dto.UserId });
        Log(id, $"{emp.FullName} added to the project");
        await db.SaveChangesAsync();
        await transaction.CommitAsync();
        return Ok();
    }
~~~


### AddMembers (lines 158–194)

Distinct input IDs, reject empty input, then validate all selections. Skip existing project links, reject an all-existing request or other project conflicts, add links and history, return addedCount.

~~~csharp
    [HttpPost("{id}/members/bulk"), Authorize(Roles = "Manager")]
    public async Task<IActionResult> AddMembers(int id, AddMembersDto dto)
    {
        if (dto.UserIds is null || dto.UserIds.Length == 0)
            return BadRequest("Select at least one employee");
        await using var transaction = await db.BeginUpdateAsync();
        if (!await db.Projects.VisibleTo(User).AnyAsync(p => p.Id == id && p.Status == ProjectStatus.Active))
            return NotFound();

        var userIds = dto.UserIds.Distinct().ToArray();
        var employees = await db.Users
            .Where(u => userIds.Contains(u.Id) && u.Role == UserRole.Employee && u.IsActive)
            .ToListAsync();
        if (employees.Count != userIds.Length)
            return BadRequest("All selected users must be active employees");

        var existingIds = await db.ProjectMembers
            .Where(m => m.ProjectId == id && userIds.Contains(m.UserId))
            .Select(m => m.UserId)
            .ToListAsync();
        var existing = existingIds.ToHashSet();
        var newMembers = employees.Where(employee => !existing.Contains(employee.Id)).ToList();
        if (newMembers.Count == 0)
            return Conflict("All selected employees are already in this project");
        if (await db.EmployeesHaveOtherActiveProject(id, newMembers.Select(employee => employee.Id).ToArray()))
            return Conflict("A selected employee already belongs to another active project");

        db.ProjectMembers.AddRange(newMembers.Select(employee =>
            new ProjectMember { ProjectId = id, UserId = employee.Id }));
        foreach (var employee in newMembers)
            Log(id, $"{employee.FullName} added to the project");

        await db.SaveChangesAsync();
        await transaction.CommitAsync();
        return Ok(new { addedCount = newMembers.Count });
    }
~~~


### RemoveMember (lines 195–217)

Lock, locate the membership, block open tasks, remove matching team memberships and project link, save history and commit.

~~~csharp
    [HttpDelete("{id}/members/{userId}"), Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> RemoveMember(int id, int userId)
    {
        await using var transaction = await db.BeginUpdateAsync();
        if (!await db.Projects.VisibleTo(User).AnyAsync(p => p.Id == id && p.Status == ProjectStatus.Active))
            return NotFound();
        var m = await db.ProjectMembers.Include(x => x.User)
            .FirstOrDefaultAsync(x => x.ProjectId == id && x.UserId == userId);
        if (m is null) return NotFound();
        if (await db.ProjectTasks.AnyAsync(task => task.ProjectId == id &&
                task.AssignedToId == userId && task.Status != WorkStatus.Completed))
            return Conflict("Reassign the employee's active tasks before removing them");
        var teamMembers = await db.TeamMembers.Where(member =>
            member.Team.ProjectId == id && member.UserId == userId).ToListAsync();
        db.TeamMembers.RemoveRange(teamMembers);
        db.ProjectMembers.Remove(m);
        Log(id, $"{m.User.FullName} removed from the project");
        await db.SaveChangesAsync();
        await transaction.CommitAsync();
        return NoContent();
    }
}
~~~


## Query and write behavior

- GetAll starts from the role-filtered IQueryable. Optional status adds another SQL predicate. The ternary counts distinct led employees for a Lead and project membership rows otherwise. Casting the average to int truncates the percentage.
- Get accepts an ID and projects project fields and a member list. It scopes that nested member list to teams a requesting lead runs. The response can be 404 even for an ID present in SQL.
- History sorts by Recorded UTC time (CreatedAt) and Id. The lead rule associates matching team entries and handles limited legacy status/actor entries. For leads the action applies Take(8).
- Create gathers a valid Manager FK, saves the Project to receive its ID, writes history, and saves again. These two calls are separate so review them when discussing failure boundaries.
- Update obtains a transaction before reading project state. Activating a formerly non-active project checks both direct and team employee assignments and all its leads. After success the fields change and a status history row is added when status differs.
- AddMember and AddMembers use the same active-project staffing rule. In bulk, [24,24,25] becomes two choices. If 24 is already a member and 25 is eligible, addedCount is 1. The single add returns 409 for an existing member.
- RemoveMember blocks unfinished assigned work. On success it removes the project roster row and this Employee's team memberships in the project, then saves history. Delete handles removal of the whole Project through EF and relational rules.

## Practical example

One of three visible tasks Completed gives progress 33.

## Viva practice

**What changes project progress?** A task entering Completed affects the calculated percentage. Project status is changed separately.

## Revision

Projects.GetAll projects completion via average of 100/0. Get scopes lead roster. History includes lead-specific filtering and limit. Create inserts project then history. Update rechecks staffing when activating. Membership changes coordinate under an application lock.

[API reference](../../08_API_Reference.md) · [Business rules](../../12_Business_Logic.md)

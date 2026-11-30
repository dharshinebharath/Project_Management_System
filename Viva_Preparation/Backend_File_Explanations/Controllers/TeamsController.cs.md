# backend.Api/Controllers/TeamsController.cs

[Open actual source](../../../backend.Api/Controllers/TeamsController.cs) · [Study index](../../00_START_HERE.md)

## Purpose

Manage internal teams, eligible people, resources and presentation DTOs.

## Dependencies, types and declarations

JSON and multipart wrappers feed shared create/update methods. Update diffs rosters, protects unfinished work, inserts missing project membership and preserves existing team resources. SaveTeam stages disk files then saves and commits; failure deletes staged files.

- Line 1. **using Microsoft.AspNetCore.Authorization;** supplies identity and role attributes.
- Line 2. **using Microsoft.AspNetCore.Mvc;** supplies controller types and route/model-binding attributes.
- Line 3. **using Microsoft.EntityFrameworkCore;** supplies LINQ query execution and EF model/provider operations.
- Line 4. **using Microsoft.EntityFrameworkCore.Storage;** supplies EF database transaction types.
- Line 5. **using backend.Api.Data;** supplies AppDbContext.
- Line 6. **using backend.Api.DTOs;** supplies HTTP data contracts.
- Line 7. **using backend.Api.Helpers;** supplies visibility, claims or staffing extensions.
- Line 8. **using backend.Api.Models;** supplies entities and enums.
- Line 10. **namespace backend.Api.Controllers;** supplies groups this file’s declarations.

## Connections and functions

- **GetAll** GET /api/projects/{projectId}/teams. Roles Any. Input —. Result 200 TeamDto[], 404. Storage Teams, membership, tasks and resources read. React caller App / ProjectView apart from Admin.
- **Mine** GET /api/teams/mine. Roles Any. Input —. Result 200 TeamDto[], 403 on unrecognized role. Storage Visible teams and nested data read. React caller —.
- **AvailablePeople** GET /api/projects/{projectId}/teams/available-people. Roles M. Input —. Result 200 UserDto[], 404. Storage Users, project/team membership and lead scope read. React caller ProjectView / TeamForm.
- **Create** POST /api/projects/{projectId}/teams. Roles M. Input TeamCreateDto JSON. Result 201 {id}, 400, 404, 409. Storage Teams, memberships and History insert. React caller TeamForm submits multipart instead.
- **CreateWithResources** POST /api/projects/{projectId}/teams. Roles M. Input Multipart name, teamLeadId, employeeIds, resources. Result 201 {id}, 400, 404, 409. Storage Same as JSON plus Files and Uploads. React caller ProjectView / TeamForm.
- **Update** PUT /api/projects/{projectId}/teams/{teamId}. Roles M. Input TeamUpdateDto JSON. Result 204, 400, 404, 409. Storage Teams and memberships update, History insert. React caller TeamForm submits multipart instead.
- **UpdateWithResources** PUT /api/projects/{projectId}/teams/{teamId}. Roles M. Input Multipart name, teamLeadId, employeeIds, resources. Result 204, 400, 404, 409. Storage Same as JSON plus optional Files and Uploads. React caller ProjectView / TeamForm.
- **GetAll** (line 16). Check visible project. Limit TeamLead and Employee to their teams. Project using ToTeamDtos and sort by team name.
- **Mine** (line 32). Start with visible project IDs, apply role scope and return teams ordered by project and name.
- **AvailablePeople** (line 50). Check project visibility and exclude employees/leads assigned to another active project. Return eligible active users as UserDto.
- **Create** (line 67). Dispatch JSON body DTO to CreateTeam with an empty resource list.
- **CreateWithResources** (line 71). Bind roster scalars and uploaded files from multipart, build a DTO and forward to CreateTeam.
- **CreateTeam** (line 75). Check sizes and acquire staffing lock. Validate project, lead, duplicate team name, active distinct employees and conflicts. Add project links, team roster and history, then SaveTeam.
- **Update** (line 119). Dispatch JSON update DTO to shared UpdateTeam with no new files.
- **UpdateWithResources** (line 123). Build a TeamUpdateDto from multipart roster values and pass resources to UpdateTeam.
- **UpdateTeam** (line 127). Lock and load the team with roster. Validate name/lead and calculate added and removed IDs with sets. Guard open work before removing employees or changing lead. Update fields, stage roster/project links and history, then SaveTeam.
- **HasInvalidResources** (line 186). Given upload files, return true if an item is empty, over 20 MB, or total size is over 24 MB.
- **SaveTeam** (line 190). Write resources with generated names, attach metadata, save SQL changes and commit the passed transaction. On failure delete newly written paths, then rethrow.
- **IsActiveTeamLead** (line 228). Given a user ID, asynchronously check whether that active user has TeamLead role.
- **AreActiveEmployees** (line 232). Count matches for employeeIds against active Employees and compare to the number of input IDs.
- **AddProjectMembers** (line 236). Query project links that already exist and stage only the missing employee IDs.
- **ToTeamDtos** (line 244). Return an IQueryable projection with project/lead info, ordered members, status bucket counts, overdue tasks and role-filtered resources.

## Code walkthrough

### Dependencies and class state (lines 1–14)

JSON and multipart wrappers feed shared create/update methods. Update diffs rosters, protects unfinished work, inserts missing project membership and preserves existing team resources. SaveTeam stages disk files then saves and commits; failure deletes staged files.

~~~csharp
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using backend.Api.Data;
using backend.Api.DTOs;
using backend.Api.Helpers;
using backend.Api.Models;

namespace backend.Api.Controllers;

[ApiController, Route("api/projects/{projectId}/teams"), Authorize]
public class TeamsController(AppDbContext db, IWebHostEnvironment env) : ControllerBase
{
~~~


### GetAll (lines 15–30)

Check visible project. Limit TeamLead and Employee to their teams. Project using ToTeamDtos and sort by team name.

~~~csharp
    [HttpGet]
    public async Task<IActionResult> GetAll(int projectId)
    {
        if (!await db.Projects.VisibleTo(User).AnyAsync(project => project.Id == projectId))
            return NotFound();

        var teams = db.Teams.Where(team => team.ProjectId == projectId);
        if (User.IsInRole(nameof(UserRole.TeamLead)))
            teams = teams.Where(team => team.TeamLeadId == User.UserId());
        else if (User.IsInRole(nameof(UserRole.Employee)))
            teams = teams.Where(team => team.Members.Any(member => member.UserId == User.UserId()));

        var result = await ToTeamDtos(teams).ToListAsync();
        return Ok(result.OrderBy(team => team.Name));
    }
~~~


### Mine (lines 31–48)

Start with visible project IDs, apply role scope and return teams ordered by project and name.

~~~csharp
    [HttpGet("~/api/teams/mine")]
    public async Task<IActionResult> Mine()
    {
        var projectIds = db.Projects.VisibleTo(User).Select(project => project.Id);
        var teams = db.Teams.Where(team => projectIds.Contains(team.ProjectId));
        if (User.IsInRole(nameof(UserRole.Manager)))
            teams = teams.Where(team => team.Project.ManagerId == User.UserId());
        else if (User.IsInRole(nameof(UserRole.TeamLead)))
            teams = teams.Where(team => team.TeamLeadId == User.UserId());
        else if (User.IsInRole(nameof(UserRole.Employee)))
            teams = teams.Where(team => team.Members.Any(member => member.UserId == User.UserId()));
        else if (!User.IsInRole(nameof(UserRole.Admin)))
            return Forbid();

        var result = await ToTeamDtos(teams).ToListAsync();
        return Ok(result.OrderBy(team => team.ProjectName).ThenBy(team => team.Name));
    }
~~~


### AvailablePeople (lines 49–65)

Check project visibility and exclude employees/leads assigned to another active project. Return eligible active users as UserDto.

~~~csharp
    [HttpGet("available-people"), Authorize(Roles = "Manager")]
    public async Task<IActionResult> AvailablePeople(int projectId)
    {
        if (!await db.Projects.VisibleTo(User).AnyAsync(project => project.Id == projectId))
            return NotFound();

        var busyEmployees = db.EmployeesInOtherActiveProjects(projectId);
        var busyLeads = db.LeadsInOtherActiveProjects(projectId);
        var people = await db.Users.Where(user => user.IsActive &&
                ((user.Role == UserRole.Employee && !busyEmployees.Contains(user.Id)) ||
                 (user.Role == UserRole.TeamLead && !busyLeads.Contains(user.Id))))
            .OrderBy(user => user.FullName)
            .Select(user => new UserDto(user.Id, user.FullName, user.Email, user.Role, user.Designation, user.IsActive))
            .ToListAsync();
        return Ok(people);
    }
~~~


### Create (lines 66–69)

Dispatch JSON body DTO to CreateTeam with an empty resource list.

~~~csharp
    [HttpPost, Authorize(Roles = "Manager"), Consumes("application/json")]
    public Task<IActionResult> Create(int projectId, TeamCreateDto dto) =>
        CreateTeam(projectId, dto, []);
~~~


### CreateWithResources (lines 70–74)

Bind roster scalars and uploaded files from multipart, build a DTO and forward to CreateTeam.

~~~csharp
    [HttpPost, Authorize(Roles = "Manager"), Consumes("multipart/form-data"), RequestSizeLimit(25_000_000)]
    public Task<IActionResult> CreateWithResources(int projectId, [FromForm] string name,
        [FromForm] int teamLeadId, [FromForm] int[] employeeIds, [FromForm] List<IFormFile> resources) =>
        CreateTeam(projectId, new TeamCreateDto(name, teamLeadId, employeeIds), resources);
~~~


### CreateTeam (lines 75–117)

Check sizes and acquire staffing lock. Validate project, lead, duplicate team name, active distinct employees and conflicts. Add project links, team roster and history, then SaveTeam.

~~~csharp
    private async Task<IActionResult> CreateTeam(int projectId, TeamCreateDto dto, List<IFormFile> resources)
    {
        if (HasInvalidResources(resources))
            return BadRequest("Choose nonempty resources of up to 20 MB each and up to 24 MB total");
        await using var transaction = await db.BeginUpdateAsync();
        if (!await db.Projects.VisibleTo(User).AnyAsync(project => project.Id == projectId &&
                project.Status == ProjectStatus.Active))
            return NotFound();
        if (string.IsNullOrWhiteSpace(dto.Name) || dto.Name.Trim().Length > 120)
            return BadRequest("Team name must be between 1 and 120 characters");
        if (!await IsActiveTeamLead(dto.TeamLeadId))
            return BadRequest("Select an active Team Lead");
        if (await db.Teams.AnyAsync(team =>
                team.ProjectId == projectId && team.Name == dto.Name.Trim()))
            return Conflict("A team with this name already exists in the project");

        var employeeIds = dto.EmployeeIds.Distinct().ToArray();
        if (!await AreActiveEmployees(employeeIds))
            return BadRequest("All team members must be active employees");
        if (await db.LeadsHaveOtherActiveProject(projectId, [dto.TeamLeadId]) ||
            await db.EmployeesHaveOtherActiveProject(projectId, employeeIds))
            return Conflict("The Team Lead or a selected employee already belongs to another active project");
        await AddProjectMembers(projectId, employeeIds);

        var team = new Team
        {
            ProjectId = projectId,
            Name = dto.Name.Trim(),
            TeamLeadId = dto.TeamLeadId,
            Members = employeeIds.Select(userId => new TeamMember { UserId = userId }).ToList()
        };
        db.Teams.Add(team);
        db.History.Add(new ProjectHistory
        {
            ProjectId = projectId,
            Team = team,
            PerformedById = User.UserId(),
            Action = $"Team '{team.Name}' created"
        });
        await SaveTeam(team, resources, transaction);
        return CreatedAtAction(nameof(GetAll), new { projectId }, new { team.Id });
    }
~~~


### Update (lines 118–121)

Dispatch JSON update DTO to shared UpdateTeam with no new files.

~~~csharp
    [HttpPut("{teamId}"), Authorize(Roles = "Manager"), Consumes("application/json")]
    public Task<IActionResult> Update(int projectId, int teamId, TeamUpdateDto dto) =>
        UpdateTeam(projectId, teamId, dto, []);
~~~


### UpdateWithResources (lines 122–126)

Build a TeamUpdateDto from multipart roster values and pass resources to UpdateTeam.

~~~csharp
    [HttpPut("{teamId}"), Authorize(Roles = "Manager"), Consumes("multipart/form-data"), RequestSizeLimit(25_000_000)]
    public Task<IActionResult> UpdateWithResources(int projectId, int teamId, [FromForm] string name,
        [FromForm] int teamLeadId, [FromForm] int[] employeeIds, [FromForm] List<IFormFile> resources) =>
        UpdateTeam(projectId, teamId, new TeamUpdateDto(name, teamLeadId, employeeIds), resources);
~~~


### UpdateTeam (lines 127–185)

Lock and load the team with roster. Validate name/lead and calculate added and removed IDs with sets. Guard open work before removing employees or changing lead. Update fields, stage roster/project links and history, then SaveTeam.

~~~csharp
    private async Task<IActionResult> UpdateTeam(int projectId, int teamId, TeamUpdateDto dto, List<IFormFile> resources)
    {
        if (HasInvalidResources(resources))
            return BadRequest("Choose nonempty resources of up to 20 MB each and up to 24 MB total");
        await using var transaction = await db.BeginUpdateAsync();
        if (!await db.Projects.VisibleTo(User).AnyAsync(project => project.Id == projectId &&
                project.Status == ProjectStatus.Active))
            return NotFound();
        var team = await db.Teams.Include(item => item.Members)
            .FirstOrDefaultAsync(item => item.Id == teamId && item.ProjectId == projectId);
        if (team is null) return NotFound();
        if (string.IsNullOrWhiteSpace(dto.Name) || dto.Name.Trim().Length > 120)
            return BadRequest("Team name must be between 1 and 120 characters");
        if (!await IsActiveTeamLead(dto.TeamLeadId))
            return BadRequest("Select an active Team Lead");
        if (await db.Teams.AnyAsync(other => other.ProjectId == projectId &&
                other.Id != teamId && other.Name == dto.Name.Trim()))
            return Conflict("A team with this name already exists in the project");

        var employeeIds = dto.EmployeeIds.Distinct().ToArray();
        var existingIds = team.Members.Select(member => member.UserId).ToHashSet();
        var addedIds = employeeIds.Where(id => !existingIds.Contains(id)).ToArray();
        if (!await AreActiveEmployees(addedIds))
            return BadRequest("New team members must be active employees");
        if ((team.TeamLeadId != dto.TeamLeadId &&
                await db.LeadsHaveOtherActiveProject(projectId, [dto.TeamLeadId])) ||
            await db.EmployeesHaveOtherActiveProject(projectId, addedIds))
            return Conflict("The Team Lead or a selected employee already belongs to another active project");

        var requested = employeeIds.ToHashSet();
        var removedIds = team.Members.Where(member => !requested.Contains(member.UserId))
            .Select(member => member.UserId).ToArray();
        if (removedIds.Length > 0 && await db.ProjectTasks.AnyAsync(task =>
                task.TeamId == teamId && removedIds.Contains(task.AssignedToId ?? 0) &&
                task.Status != WorkStatus.Completed))
            return Conflict("Finish the removed employees' open team tasks before saving this team");
        if (team.TeamLeadId != dto.TeamLeadId && await db.ProjectTasks.AnyAsync(task =>
                task.TeamId == teamId && task.AssignedToId == team.TeamLeadId &&
                task.Status != WorkStatus.Completed))
            return Conflict("Finish the current Team Lead's open team tasks before changing the lead");

        await AddProjectMembers(projectId, addedIds);
        db.TeamMembers.RemoveRange(team.Members.Where(member => !requested.Contains(member.UserId)));
        foreach (var employeeId in addedIds)
            team.Members.Add(new TeamMember { TeamId = teamId, UserId = employeeId });

        team.Name = dto.Name.Trim();
        team.TeamLeadId = dto.TeamLeadId;
        db.History.Add(new ProjectHistory
        {
            ProjectId = projectId,
            TeamId = team.Id,
            PerformedById = User.UserId(),
            Action = $"Team '{team.Name}' updated"
        });
        await SaveTeam(team, resources, transaction);
        return NoContent();
    }
~~~


### HasInvalidResources (lines 186–189)

Given upload files, return true if an item is empty, over 20 MB, or total size is over 24 MB.

~~~csharp
    private static bool HasInvalidResources(List<IFormFile> resources) =>
        resources.Any(file => file.Length is 0 or > 20_000_000) ||
        resources.Sum(file => file.Length) > 24_000_000;
~~~


### SaveTeam (lines 190–227)

Write resources with generated names, attach metadata, save SQL changes and commit the passed transaction. On failure delete newly written paths, then rethrow.

~~~csharp
    private async Task SaveTeam(Team team, List<IFormFile> resources, IDbContextTransaction transaction)
    {
        var storedPaths = new List<string>();
        try
        {
            if (resources.Count > 0)
            {
                var folder = Path.Combine(env.ContentRootPath, "Uploads");
                Directory.CreateDirectory(folder);
                foreach (var file in resources)
                {
                    var storedName = Guid.NewGuid().ToString();
                    var path = Path.Combine(folder, storedName);
                    await using var stream = new FileStream(path, FileMode.CreateNew, FileAccess.Write);
                    storedPaths.Add(path);
                    await file.CopyToAsync(stream, HttpContext.RequestAborted);
                    team.Resources.Add(new ProjectFile
                    {
                        ProjectId = team.ProjectId,
                        FileName = Path.GetFileName(file.FileName),
                        StoredName = storedName,
                        ContentType = string.IsNullOrWhiteSpace(file.ContentType) ? "application/octet-stream" : file.ContentType,
                        Size = file.Length,
                        UploadedById = User.UserId()
                    });
                }
            }
            await db.SaveChangesAsync();
            await transaction.CommitAsync();
        }
        catch
        {
            foreach (var path in storedPaths)
                System.IO.File.Delete(path);
            throw;
        }
    }
~~~


### IsActiveTeamLead (lines 228–231)

Given a user ID, asynchronously check whether that active user has TeamLead role.

~~~csharp
    private Task<bool> IsActiveTeamLead(int userId) =>
        db.Users.AnyAsync(user => user.Id == userId &&
            user.Role == UserRole.TeamLead && user.IsActive);
~~~


### AreActiveEmployees (lines 232–235)

Count matches for employeeIds against active Employees and compare to the number of input IDs.

~~~csharp
    private async Task<bool> AreActiveEmployees(int[] employeeIds) =>
        await db.Users.CountAsync(user => employeeIds.Contains(user.Id) &&
            user.Role == UserRole.Employee && user.IsActive) == employeeIds.Length;
~~~


### AddProjectMembers (lines 236–243)

Query project links that already exist and stage only the missing employee IDs.

~~~csharp
    private async Task AddProjectMembers(int projectId, int[] employeeIds)
    {
        var existing = await db.ProjectMembers.Where(member => member.ProjectId == projectId &&
            employeeIds.Contains(member.UserId)).Select(member => member.UserId).ToListAsync();
        db.ProjectMembers.AddRange(employeeIds.Except(existing).Select(userId =>
            new ProjectMember { ProjectId = projectId, UserId = userId }));
    }
~~~


### ToTeamDtos (lines 244–270)

Return an IQueryable projection with project/lead info, ordered members, status bucket counts, overdue tasks and role-filtered resources.

~~~csharp
    private IQueryable<TeamDto> ToTeamDtos(IQueryable<Team> teams)
    {
        var canSeeResources = !User.IsInRole(nameof(UserRole.Employee));
        return teams.Select(team => new TeamDto(
            team.Id,
            team.ProjectId,
            team.Name,
            team.TeamLeadId,
            team.TeamLead.FullName,
            team.Project.Name,
            team.Members.OrderBy(member => member.User.FullName)
                .Select(member => new TeamMemberSummaryDto(member.UserId, member.User.FullName,
                    member.User.Email, member.User.Designation, member.User.IsActive)).ToList(),
            team.Tasks.Count,
            team.Tasks.Count(task => task.Status == WorkStatus.Todo),
            team.Tasks.Count(task => task.Status == WorkStatus.InProgress),
            team.Tasks.Count(task => task.Status == WorkStatus.InReview),
            team.Tasks.Count(task => task.Status == WorkStatus.Completed),
            team.Tasks.Count(task => task.DueDate < DateTime.UtcNow &&
                task.Status != WorkStatus.Completed),
            team.Resources.Where(file => canSeeResources)
                .OrderBy(file => file.FileName)
                .Select(file => new FileDto(file.Id, file.FileName, file.Size,
                    file.UploadedBy.FullName, file.UploadedAt, file.TaskId)).ToList()));
    }
}
~~~


## Roster and attachment dry run

A Manager submits a team for project 12. Input IDs [24, 24, 25] become [24, 25] before the active-employee count comparison. Lead 9 must have the TeamLead role and be active. The checks reject people already staffed in another active project. AddProjectMembers queries existing project member IDs and stages only missing rows. The new Team acquires relationships through the TeamMember collection and the History row points to the Team navigation.

For edits, imagine team 7 has Employees 24 and 25 and the new selection is 24 and 26. The set comparison yields added 26 and removed 25. If 25 still owns an unfinished task in team 7, the result is 409 and changes are not saved. Changing the lead triggers a similar old-lead task check. If valid, the roster changes while project membership for 25 stays in place until the separate project removal workflow.

The wrappers return Task<IActionResult> directly because the shared method already returns that future. Create and Update use empty resource lists for JSON. Their multipart counterparts bind strings, integers, an array and IFormFile objects separately.

SaveTeam tracks paths, because a SQL transaction does not roll back file writes. The catch deletes new files and rethrows. Team rows and file metadata save together. TeamDto converts the roster, task counts and visible resources to a nested API payload.

## Practical example

Creating QA with lead 9 and employees 24 and 25 stores the team and missing memberships.

## Viva practice

**Why split JSON and multipart actions?** The forms carry different media types, but business rules should be shared.

## Revision

JSON and multipart wrappers feed shared create/update methods. Update diffs rosters, protects unfinished work, inserts missing project membership and preserves existing team resources. SaveTeam stages disk files then saves and commits; failure deletes staged files.

[API reference](../../08_API_Reference.md) · [Business rules](../../12_Business_Logic.md)

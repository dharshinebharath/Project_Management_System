# backend.Api/Helpers/UserExtensions.cs

[Open actual source](../../../backend.Api/Helpers/UserExtensions.cs) · [Study index](../../00_START_HERE.md)

## Purpose

Extend ClaimsPrincipal and IQueryable with account ID extraction and reusable visibility scope.

## Dependencies, types and declarations

The project overload applies status/owner/assignment predicates. OneActiveProject keeps completed assignments and the most recently started active assignment. The file overload additionally scopes lead and employee access. Controllers apply project visibility before the file helper.

- Line 1. **using System.Security.Claims;** supplies identity and role claim APIs.
- Line 2. **using backend.Api.Models;** supplies entities and enums.
- Line 4. **namespace backend.Api.Helpers;** supplies groups this file’s declarations.

## Connections and functions

- **UserId** (line 8). Read the name identifier claim from ClaimsPrincipal and parse it as an integer.
- **VisibleTo** (line 12). Compose an IQueryable predicate from the signed identity. The Project overload checks role/ownership/membership and the File overload checks team or task access scope.
- **OneActiveProject** (line 26). Build a one-row active ID subquery ordered by start date then ID and combine with all completed assignments.
- **VisibleTo** (line 36). Compose an IQueryable predicate from the signed identity. The Project overload checks role/ownership/membership and the File overload checks team or task access scope.

## Code walkthrough

### Dependencies and class state (lines 1–7)

The project overload applies status/owner/assignment predicates. OneActiveProject keeps completed assignments and the most recently started active assignment. The file overload additionally scopes lead and employee access. Controllers apply project visibility before the file helper.

~~~csharp
using System.Security.Claims;
using backend.Api.Models;

namespace backend.Api.Helpers;

public static class UserExtensions
{
~~~


### UserId (lines 8–11)

Read the name identifier claim from ClaimsPrincipal and parse it as an integer.

~~~csharp
    public static int UserId(this ClaimsPrincipal u) =>
        int.Parse(u.FindFirstValue(ClaimTypes.NameIdentifier)!);

    // Admin sees all; other roles are scoped to their project, team, or task assignments.
~~~


### VisibleTo (lines 12–25)

Compose an IQueryable predicate from the signed identity. The Project overload checks role/ownership/membership and the File overload checks team or task access scope.

~~~csharp
    public static IQueryable<Project> VisibleTo(this IQueryable<Project> q, ClaimsPrincipal u)
    {
        var id = u.UserId();
        if (u.IsInRole("Admin")) return q;
        q = q.Where(p => p.Status == ProjectStatus.Active || p.Status == ProjectStatus.Completed);
        if (u.IsInRole("Manager")) return q.Where(p => p.ManagerId == id);
        if (u.IsInRole("TeamLead"))
            return OneActiveProject(q.Where(p => p.Teams.Any(t => t.TeamLeadId == id)));
        if (u.IsInRole("Employee"))
            return OneActiveProject(q.Where(p => p.Members.Any(m => m.UserId == id) ||
                p.Teams.Any(t => t.Members.Any(m => m.UserId == id))));
        return q.Where(_ => false);
    }
~~~


### OneActiveProject (lines 26–35)

Build a one-row active ID subquery ordered by start date then ID and combine with all completed assignments.

~~~csharp
    private static IQueryable<Project> OneActiveProject(IQueryable<Project> assignments)
    {
        // Keep legacy assignments and show the most recently started active project.
        var currentProject = assignments.Where(project => project.Status == ProjectStatus.Active)
            .OrderByDescending(project => project.StartDate).ThenByDescending(project => project.Id)
            .Select(project => project.Id).Take(1);
        return assignments.Where(project => project.Status == ProjectStatus.Completed ||
            currentProject.Contains(project.Id));
    }
~~~


### VisibleTo (lines 36–48)

Compose an IQueryable predicate from the signed identity. The Project overload checks role/ownership/membership and the File overload checks team or task access scope.

~~~csharp
    public static IQueryable<ProjectFile> VisibleTo(this IQueryable<ProjectFile> files, ClaimsPrincipal user)
    {
        var id = user.UserId();
        if (user.IsInRole(nameof(UserRole.TeamLead)))
            return files.Where(file => (file.Team == null || file.Team.TeamLeadId == id) &&
                (file.Task == null || file.Task.Team != null && file.Task.Team.TeamLeadId == id));
        if (user.IsInRole(nameof(UserRole.Employee)))
            return files.Where(file => file.TeamId == null &&
                (file.Task == null || file.Task.AssignedToId == id));
        return files;
    }
}
~~~


## Practical example

Follow the relevant stage of the [demo project walkthrough](../../11_End_to_End_Workflows.md) and locate the linked block.

## Viva practice

**Why return IQueryable instead of a materialized list?** Callers can combine the access rules and resource predicate in SQL.

## Revision

The project overload applies status/owner/assignment predicates. OneActiveProject keeps completed assignments and the most recently started active assignment. The file overload additionally scopes lead and employee access. Controllers apply project visibility before the file helper.

[API reference](../../08_API_Reference.md) · [Business rules](../../12_Business_Logic.md)

# backend.Api/Helpers/ProjectStaffing.cs

[Open actual source](../../../backend.Api/Helpers/ProjectStaffing.cs) · [Study index](../../00_START_HERE.md)

## Purpose

Serialize staffing changes and expose other-active-project checks.

## Dependencies, types and declarations

BeginUpdateAsync opens a transaction and acquires a transaction-owned SQL application lock. Disposal on failure releases its resources. Employee membership uses UNION of ProjectMembers and TeamMembers, while lead membership comes from Teams.

- Line 1. **using backend.Api.Data;** supplies AppDbContext.
- Line 2. **using backend.Api.Models;** supplies entities and enums.
- Line 3. **using Microsoft.EntityFrameworkCore;** supplies LINQ query execution and EF model/provider operations.
- Line 4. **using Microsoft.EntityFrameworkCore.Storage;** supplies EF database transaction types.
- Line 6. **namespace backend.Api.Helpers;** supplies groups this file’s declarations.

## Connections and functions

- **BeginUpdateAsync** (line 12). Open an EF database transaction, acquire transaction-owned SQL application lock and return it. Dispose and rethrow if acquiring the lock fails.
- **EmployeesInOtherActiveProjects** (line 33). Return employee IDs from a UNION of project membership and team membership in different active projects.
- **EmployeesHaveOtherActiveProject** (line 39). Run AnyAsync against the other-project employee IDs for the input IDs.
- **LeadsInOtherActiveProjects** (line 42). Return TeamLead IDs for teams under different active projects.
- **LeadsHaveOtherActiveProject** (line 46). Run AnyAsync against other-project lead IDs for the supplied input.

## Code walkthrough

### Dependencies and class state (lines 1–11)

BeginUpdateAsync opens a transaction and acquires a transaction-owned SQL application lock. Disposal on failure releases its resources. Employee membership uses UNION of ProjectMembers and TeamMembers, while lead membership comes from Teams.

~~~csharp
using backend.Api.Data;
using backend.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace backend.Api.Helpers;

public static class ProjectStaffing
{
    // Serialize roster changes with project status changes so competing requests cannot
    // activate the same employee or Team Lead in two projects.
~~~


### BeginUpdateAsync (lines 12–32)

Open an EF database transaction, acquire transaction-owned SQL application lock and return it. Dispose and rethrow if acquiring the lock fails.

~~~csharp
    public static async Task<IDbContextTransaction> BeginUpdateAsync(this AppDbContext db)
    {
        var transaction = await db.Database.BeginTransactionAsync();
        try
        {
            await db.Database.ExecuteSqlRawAsync("""
                DECLARE @result int;
                EXEC @result = sys.sp_getapplock
                    @Resource = N'Novac.ProjectStaffing', @LockMode = 'Exclusive',
                    @LockOwner = 'Transaction', @LockTimeout = 10000;
                IF @result < 0 THROW 50001, 'Could not lock project staffing.', 1;
                """);
            return transaction;
        }
        catch
        {
            await transaction.DisposeAsync();
            throw;
        }
    }
~~~


### EmployeesInOtherActiveProjects (lines 33–38)

Return employee IDs from a UNION of project membership and team membership in different active projects.

~~~csharp
    public static IQueryable<int> EmployeesInOtherActiveProjects(this AppDbContext db, int projectId) =>
        db.ProjectMembers.Where(member => member.ProjectId != projectId &&
            member.Project.Status == ProjectStatus.Active).Select(member => member.UserId)
        .Union(db.TeamMembers.Where(member => member.Team.ProjectId != projectId &&
            member.Team.Project.Status == ProjectStatus.Active).Select(member => member.UserId));
~~~


### EmployeesHaveOtherActiveProject (lines 39–41)

Run AnyAsync against the other-project employee IDs for the input IDs.

~~~csharp
    public static Task<bool> EmployeesHaveOtherActiveProject(this AppDbContext db, int projectId, int[] ids) =>
        db.EmployeesInOtherActiveProjects(projectId).AnyAsync(id => ids.Contains(id));
~~~


### LeadsInOtherActiveProjects (lines 42–45)

Return TeamLead IDs for teams under different active projects.

~~~csharp
    public static IQueryable<int> LeadsInOtherActiveProjects(this AppDbContext db, int projectId) =>
        db.Teams.Where(team => team.ProjectId != projectId &&
            team.Project.Status == ProjectStatus.Active).Select(team => team.TeamLeadId);
~~~


### LeadsHaveOtherActiveProject (lines 46–49)

Run AnyAsync against other-project lead IDs for the supplied input.

~~~csharp
    public static Task<bool> LeadsHaveOtherActiveProject(this AppDbContext db, int projectId, int[] ids) =>
        db.LeadsInOtherActiveProjects(projectId).AnyAsync(id => ids.Contains(id));
}
~~~


## Practical example

Follow the relevant stage of the [demo project walkthrough](../../11_End_to_End_Workflows.md) and locate the linked block.

## Viva practice

**Why perform checks under a lock?** Two operations must avoid both observing someone as available before either saves.

## Revision

BeginUpdateAsync opens a transaction and acquires a transaction-owned SQL application lock. Disposal on failure releases its resources. Employee membership uses UNION of ProjectMembers and TeamMembers, while lead membership comes from Teams.

[API reference](../../08_API_Reference.md) · [Business rules](../../12_Business_Logic.md)

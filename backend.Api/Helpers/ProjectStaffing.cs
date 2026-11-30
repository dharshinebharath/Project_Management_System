using backend.Api.Data;
using backend.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace backend.Api.Helpers;

public static class ProjectStaffing
{
    public static IQueryable<ProjectRosterEntry> ProjectRoster(this AppDbContext db) =>
        db.Projects.Select(project => new { ProjectId = project.Id, UserId = project.ManagerId })
            .Union(db.Teams.Select(team => new { team.ProjectId, UserId = team.TeamLeadId }))
            .Union(db.ProjectMembers.Select(member => new { member.ProjectId, member.UserId }))
            .Union(db.TeamMembers.Select(member => new { member.Team.ProjectId, member.UserId }))
            .Select(member => new ProjectRosterEntry { ProjectId = member.ProjectId, UserId = member.UserId });

    // Serialize roster changes with project status changes so competing requests cannot
    // activate the same employee or Team Lead in two projects.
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

    public static IQueryable<int> EmployeesInOtherOpenProjects(this AppDbContext db, int projectId) =>
        db.ProjectMembers.Where(member => member.ProjectId != projectId &&
            member.Project.Status != ProjectStatus.Completed).Select(member => member.UserId)
        .Union(db.TeamMembers.Where(member => member.Team.ProjectId != projectId &&
            member.Team.Project.Status != ProjectStatus.Completed).Select(member => member.UserId));

    public static Task<bool> EmployeesHaveOtherOpenProject(this AppDbContext db, int projectId, int[] ids) =>
        db.EmployeesInOtherOpenProjects(projectId).AnyAsync(id => ids.Contains(id));

    public static IQueryable<int> LeadsInOtherActiveProjects(this AppDbContext db, int projectId) =>
        db.Teams.Where(team => team.ProjectId != projectId &&
            team.Project.Status == ProjectStatus.Active).Select(team => team.TeamLeadId);

    public static Task<bool> LeadsHaveOtherActiveProject(this AppDbContext db, int projectId, int[] ids) =>
        db.LeadsInOtherActiveProjects(projectId).AnyAsync(id => ids.Contains(id));
}

public sealed record ProjectRosterEntry
{
    public int ProjectId { get; init; }
    public int UserId { get; init; }
}

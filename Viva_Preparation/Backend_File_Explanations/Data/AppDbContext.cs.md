# backend.Api/Data/AppDbContext.cs

[Open actual source](../../../backend.Api/Data/AppDbContext.cs) · [Study index](../../00_START_HERE.md)

## Purpose

Map EF Core entity sets to SQL Server tables and declare relationships, uniqueness and delete behavior.

## Dependencies, types and declarations

Compare DbContext to JPA EntityManager and DbSet to a typed entity query entry point. Set<T>() resolves the entity set. Delete behavior avoids SQL Server multiple cascade paths. The task priority DefaultValue and Sentinel both name Normal.

- Line 1. **using Microsoft.EntityFrameworkCore;** supplies LINQ query execution and EF model/provider operations.
- Line 2. **using backend.Api.Models;** supplies entities and enums.
- Line 4. **namespace backend.Api.Data;** supplies groups this file’s declarations.

## Connections and functions

- **OnModelCreating** (line 19). Accept EF ModelBuilder, declares unique email and TeamMembers composite key, adjusts delete behavior and sets explicit optional relations and task priority default.

## Code walkthrough

### Dependencies and class state (lines 1–18)

Compare DbContext to JPA EntityManager and DbSet to a typed entity query entry point. Set<T>() resolves the entity set. Delete behavior avoids SQL Server multiple cascade paths. The task priority DefaultValue and Sentinel both name Normal.

~~~csharp
using Microsoft.EntityFrameworkCore;
using backend.Api.Models;

namespace backend.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Project> Projects => Set<Project>();
    public DbSet<ProjectMember> ProjectMembers => Set<ProjectMember>();
    public DbSet<Team> Teams => Set<Team>();
    public DbSet<TeamMember> TeamMembers => Set<TeamMember>();
    public DbSet<ProjectTask> ProjectTasks => Set<ProjectTask>();
    public DbSet<TaskComment> TaskComments => Set<TaskComment>();
    public DbSet<ProjectHistory> History => Set<ProjectHistory>();
    public DbSet<ProjectFile> Files => Set<ProjectFile>();
    public DbSet<TeamRequest> Requests => Set<TeamRequest>();
~~~


### OnModelCreating (lines 19–81)

Accept EF ModelBuilder, declares unique email and TeamMembers composite key, adjusts delete behavior and sets explicit optional relations and task priority default.

~~~csharp
    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<User>().HasIndex(u => u.Email).IsUnique();
        b.Entity<TeamMember>().HasKey(m => new { m.TeamId, m.UserId });

        // Avoid SQL Server multiple cascade paths; project-owned rows cascade with the project.
        foreach (var fk in b.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
            fk.DeleteBehavior = fk.Properties[0].Name == "ProjectId"
                ? DeleteBehavior.Cascade
                : DeleteBehavior.Restrict;

        b.Entity<ProjectTask>()
            .HasOne(t => t.ReviewedBy)
            .WithMany()
            .HasForeignKey(t => t.ReviewedById)
            .OnDelete(DeleteBehavior.Restrict);
        b.Entity<ProjectTask>()
            .HasOne(t => t.Team)
            .WithMany(team => team.Tasks)
            .HasForeignKey(t => t.TeamId)
            .OnDelete(DeleteBehavior.Restrict);
        b.Entity<TeamMember>()
            .HasOne(m => m.Team)
            .WithMany(team => team.Members)
            .HasForeignKey(m => m.TeamId)
            .OnDelete(DeleteBehavior.Cascade);
        b.Entity<TeamMember>()
            .HasOne(m => m.User)
            .WithMany()
            .HasForeignKey(m => m.UserId)
            .OnDelete(DeleteBehavior.Restrict);
        b.Entity<ProjectFile>()
            .HasOne(f => f.Team)
            .WithMany(team => team.Resources)
            .HasForeignKey(f => f.TeamId)
            .OnDelete(DeleteBehavior.NoAction);
        b.Entity<ProjectHistory>()
            .HasOne(history => history.Team)
            .WithMany()
            .HasForeignKey(history => history.TeamId)
            .OnDelete(DeleteBehavior.NoAction);
        b.Entity<ProjectFile>()
            .HasOne(f => f.Task)
            .WithMany()
            .HasForeignKey(f => f.TaskId)
            .OnDelete(DeleteBehavior.Restrict);
        b.Entity<ProjectTask>()
            .Property(t => t.Priority)
            .HasDefaultValue(TaskPriority.Normal)
            .HasSentinel(TaskPriority.Normal);
        b.Entity<TaskComment>()
            .HasOne(c => c.Author)
            .WithMany()
            .HasForeignKey(c => c.AuthorId)
            .OnDelete(DeleteBehavior.Restrict);
        b.Entity<TaskComment>()
            .HasOne(c => c.Task)
            .WithMany(t => t.Comments)
            .HasForeignKey(c => c.TaskId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
~~~


## Practical example

Follow the relevant stage of the [demo project walkthrough](../../11_End_to_End_Workflows.md) and locate the linked block.

## Viva practice

**Why use a composite key for TeamMember?** A team and user together identify one roster entry.

## Revision

Compare DbContext to JPA EntityManager and DbSet to a typed entity query entry point. Set<T>() resolves the entity set. Delete behavior avoids SQL Server multiple cascade paths. The task priority DefaultValue and Sentinel both name Normal.

[API reference](../../08_API_Reference.md) · [Business rules](../../12_Business_Logic.md)

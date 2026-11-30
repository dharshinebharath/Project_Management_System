using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using backend.Api.Data;
using backend.Api.DTOs;
using backend.Api.Helpers;
using backend.Api.Models;

namespace backend.Api.Controllers;

[ApiController, Route("api/projects/{projectId:int}/deadline-extensions"), Authorize]
public sealed class ProjectDeadlineExtensionsController(AppDbContext db) : ControllerBase
{
    [HttpGet, Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> GetForProject(int projectId)
    {
        var project = await db.Projects.Where(item => item.Id == projectId)
            .Select(item => new { item.Id, item.ManagerId })
            .FirstOrDefaultAsync();
        if (project is null) return NotFound();
        if (User.IsInRole(nameof(UserRole.Manager)) && project.ManagerId != User.UserId())
            return Forbid();

        return Ok(await ExtensionDtos(db.ProjectDeadlineExtensions
                .Where(request => request.ProjectId == projectId)
                .OrderByDescending(request => request.RequestedAt))
            .ToListAsync());
    }

    [HttpGet("~/api/deadline-extensions/pending"), Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetPending() =>
        Ok(await ExtensionDtos(db.ProjectDeadlineExtensions
                .Where(request => request.Status == DeadlineExtensionStatus.Pending)
                .OrderBy(request => request.RequestedAt))
            .ToListAsync());

    [HttpPost, Authorize(Roles = "Manager")]
    public async Task<IActionResult> Create(int projectId, DeadlineExtensionCreateDto dto)
    {
        var reason = dto.Reason?.Trim();
        if (string.IsNullOrWhiteSpace(reason) || reason.Length < 10 || reason.Length > 2000)
            return BadRequest("Provide a reason between 10 and 2000 characters");

        await using var transaction = await db.BeginUpdateAsync();
        var project = await db.Projects.FirstOrDefaultAsync(item => item.Id == projectId);
        if (project is null) return NotFound();
        if (project.ManagerId != User.UserId()) return Forbid();
        if (project.Status == ProjectStatus.Completed)
            return BadRequest("Completed projects cannot request a deadline extension");
        if (!project.EndDate.HasValue)
            return BadRequest("This project does not have a deadline to extend");

        var proposedDeadline = dto.ProposedDeadline.Date;
        if (proposedDeadline <= project.EndDate.Value.Date || proposedDeadline <= DateTime.UtcNow.Date)
            return BadRequest("The proposed deadline must be later than the current deadline and at least one day in the future");
        if (await db.ProjectDeadlineExtensions.AnyAsync(request => request.ProjectId == projectId &&
                request.Status == DeadlineExtensionStatus.Pending))
            return Conflict("A deadline extension request is already pending for this project");

        var request = new ProjectDeadlineExtension
        {
            ProjectId = projectId,
            RequestedById = User.UserId(),
            OriginalDeadline = project.EndDate.Value.Date,
            ProposedDeadline = proposedDeadline,
            Reason = reason
        };
        db.ProjectDeadlineExtensions.Add(request);
        var admins = await db.Users.Where(user => user.IsActive && user.Role == UserRole.Admin).Select(user => user.Id).ToListAsync();
        foreach (var adminId in admins)
            db.Notify(adminId, projectId, null, "deadline", $"Deadline extension requested for {project.Name}.");
        db.History.Add(new ProjectHistory
        {
            ProjectId = projectId,
            PerformedById = User.UserId(),
            Action = $"Deadline extension requested for {proposedDeadline:yyyy-MM-dd}"
        });
        await db.SaveChangesAsync();
        await transaction.CommitAsync();

        return CreatedAtAction(nameof(GetForProject), new { projectId }, new { request.Id });
    }

    [HttpPut("~/api/deadline-extensions/{requestId:int}/review"), Authorize(Roles = "Admin")]
    public async Task<IActionResult> Review(int requestId, DeadlineExtensionReviewDto dto)
    {
        await using var transaction = await db.BeginUpdateAsync();
        var request = await db.ProjectDeadlineExtensions.Include(item => item.Project)
            .FirstOrDefaultAsync(item => item.Id == requestId);
        if (request is null) return NotFound();
        if (request.Status != DeadlineExtensionStatus.Pending)
            return Conflict("This deadline extension request has already been reviewed");

        if (dto.Approve)
        {
            if (request.Project.Status == ProjectStatus.Completed ||
                request.Project.EndDate?.Date != request.OriginalDeadline.Date ||
                request.ProposedDeadline.Date <= DateTime.UtcNow.Date)
                return Conflict("The project deadline has changed or the proposed deadline is no longer valid");

            request.Project.EndDate = request.ProposedDeadline.Date;
        }

        request.Status = dto.Approve ? DeadlineExtensionStatus.Approved : DeadlineExtensionStatus.Rejected;
        request.ReviewedById = User.UserId();
        request.ReviewedAt = DateTime.UtcNow;
        foreach (var recipient in new[] { request.RequestedById, request.Project.ManagerId }.Distinct())
            db.Notify(recipient, request.ProjectId, null, "deadline",
                $"Deadline extension for {request.Project.Name} was {(dto.Approve ? "approved" : "rejected")}.");
        if (dto.Approve)
        {
            var members = await db.ProjectRoster().Where(member => member.ProjectId == request.ProjectId &&
                member.UserId != request.Project.ManagerId && member.UserId != request.RequestedById)
                .Select(member => member.UserId).ToListAsync();
            foreach (var member in members)
                db.Notify(member, request.ProjectId, null, "deadline",
                    $"New deadline for {request.Project.Name}: {request.ProposedDeadline:yyyy-MM-dd}.");
        }
        db.History.Add(new ProjectHistory
        {
            ProjectId = request.ProjectId,
            PerformedById = User.UserId(),
            Action = dto.Approve
                ? $"Deadline extension approved until {request.ProposedDeadline:yyyy-MM-dd}"
                : $"Deadline extension request for {request.ProposedDeadline:yyyy-MM-dd} rejected"
        });

        await db.SaveChangesAsync();
        await transaction.CommitAsync();
        return NoContent();
    }

    private static IQueryable<DeadlineExtensionDto> ExtensionDtos(
        IQueryable<ProjectDeadlineExtension> requests) =>
        requests.Select(request => new DeadlineExtensionDto(
            request.Id,
            request.ProjectId,
            request.Project.Name,
            request.Project.Manager.FullName,
            request.OriginalDeadline,
            request.ProposedDeadline,
            request.Reason,
            request.Status,
            request.RequestedBy.FullName,
            request.RequestedAt,
            request.ReviewedBy == null ? null : request.ReviewedBy.FullName,
            request.ReviewedAt));
}

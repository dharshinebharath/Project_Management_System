using backend.Api.DTOs;
using backend.Api.Helpers;
using backend.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Api.Controllers;

public partial class TasksController
{
    private async Task<ProjectTask?> FindTask(int projectId, int taskId, bool activeOnly = false)
    {
        var projects = db.Projects.VisibleTo(User);
        if (activeOnly) projects = projects.Where(project => project.Status == ProjectStatus.Active);
        return await db.ProjectTasks.Include(task => task.Project).Include(task => task.Team).Include(task => task.AssignedTo)
            .FirstOrDefaultAsync(task => task.Id == taskId && task.ProjectId == projectId &&
                projects.Any(project => project.Id == task.ProjectId));
    }

    private int? ReviewerId(ProjectTask task) => task.AssignedTo?.Role == UserRole.TeamLead
        ? task.Project.ManagerId : task.Team?.TeamLeadId ?? task.Project.ManagerId;

    private bool CanReview(ProjectTask task) => User.UserId() == ReviewerId(task) &&
        User.UserId() != task.AssignedToId && (User.IsInRole("TeamLead") || User.IsInRole("Manager"));

    private bool MeetsQaApprovalRequirement(ProjectTask task) =>
        (!User.IsInRole("TeamLead") && !task.RequiresQa && !task.QaTesterId.HasValue) ||
        (task.Status == WorkStatus.FinalReview && task.QaPassedAt.HasValue);

    private bool IsTaskParticipant(ProjectTask task) => User.UserId() == task.AssignedToId ||
        User.UserId() == task.QaTesterId || User.UserId() == task.Team?.TeamLeadId || CanReview(task);

    private bool CanReadWorkflow(ProjectTask task) => IsTaskParticipant(task) ||
        User.IsInRole("Admin") || task.Project.ManagerId == User.UserId();

    private IQueryable<User> ProjectTesters(int projectId) => db.Users.Where(user => user.IsActive &&
        user.Role == UserRole.QATester && (db.ProjectMembers.Any(member => member.ProjectId == projectId && member.UserId == user.Id) ||
        db.TeamMembers.Any(member => member.Team.ProjectId == projectId && member.UserId == user.Id)));

    private IQueryable<User> TeamTesters(ProjectTask task) => db.TeamMembers.Where(member =>
        member.TeamId == task.TeamId && member.Team.ProjectId == task.ProjectId && member.UserId != task.AssignedToId &&
        member.User.IsActive && member.User.Role == UserRole.QATester).Select(member => member.User);

    private TaskComment AddActivity(ProjectTask task, string kind, string content)
    {
        var entry = new TaskComment { TaskId = task.Id, AuthorId = User.UserId(), Kind = kind, Content = content };
        db.TaskComments.Add(entry);
        return entry;
    }

    private void LogWorkflow(ProjectTask task, string kind, string message)
    {
        AddActivity(task, kind, message);
        db.History.Add(new ProjectHistory
        {
            ProjectId = task.ProjectId, TeamId = task.TeamId, PerformedById = User.UserId(),
            Action = $"{task.Title}: {message}"
        });
    }

    private void NotifyTask(ProjectTask task, string kind, string message, params int?[] users)
    {
        foreach (var user in users.Distinct()) db.Notify(user, task.ProjectId, task.Id, kind, message);
    }

    private static bool InvalidAttachments(List<IFormFile> attachments) => attachments.Count > 5 ||
        attachments.Any(file => file.Length is <= 0 or > 10_000_000) || attachments.Sum(file => file.Length) > 20_000_000;

    private static async Task AttachFiles(TaskComment entry, List<IFormFile> attachments)
    {
        foreach (var file in attachments)
        {
            await using var stream = new MemoryStream();
            await file.CopyToAsync(stream);
            entry.Attachments.Add(new TaskAttachment
            {
                FileName = Path.GetFileName(file.FileName.Replace('\\', '/')), Data = stream.ToArray()
            });
        }
    }

    [HttpGet("~/api/qa/tasks"), Authorize(Roles = "QATester")]
    public async Task<IActionResult> TestingQueue()
    {
        var visibleProjects = db.Projects.VisibleTo(User).Where(project => project.Status == ProjectStatus.Active);
        var userId = User.UserId();
        return Ok(await db.ProjectTasks.Where(task => task.QaTesterId == userId &&
                (task.Status == WorkStatus.QaTesting || task.Status == WorkStatus.QaChanges) &&
                visibleProjects.Any(project => project.Id == task.ProjectId))
            .OrderBy(task => task.Status).ThenBy(task => task.DueDate)
            .Select(task => new { task.Id, task.ProjectId, ProjectName = task.Project.Name, task.Title, task.Status, task.DueDate })
            .ToListAsync());
    }

    [HttpGet("{taskId:int}/workflow")]
    public async Task<IActionResult> GetWorkflow(int projectId, int taskId)
    {
        var task = await FindTask(projectId, taskId);
        if (task is null) return NotFound();
        if (!CanReadWorkflow(task)) return Forbid();
        var participant = IsTaskParticipant(task);
        var activity = await db.TaskComments.Where(entry => entry.TaskId == taskId && (participant || entry.Kind != "message"))
            .OrderBy(entry => entry.Id).Select(entry => new
            {
                entry.Id, entry.Kind, entry.Content, entry.AuthorId, Author = entry.Author.FullName, entry.CreatedAt,
                Attachments = entry.Attachments.Select(file => new { file.Id, file.FileName }).ToList()
            }).ToListAsync();
        var canReview = CanReview(task);
        var canApprove = canReview && (task.Status is WorkStatus.InReview or WorkStatus.FinalReview) && MeetsQaApprovalRequirement(task);
        var canSendToQa = canReview && task.Status == WorkStatus.InReview && await TeamTesters(task).AnyAsync();
        return Ok(new { activity, canApprove, canSendToQa, canReview, canChat = participant, reviewerId = ReviewerId(task) });
    }

    [HttpGet("{taskId:int}/workflow/attachments/{attachmentId:int}")]
    public async Task<IActionResult> DownloadWorkflowAttachment(int projectId, int taskId, int attachmentId)
    {
        var task = await FindTask(projectId, taskId);
        if (task is null) return NotFound();
        if (!CanReadWorkflow(task)) return Forbid();
        var attachment = await (from entry in db.TaskComments
            where entry.TaskId == taskId && (entry.Kind != "message" || IsTaskParticipant(task))
            from file in entry.Attachments where file.Id == attachmentId select file).FirstOrDefaultAsync();
        return attachment is null ? NotFound() : File(attachment.Data, "application/octet-stream", attachment.FileName);
    }

    public sealed record TaskMessage(string Content);

    [HttpPost("{taskId:int}/workflow/messages")]
    public async Task<IActionResult> PostTaskMessage(int projectId, int taskId, TaskMessage message)
    {
        var content = message.Content?.Trim();
        if (string.IsNullOrEmpty(content) || content.Length > 5000) return BadRequest("Enter a message of 1 to 5,000 characters.");
        var task = await FindTask(projectId, taskId);
        if (task is null) return NotFound();
        if (!IsTaskParticipant(task)) return Forbid();
        AddActivity(task, "message", content);
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpPut("{taskId:int}/review"), Authorize(Roles = "Manager,TeamLead"), Consumes("multipart/form-data"), RequestSizeLimit(22_000_000)]
    public Task<IActionResult> ReviewWithAttachments(int projectId, int taskId, [FromForm] string action,
        [FromForm] string? feedback, [FromForm] int? qaTesterId, [FromForm] List<IFormFile> attachments) =>
        ReviewTask(projectId, taskId, new TaskReviewDto(Action: action, Feedback: feedback, QaTesterId: qaTesterId), attachments);

    private async Task<IActionResult> ReviewTask(int projectId, int taskId, TaskReviewDto review, List<IFormFile> attachments)
    {
        if (InvalidAttachments(attachments)) return BadRequest("Attach up to 5 nonempty files, 10 MB each and 20 MB total.");
        var action = review.Action ?? (review.Approve ? "approve" : "return");
        var feedback = review.Feedback?.Trim();
        if (action == "return" && (string.IsNullOrEmpty(feedback) || feedback.Length > 5000))
            return BadRequest("Enter a correction description of 1 to 5,000 characters.");
        await using var transaction = await db.BeginUpdateAsync();
        var task = await FindTask(projectId, taskId, activeOnly: true);
        if (task is null) return NotFound();
        if (!CanReview(task)) return Forbid();
        if (task.Status is not (WorkStatus.InReview or WorkStatus.FinalReview)) return Conflict("This task is not awaiting review.");

        if (action == "approve")
        {
            if (!MeetsQaApprovalRequirement(task))
                return Conflict("QA testing must pass before final approval.");
            task.Status = WorkStatus.Completed;
            task.ReviewedById = User.UserId();
            task.ReviewedAt = DateTime.UtcNow;
            LogWorkflow(task, "approved", "Task approved.");
            NotifyTask(task, "task", $"Task approved: {task.Title}", task.AssignedToId, task.QaTesterId);
        }
        else if (action == "return")
        {
            task.Status = WorkStatus.Correction;
            task.QaPassedAt = null;
            task.ReviewedById = User.UserId();
            task.ReviewedAt = DateTime.UtcNow;
            await AttachFiles(AddActivity(task, "correction", feedback!), attachments);
            db.History.Add(new ProjectHistory
            {
                ProjectId = projectId, TeamId = task.TeamId, PerformedById = User.UserId(),
                Action = $"{task.Title}: Returned for correction."
            });
            NotifyTask(task, "task", $"Task returned for correction: {task.Title}", task.AssignedToId);
        }
        else if (action == "qa")
        {
            if (task.Status != WorkStatus.InReview) return Conflict("This task has already passed QA.");
            var tester = await TeamTesters(task)
                .Where(user => !review.QaTesterId.HasValue || user.Id == review.QaTesterId)
                .OrderByDescending(user => user.Id == task.QaTesterId)
                .ThenBy(user => db.ProjectTasks.Count(item => item.QaTesterId == user.Id &&
                    (item.Status == WorkStatus.QaTesting || item.Status == WorkStatus.QaChanges)))
                .ThenBy(user => user.Id)
                .FirstOrDefaultAsync();
            if (tester is null) return BadRequest("This task needs an active QA tester on its team before it can be sent to QA.");
            task.QaTesterId = tester.Id;
            task.QaPassedAt = null;
            task.Status = WorkStatus.QaTesting;
            LogWorkflow(task, "qa_assigned", $"Sent to {tester.FullName} for QA testing.");
            NotifyTask(task, "task", $"Task assigned for QA testing: {task.Title}", tester.Id);
            NotifyTask(task, "task", $"Task sent to QA: {task.Title}", task.AssignedToId);
        }
        else return BadRequest("Choose Approve, Return for Correction or Send to QA.");

        await db.SaveChangesAsync();
        await transaction.CommitAsync();
        return NoContent();
    }

    [HttpPut("{taskId:int}/qa/pass"), Authorize(Roles = "QATester")]
    public async Task<IActionResult> PassQa(int projectId, int taskId)
    {
        await using var transaction = await db.BeginUpdateAsync();
        var task = await FindTask(projectId, taskId, activeOnly: true);
        if (task is null) return NotFound();
        if (task.QaTesterId != User.UserId()) return Forbid();
        if (task.Status != WorkStatus.QaTesting) return Conflict("This task is not ready for QA testing.");
        if (await db.TaskBugs.AnyAsync(bug => bug.TaskId == taskId && bug.Status != BugStatus.Confirmed))
            return Conflict("Close all bugs before marking testing as passed.");
        task.QaPassedAt = DateTime.UtcNow;
        task.Status = WorkStatus.FinalReview;
        LogWorkflow(task, "qa_passed", "QA passed. Ready for final review.");
        NotifyTask(task, "task", $"QA passed for {task.Title}. Ready for final review.", ReviewerId(task));
        NotifyTask(task, "task", $"QA passed: {task.Title}", task.AssignedToId);
        await db.SaveChangesAsync();
        await transaction.CommitAsync();
        return NoContent();
    }
}

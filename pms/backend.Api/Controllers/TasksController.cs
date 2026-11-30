using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using backend.Api.Data;
using backend.Api.DTOs;
using backend.Api.Helpers;
using backend.Api.Models;

namespace backend.Api.Controllers;

[ApiController, Route("api/projects/{projectId}/tasks"), Authorize]
public class TasksController(AppDbContext db, IWebHostEnvironment env) : ControllerBase
{
    private string UploadFolder => Path.Combine(env.ContentRootPath, "Uploads");

    [HttpGet]
    public async Task<IActionResult> GetAll(int projectId)
    {
        if (!await db.Projects.VisibleTo(User).AnyAsync(p => p.Id == projectId)) return NotFound();

        var tasks = db.ProjectTasks.Where(t => t.ProjectId == projectId);
        if (User.IsInRole(nameof(UserRole.Developer)))
            tasks = tasks.Where(t => t.AssignedToId == User.UserId());
        else if (User.IsInRole(nameof(UserRole.QA)))
            tasks = tasks.Where(t => t.Project.Members.Any(member => member.UserId == User.UserId()));
        else if (User.IsInRole(nameof(UserRole.TeamLead)))
            tasks = tasks.Where(t => t.Team != null && t.Team.TeamLeadId == User.UserId());

        return Ok(await tasks.OrderBy(t => t.DueDate).Select(t => new TaskDto(
            t.Id, t.Title, t.AssignedToId, t.AssignedTo == null ? null : t.AssignedTo.FullName,
            t.Status, t.DueDate, t.Priority, t.ReviewedAt, t.TeamId,
            t.Team == null ? null : t.Team.Name, t.Description, t.StartDate)).ToListAsync());
    }

    [HttpPost, Authorize(Roles = "TeamLead,Developer")]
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
        var creatorId = User.UserId();
        var isDeveloper = User.IsInRole(nameof(UserRole.Developer));
        if (isDeveloper && dto.AssignedToId.HasValue && dto.AssignedToId.Value != creatorId)
            return BadRequest("Developers can only create tasks assigned to themselves");
        if (!isDeveloper && !dto.AssignedToId.HasValue) return BadRequest("Select a task assignee");
        var assigneeId = isDeveloper ? creatorId : dto.AssignedToId!.Value;
        int? teamId = null;
        if (!isDeveloper)
        {
            var teams = db.Teams.Where(team => team.ProjectId == projectId &&
                team.TeamLeadId == creatorId);
            if (dto.TeamId.HasValue) teams = teams.Where(team => team.Id == dto.TeamId);
            if (assigneeId != creatorId)
                teams = teams.Where(team => team.Members.Any(member => member.UserId == assigneeId &&
                    member.User.Role == UserRole.Developer && member.User.IsActive));
            teamId = await teams.OrderBy(team => team.Id)
                .Select(team => (int?)team.Id).FirstOrDefaultAsync();
            if (teamId is null)
                return BadRequest("Select yourself or an active developer on one of your teams");
        }

        var task = new ProjectTask
        {
            ProjectId = projectId,
            Title = dto.Title.Trim(),
            Description = string.IsNullOrWhiteSpace(dto.Description) ? null : dto.Description.Trim(),
            AssignedToId = assigneeId,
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

    [HttpPut("{taskId}/status"), Authorize(Roles = "Manager,TeamLead,Developer")]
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

    [HttpGet("{taskId}/bugs")]
    public async Task<IActionResult> GetBugs(int projectId, int taskId)
    {
        var task = await db.ProjectTasks.FirstOrDefaultAsync(t =>
            t.Id == taskId && t.ProjectId == projectId);
        if (task is null || !await db.Projects.VisibleTo(User).AnyAsync(p => p.Id == projectId))
            return NotFound();
        if (User.IsInRole(nameof(UserRole.Developer)) && task.AssignedToId != User.UserId())
            return Forbid();
        if (User.IsInRole(nameof(UserRole.QA)) &&
            !await db.ProjectMembers.AnyAsync(m => m.ProjectId == projectId && m.UserId == User.UserId()))
            return Forbid();

        var bugs = await db.TaskBugs
            .Where(bug => bug.TaskId == taskId)
            .OrderByDescending(bug => bug.ReportedAt)
            .Select(bug => new BugDto(
                bug.Id, bug.TaskId, bug.Title, bug.Description, bug.Status,
                bug.ReportedById, bug.ReportedBy.FullName, bug.ReportedAt,
                bug.ResolvedById, bug.ResolvedBy != null ? bug.ResolvedBy.FullName : null,
                bug.Resolution, bug.ResolvedAt,
                bug.ConfirmedById, bug.ConfirmedBy != null ? bug.ConfirmedBy.FullName : null,
                bug.QAComment, bug.ConfirmedAt))
            .ToListAsync();
        return Ok(bugs);
    }

    [HttpGet("~/api/qa/bugs"), Authorize(Roles = "QA")]
    public async Task<IActionResult> GetQaBugList()
    {
        var userId = User.UserId();
        var visibleProjects = db.Projects.VisibleTo(User).Select(project => project.Id);
        var memberProjects = db.ProjectMembers
            .Where(member => member.UserId == userId && visibleProjects.Contains(member.ProjectId))
            .Select(member => member.ProjectId);

        var bugs = await db.TaskBugs
            .Where(bug => memberProjects.Contains(bug.Task.ProjectId))
            .OrderBy(bug => bug.Task.Project.Name)
            .ThenBy(bug => bug.Task.Title)
            .ThenByDescending(bug => bug.ReportedAt)
            .Select(bug => new QaBugListDto(
                bug.Id, bug.Task.ProjectId, bug.Task.Project.Name, bug.TaskId, bug.Task.Title,
                bug.Task.AssignedTo == null ? null : bug.Task.AssignedTo.FullName,
                bug.Title, bug.Description, bug.Status, bug.ReportedBy.FullName, bug.ReportedAt,
                bug.Resolution, bug.ResolvedAt, bug.QAComment, bug.ConfirmedAt))
            .ToListAsync();
        return Ok(bugs);
    }

    [HttpPost("{taskId}/bugs"), Authorize(Roles = "QA")]
    public async Task<IActionResult> ReportBug(int projectId, int taskId, BugCreateDto dto)
    {
        var task = await db.ProjectTasks.FirstOrDefaultAsync(t =>
            t.Id == taskId && t.ProjectId == projectId);
        if (task is null) return NotFound();
        if (!await db.Projects.VisibleTo(User).AnyAsync(p => p.Id == projectId && p.Status == ProjectStatus.Active))
            return NotFound();
        if (!await db.ProjectMembers.AnyAsync(member =>
                member.ProjectId == projectId && member.UserId == User.UserId()))
            return Forbid();
        if (string.IsNullOrWhiteSpace(dto.Title) || string.IsNullOrWhiteSpace(dto.Description))
            return BadRequest("Bug title and description are required");
        if (dto.Title.Trim().Length > 200 || dto.Description.Trim().Length > 5000)
            return BadRequest("Bug title must be 200 characters or fewer and description 5000 or fewer");

        var bug = new TaskBug
        {
            TaskId = taskId,
            Title = dto.Title.Trim(),
            Description = dto.Description.Trim(),
            ReportedById = User.UserId()
        };
        db.TaskBugs.Add(bug);
        db.History.Add(new ProjectHistory
        {
            ProjectId = projectId,
            TeamId = task.TeamId,
            PerformedById = User.UserId(),
            Action = $"Bug '{bug.Title}' reported on task '{task.Title}'"
        });
        await db.SaveChangesAsync();
        return Ok(new { bug.Id });
    }

    [HttpPut("{taskId}/bugs/{bugId}/resolve"), Authorize(Roles = "Developer,TeamLead")]
    public async Task<IActionResult> ResolveBug(int projectId, int taskId, int bugId, BugResolveDto dto)
    {
        var task = await db.ProjectTasks.FirstOrDefaultAsync(t =>
            t.Id == taskId && t.ProjectId == projectId);
        if (task is null || task.AssignedToId != User.UserId()) return Forbid();
        var bug = await db.TaskBugs.FirstOrDefaultAsync(item => item.Id == bugId && item.TaskId == taskId);
        if (bug is null) return NotFound();
        if (bug.Status == BugStatus.Confirmed) return Conflict("Confirmed bugs cannot be changed");
        if (string.IsNullOrWhiteSpace(dto.Resolution) || dto.Resolution.Trim().Length > 5000)
            return BadRequest("Resolution details are required and must be 5000 characters or fewer");

        bug.Status = BugStatus.Resolved;
        bug.Resolution = dto.Resolution.Trim();
        bug.ResolvedById = User.UserId();
        bug.ResolvedAt = DateTime.UtcNow;
        bug.ConfirmedById = null;
        bug.ConfirmedAt = null;
        bug.QAComment = null;
        db.History.Add(new ProjectHistory
        {
            ProjectId = projectId,
            TeamId = task.TeamId,
            PerformedById = User.UserId(),
            Action = $"Bug '{bug.Title}' resolved on task '{task.Title}'"
        });
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpPut("{taskId}/bugs/{bugId}/confirm"), Authorize(Roles = "QA")]
    public async Task<IActionResult> ConfirmBug(int projectId, int taskId, int bugId, BugConfirmDto dto)
    {
        var task = await db.ProjectTasks.FirstOrDefaultAsync(t =>
            t.Id == taskId && t.ProjectId == projectId);
        if (task is null) return NotFound();
        if (!await db.ProjectMembers.AnyAsync(member =>
                member.ProjectId == projectId && member.UserId == User.UserId()))
            return Forbid();
        var bug = await db.TaskBugs.FirstOrDefaultAsync(item => item.Id == bugId && item.TaskId == taskId);
        if (bug is null) return NotFound();
        if (bug.Status != BugStatus.Resolved)
            return Conflict("Only resolved bugs can be confirmed or returned");

        if (dto.Confirm)
        {
            bug.Status = BugStatus.Confirmed;
            bug.ConfirmedById = User.UserId();
            bug.ConfirmedAt = DateTime.UtcNow;
            bug.QAComment = string.IsNullOrWhiteSpace(dto.Comment) ? null : dto.Comment.Trim();
        }
        else
        {
            bug.Status = BugStatus.Open;
            bug.ResolvedById = null;
            bug.ResolvedAt = null;
            bug.Resolution = null;
            bug.ConfirmedById = null;
            bug.ConfirmedAt = null;
            bug.QAComment = string.IsNullOrWhiteSpace(dto.Comment) ? "Returned by QA for further work" : dto.Comment.Trim();
        }
        db.History.Add(new ProjectHistory
        {
            ProjectId = projectId,
            TeamId = task.TeamId,
            PerformedById = User.UserId(),
            Action = $"Bug '{bug.Title}' { (dto.Confirm ? "confirmed resolved" : "returned for changes") }"
        });
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpGet("{taskId}/bugs/{bugId}/messages"), Authorize(Roles = "Developer,QA")]
    public async Task<IActionResult> GetBugMessages(int projectId, int taskId, int bugId)
    {
        var bug = await db.TaskBugs
            .Include(item => item.Task)
            .FirstOrDefaultAsync(item => item.Id == bugId && item.TaskId == taskId &&
                item.Task.ProjectId == projectId);
        if (bug is null) return NotFound();
        if (!CanAccessBugConversation(bug)) return Forbid();
        if (User.IsInRole(nameof(UserRole.QA)) &&
            !await db.ProjectMembers.AnyAsync(member =>
                member.ProjectId == projectId && member.UserId == User.UserId()))
            return Forbid();

        var messages = await db.BugMessages
            .Where(message => message.BugId == bugId)
            .OrderBy(message => message.CreatedAt)
            .ThenBy(message => message.Id)
            .Select(message => new BugMessageDto(
                message.Id, message.BugId, message.AuthorId, message.Author.FullName,
                message.Author.Role, message.Content, message.AttachmentFileName,
                message.AttachmentSize, message.CreatedAt))
            .ToListAsync();
        return Ok(messages);
    }

    [HttpPost("{taskId}/bugs/{bugId}/messages"), Authorize(Roles = "Developer,QA"), RequestSizeLimit(25_000_000)]
    public async Task<IActionResult> AddBugMessage(
        int projectId, int taskId, int bugId, [FromForm] string? content, [FromForm] IFormFile? file)
    {
        var bug = await db.TaskBugs
            .Include(item => item.Task)
            .FirstOrDefaultAsync(item => item.Id == bugId && item.TaskId == taskId &&
                item.Task.ProjectId == projectId);
        if (bug is null) return NotFound();
        if (!CanAccessBugConversation(bug)) return Forbid();
        var userId = User.UserId();
        if (User.IsInRole(nameof(UserRole.QA)) &&
            !await db.ProjectMembers.AnyAsync(member => member.ProjectId == projectId && member.UserId == userId))
            return Forbid();

        content = content?.Trim();
        if (string.IsNullOrWhiteSpace(content) && file is null)
            return BadRequest("Enter a message or attach a file");
        if (content?.Length > 5000)
            return BadRequest("Message content must be 5000 characters or fewer");
        if (file is not null && file.Length == 0)
            return BadRequest("Attached file is empty");
        if (file is not null && file.Length > 20_000_000)
            return BadRequest("Attached file must be 20 MB or smaller");

        var attachmentFileName = file is null ? null : Path.GetFileName(file.FileName);
        if (file is not null && string.IsNullOrWhiteSpace(attachmentFileName))
            return BadRequest("Attached file name is invalid");

        var author = await db.Users
            .Where(user => user.Id == userId && user.IsActive)
            .Select(user => new { user.FullName, user.Role })
            .SingleOrDefaultAsync();
        if (author is null) return Forbid();

        var message = new BugMessage
        {
            BugId = bugId,
            AuthorId = userId,
            Content = content ?? "",
            AttachmentFileName = attachmentFileName,
            AttachmentStoredName = file is null ? null : Guid.NewGuid().ToString("N"),
            AttachmentSize = file?.Length,
        };

        if (file is not null)
        {
            Directory.CreateDirectory(UploadFolder);
            await using var stream = System.IO.File.Create(Path.Combine(UploadFolder, message.AttachmentStoredName!));
            await file.CopyToAsync(stream);
        }

        db.BugMessages.Add(message);
        await db.SaveChangesAsync();

        return Ok(new BugMessageDto(
            message.Id, message.BugId, message.AuthorId, author.FullName, author.Role,
            message.Content, message.AttachmentFileName, message.AttachmentSize, message.CreatedAt));
    }

    [HttpGet("{taskId}/bugs/{bugId}/messages/{messageId}/attachment"), Authorize(Roles = "Developer,QA")]
    public async Task<IActionResult> DownloadBugMessageAttachment(
        int projectId, int taskId, int bugId, int messageId)
    {
        var bug = await db.TaskBugs
            .Include(item => item.Task)
            .FirstOrDefaultAsync(item => item.Id == bugId && item.TaskId == taskId &&
                item.Task.ProjectId == projectId);
        if (bug is null) return NotFound();
        if (!CanAccessBugConversation(bug)) return Forbid();
        if (User.IsInRole(nameof(UserRole.QA)) &&
            !await db.ProjectMembers.AnyAsync(member =>
                member.ProjectId == projectId && member.UserId == User.UserId()))
            return Forbid();

        var message = await db.BugMessages.FirstOrDefaultAsync(item =>
            item.Id == messageId && item.BugId == bugId);
        if (message?.AttachmentStoredName is null || message.AttachmentFileName is null)
            return NotFound();

        var path = Path.Combine(UploadFolder, message.AttachmentStoredName);
        return System.IO.File.Exists(path)
            ? PhysicalFile(path, "application/octet-stream", message.AttachmentFileName)
            : NotFound();
    }

    private bool CanAccessBugConversation(TaskBug bug) =>
        (User.IsInRole(nameof(UserRole.Developer)) && bug.Task.AssignedToId == User.UserId()) ||
        (User.IsInRole(nameof(UserRole.QA)) && bug.ReportedById == User.UserId());
}

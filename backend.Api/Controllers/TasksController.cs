using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using backend.Api.Data;
using backend.Api.DTOs;
using backend.Api.Helpers;
using backend.Api.Models;

namespace backend.Api.Controllers;

[ApiController, Route("api/projects/{projectId}/tasks"), Authorize]
public partial class TasksController(AppDbContext db, IWebHostEnvironment env) : ControllerBase
{
    private string UploadFolder => Path.Combine(env.ContentRootPath, "Uploads");

    [HttpGet]
    public async Task<IActionResult> GetAll(int projectId)
    {
        if (!await db.Projects.VisibleTo(User).AnyAsync(p => p.Id == projectId)) return NotFound();

        var tasks = db.ProjectTasks.Where(t => t.ProjectId == projectId);
        if (User.IsInRole(nameof(UserRole.Employee)))
            tasks = tasks.Where(t => t.AssignedToId == User.UserId());
        else if (User.IsInRole(nameof(UserRole.TeamLead)))
            tasks = tasks.Where(t => t.Team != null && t.Team.TeamLeadId == User.UserId());

        return Ok(await tasks.OrderBy(t => t.DueDate).Select(t => new TaskDto(
            t.Id, t.Title, t.AssignedToId, t.AssignedTo == null ? null : t.AssignedTo.FullName,
            t.Status, t.DueDate, t.Priority, t.ReviewedAt, t.TeamId,
            t.Team == null ? null : t.Team.Name, t.Description, t.StartDate, t.RequiresQa, t.QaTesterId,
            t.QaTester == null ? null : t.QaTester.FullName, t.QaPassedAt, t.AssignedTo == null ? null : t.AssignedTo.Role)).ToListAsync());
    }

    [HttpPost, Authorize(Roles = "TeamLead")]
    public Task<IActionResult> Create(int projectId, TaskCreateDto dto) =>
        CreateTasks(projectId, [dto], batch: false);

    [HttpPost("bulk"), Authorize(Roles = "TeamLead")]
    public Task<IActionResult> CreateBulk(int projectId, TaskBatchCreateDto dto) =>
        CreateTasks(projectId, dto.Tasks, batch: true);

    private async Task<IActionResult> CreateTasks(int projectId, TaskCreateDto[] requests, bool batch)
    {
        if (requests is null || requests.Length is < 1 or > 25 || requests.Any(request => request is null))
            return BadRequest("Provide between 1 and 25 tasks");
        await using var transaction = await db.BeginUpdateAsync();
        if (!await db.Projects.VisibleTo(User).AnyAsync(p => p.Id == projectId && p.Status == ProjectStatus.Active))
            return NotFound();
        var leadId = User.UserId();
        var teams = await db.Teams.Where(team => team.ProjectId == projectId && team.TeamLeadId == leadId)
            .OrderBy(team => team.Id)
            .Select(team => new
            {
                team.Id,
                MemberIds = team.Members.Where(member => member.User.IsActive &&
                    (member.User.Role == UserRole.Employee || member.User.Role == UserRole.QATester))
                    .Select(member => member.UserId).ToList()
            }).ToListAsync();
        var tasks = new List<ProjectTask>(requests.Length);
        for (var index = 0; index < requests.Length; index++)
        {
            var dto = requests[index];
            IActionResult Invalid(string message) => BadRequest(batch ? $"Task {index + 1}: {message}" : message);
            if (string.IsNullOrWhiteSpace(dto.Title)) return Invalid("Enter a task title");
            if (!dto.DueDate.HasValue) return Invalid("Enter a deadline");
            if (dto.StartDate > DateOnly.FromDateTime(dto.DueDate.Value))
                return Invalid("The deadline must be on or after the start date");
            if (dto.Description?.Length > 5000) return Invalid("Use 5000 characters or fewer for the description");
            if (!Enum.IsDefined(dto.Priority)) return Invalid("Select a valid priority");
            if (dto.AssignedToId is not int assigneeId) return Invalid("Select a task assignee");
            var team = teams.FirstOrDefault(item => (!dto.TeamId.HasValue || item.Id == dto.TeamId) &&
                (assigneeId == leadId || item.MemberIds.Contains(assigneeId)));
            if (team is null) return Invalid("Select yourself or an active member of your team");

            tasks.Add(new ProjectTask
            {
                ProjectId = projectId,
                Title = dto.Title.Trim(),
                Description = string.IsNullOrWhiteSpace(dto.Description) ? null : dto.Description.Trim(),
                AssignedToId = assigneeId,
                AssignedById = leadId,
                TeamId = team.Id,
                StartDate = dto.StartDate,
                DueDate = dto.DueDate,
                Priority = dto.Priority,
                RequiresQa = dto.RequiresQa
            });
        }
        db.ProjectTasks.AddRange(tasks);
        db.History.AddRange(tasks.Select(task => new ProjectHistory
        {
            ProjectId = projectId, TeamId = task.TeamId, PerformedById = leadId, Action = $"Task '{task.Title}' created"
        }));
        await db.SaveChangesAsync();
        foreach (var task in tasks)
        {
            AddActivity(task, "assigned", "Task assigned.");
            NotifyTask(task, "task", $"Task assigned to you: {task.Title}", task.AssignedToId);
        }
        await db.SaveChangesAsync();
        await transaction.CommitAsync();
        return CreatedAtAction(nameof(GetAll), new { projectId },
            batch ? (object)new { Ids = tasks.Select(task => task.Id).ToArray() } : new { tasks[0].Id });
    }

    [HttpPut("{taskId}/status"), Authorize(Roles = "Manager,TeamLead,Employee,QATester")]
    public async Task<IActionResult> UpdateStatus(int projectId, int taskId, TaskStatusDto dto)
    {
        await using var transaction = await db.BeginUpdateAsync();
        var task = await FindTask(projectId, taskId, activeOnly: true);
        if (task is null) return NotFound();
        var status = dto.Status;
        string kind;
        string message;
        int? recipient = null;

        if (User.IsInRole("Manager") && task.AssignedToId != User.UserId())
        {
            if (task.Status is not (WorkStatus.Todo or WorkStatus.InProgress) ||
                status is not (WorkStatus.Todo or WorkStatus.InProgress))
                return Conflict("Use the review actions to update this task.");
            kind = "status";
            message = status == WorkStatus.Todo ? "Task moved to To Do." : "Task moved to In Progress.";
        }
        else
        {
            if (task.AssignedToId != User.UserId()) return Forbid();
            if (status == WorkStatus.InProgress && task.Status == WorkStatus.Todo)
            {
                kind = "started";
                message = "Work started.";
            }
            else if (status == WorkStatus.InReview && task.Status is WorkStatus.InProgress or WorkStatus.Correction)
            {
                kind = task.Status == WorkStatus.Correction ? "resubmitted" : "submitted";
                message = task.Status == WorkStatus.Correction ? "Corrections resubmitted for review." : "Task submitted for review.";
                recipient = ReviewerId(task);
            }
            else if (status == WorkStatus.QaTesting && task.Status == WorkStatus.QaChanges && task.QaTesterId.HasValue)
            {
                if (await db.TaskBugs.AnyAsync(bug => bug.TaskId == taskId && bug.Status == BugStatus.Open))
                    return Conflict("Submit a resolution for each open bug before requesting retesting.");
                kind = "qa_resubmitted";
                message = "Bug fixes resubmitted directly to QA for retesting.";
                recipient = task.QaTesterId;
            }
            else if (User.IsInRole("TeamLead") && status == WorkStatus.Completed && task.Status == WorkStatus.InProgress &&
                !task.RequiresQa && !task.QaTesterId.HasValue)
            {
                kind = "completed";
                message = "Team Leader marked their task complete.";
                recipient = task.Project.ManagerId;
            }
            else return Conflict("This status change is unavailable for the current task stage.");
        }

        if (task.Status == status) return NoContent();
        task.Status = status;
        LogWorkflow(task, kind, message);
        NotifyTask(task, "task", $"{task.Title}: {message}", recipient);
        await db.SaveChangesAsync();
        await transaction.CommitAsync();
        return NoContent();
    }

    [HttpPut("{taskId:int}/review"), Authorize(Roles = "Manager,TeamLead"), Consumes("application/json")]
    public Task<IActionResult> Review(int projectId, int taskId, TaskReviewDto dto) =>
        ReviewTask(projectId, taskId, dto, []);

    [HttpGet("{taskId}/bugs")]
    public async Task<IActionResult> GetBugs(int projectId, int taskId)
    {
        var task = await db.ProjectTasks.FirstOrDefaultAsync(t =>
            t.Id == taskId && t.ProjectId == projectId);
        if (task is null || !await db.Projects.VisibleTo(User).AnyAsync(p => p.Id == projectId))
            return NotFound();
        if (User.IsInRole(nameof(UserRole.Employee)) && task.AssignedToId != User.UserId())
            return Forbid();
        if (User.IsInRole(nameof(UserRole.QATester)) &&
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
                bug.QAComment, bug.ConfirmedAt, bug.Severity, bug.StepsToReproduce, bug.ExpectedResult, bug.ActualResult))
            .ToListAsync();
        return Ok(bugs);
    }

    [HttpGet("~/api/qa/bugs"), Authorize(Roles = "QATester")]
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
                bug.Title, bug.Description, bug.Status, bug.ReportedById, bug.ReportedBy.FullName, bug.ReportedAt,
                bug.Resolution, bug.ResolvedAt, bug.QAComment, bug.ConfirmedAt))
            .ToListAsync();
        return Ok(bugs);
    }

    [HttpPost("{taskId:int}/bugs"), Authorize(Roles = "QATester"), Consumes("application/json")]
    public Task<IActionResult> ReportBug(int projectId, int taskId, BugCreateDto dto) => ReportTaskBug(projectId, taskId, dto, []);

    [HttpPost("{taskId:int}/bugs"), Authorize(Roles = "QATester"), Consumes("multipart/form-data"), RequestSizeLimit(22_000_000)]
    public Task<IActionResult> ReportBugWithAttachments(int projectId, int taskId, [FromForm] string title, [FromForm] string description,
        [FromForm] string? severity, [FromForm] string? stepsToReproduce, [FromForm] string? expectedResult,
        [FromForm] string? actualResult, [FromForm] List<IFormFile> attachments) =>
        ReportTaskBug(projectId, taskId, new BugCreateDto(title, description, severity, stepsToReproduce, expectedResult, actualResult), attachments);

    private async Task<IActionResult> ReportTaskBug(int projectId, int taskId, BugCreateDto dto, List<IFormFile> attachments)
    {
        await using var transaction = await db.BeginUpdateAsync();
        var task = await FindTask(projectId, taskId, activeOnly: true);
        if (task is null) return NotFound();
        var testerId = User.UserId();
        if (!await ProjectTesters(projectId).AnyAsync(tester => tester.Id == testerId)) return Forbid();
        if (task.QaTesterId != testerId) return Forbid();
        if (task.Status is not (WorkStatus.QaTesting or WorkStatus.QaChanges))
            return Conflict("This task is not open for bug reporting.");
        if (string.IsNullOrWhiteSpace(dto.Title) || string.IsNullOrWhiteSpace(dto.Description))
            return BadRequest("Bug title and description are required");
        if (dto.Title.Trim().Length > 200 || dto.Description.Trim().Length > 5000)
            return BadRequest("Bug title must be 200 characters or fewer and description 5000 or fewer");
        var fields = new[] { dto.StepsToReproduce, dto.ExpectedResult, dto.ActualResult };
        if ((dto.Severity is not null && dto.Severity is not ("low" or "medium" or "high" or "critical")) ||
            fields.Any(field => field?.Trim().Length > 5000))
            return BadRequest("Optional bug details must use a valid severity and at most 5,000 characters per field.");
        if (InvalidAttachments(attachments)) return BadRequest("Attach up to 5 nonempty files, 10 MB each and 20 MB total.");

        var bug = new TaskBug
        {
            TaskId = taskId,
            Title = dto.Title.Trim(),
            Description = dto.Description.Trim(),
            ReportedById = testerId,
            Severity = dto.Severity,
            StepsToReproduce = dto.StepsToReproduce?.Trim(),
            ExpectedResult = dto.ExpectedResult?.Trim(),
            ActualResult = dto.ActualResult?.Trim()
        };
        db.TaskBugs.Add(bug);
        task.Status = WorkStatus.QaChanges;
        task.QaPassedAt = null;
        await AttachFiles(AddActivity(task, "bug_report", $"Bug reported: {bug.Title}"), attachments);
        NotifyTask(task, "task", $"QA reported a bug on {task.Title}: {bug.Title}", task.AssignedToId, ReviewerId(task));
        db.History.Add(new ProjectHistory
        {
            ProjectId = projectId,
            TeamId = task.TeamId,
            PerformedById = User.UserId(),
            Action = $"Bug '{bug.Title}' reported on task '{task.Title}'"
        });
        await db.SaveChangesAsync();
        await transaction.CommitAsync();
        return Ok(new { bug.Id });
    }

    [HttpPut("{taskId}/bugs/{bugId}/resolve"), Authorize(Roles = "Employee,TeamLead,QATester")]
    public async Task<IActionResult> ResolveBug(int projectId, int taskId, int bugId, BugResolveDto dto)
    {
        await using var transaction = await db.BeginUpdateAsync();
        var task = await FindTask(projectId, taskId, activeOnly: true);
        if (task is null || task.AssignedToId != User.UserId()) return Forbid();
        if (task.QaTesterId.HasValue && task.Status != WorkStatus.QaChanges)
            return Conflict("QA must return this task before its bugs can be changed.");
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
        AddActivity(task, "bug_resolved", $"{bug.Title}: {bug.Resolution}");
        db.History.Add(new ProjectHistory
        {
            ProjectId = projectId,
            TeamId = task.TeamId,
            PerformedById = User.UserId(),
            Action = $"Bug '{bug.Title}' resolved on task '{task.Title}'"
        });
        await db.SaveChangesAsync();
        await transaction.CommitAsync();
        return NoContent();
    }

    [HttpPut("{taskId}/bugs/{bugId}/confirm"), Authorize(Roles = "QATester")]
    public async Task<IActionResult> ConfirmBug(int projectId, int taskId, int bugId, BugConfirmDto dto)
    {
        await using var transaction = await db.BeginUpdateAsync();
        var task = await FindTask(projectId, taskId, activeOnly: true);
        if (task is null) return NotFound();
        if (!await ProjectTesters(projectId).AnyAsync(tester => tester.Id == User.UserId())) return Forbid();
        if (task.QaTesterId.HasValue && task.QaTesterId != User.UserId()) return Forbid();
        if (task.QaTesterId.HasValue && task.Status != WorkStatus.QaTesting)
            return Conflict("Wait for the developer to resubmit the task for retesting.");
        var bug = await db.TaskBugs.FirstOrDefaultAsync(item => item.Id == bugId && item.TaskId == taskId);
        if (bug is null) return NotFound();
        if (bug.Status != BugStatus.Resolved && (dto.Confirm || bug.Status != BugStatus.Confirmed))
            return Conflict("Choose a resolved bug to close or reopen.");
        if (dto.Comment?.Trim().Length > 5000)
            return BadRequest("Use 5000 characters or fewer for the QA comment");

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
            if (task.QaTesterId.HasValue) task.Status = WorkStatus.QaChanges;
            task.QaPassedAt = null;
            NotifyTask(task, "task", $"QA reopened a bug on {task.Title}: {bug.Title}", task.AssignedToId);
        }
        AddActivity(task, dto.Confirm ? "bug_closed" : "bug_reopened", $"{bug.Title}{(bug.QAComment is null ? "" : $": {bug.QAComment}")}");
        db.History.Add(new ProjectHistory
        {
            ProjectId = projectId,
            TeamId = task.TeamId,
            PerformedById = User.UserId(),
            Action = $"Bug '{bug.Title}' { (dto.Confirm ? "confirmed resolved" : "returned for changes") }"
        });
        await db.SaveChangesAsync();
        await transaction.CommitAsync();
        return NoContent();
    }

    [HttpGet("{taskId}/bugs/{bugId}/messages"), Authorize(Roles = "Employee,QATester")]
    public async Task<IActionResult> GetBugMessages(int projectId, int taskId, int bugId)
    {
        var bug = await db.TaskBugs
            .Include(item => item.Task)
            .FirstOrDefaultAsync(item => item.Id == bugId && item.TaskId == taskId &&
                item.Task.ProjectId == projectId);
        if (bug is null) return NotFound();
        if (!CanAccessBugConversation(bug)) return Forbid();
        if (User.IsInRole(nameof(UserRole.QATester)) &&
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

    [HttpPost("{taskId}/bugs/{bugId}/messages"), Authorize(Roles = "Employee,QATester"), RequestSizeLimit(25_000_000)]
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
        if (User.IsInRole(nameof(UserRole.QATester)) &&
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

    [HttpGet("{taskId}/bugs/{bugId}/messages/{messageId}/attachment"), Authorize(Roles = "Employee,QATester")]
    public async Task<IActionResult> DownloadBugMessageAttachment(
        int projectId, int taskId, int bugId, int messageId)
    {
        var bug = await db.TaskBugs
            .Include(item => item.Task)
            .FirstOrDefaultAsync(item => item.Id == bugId && item.TaskId == taskId &&
                item.Task.ProjectId == projectId);
        if (bug is null) return NotFound();
        if (!CanAccessBugConversation(bug)) return Forbid();
        if (User.IsInRole(nameof(UserRole.QATester)) &&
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
        (User.IsInRole(nameof(UserRole.Employee)) && bug.Task.AssignedToId == User.UserId()) ||
        (User.IsInRole(nameof(UserRole.QATester)) && bug.ReportedById == User.UserId());
}

# backend.Api/Controllers/FilesController.cs

[Open actual source](../../../backend.Api/Controllers/FilesController.cs) · [Study index](../../00_START_HERE.md)

## Purpose

List metadata, store uploads and return physical downloads.

## Dependencies, types and declarations

Projects.VisibleTo checks project scope, then Files.VisibleTo checks attachment scope. Request limits, length checks and optional task ownership checks run before writing. SQL stores file metadata and history while generated names locate disk content.

- Line 1. **using Microsoft.AspNetCore.Authorization;** supplies identity and role attributes.
- Line 2. **using Microsoft.AspNetCore.Mvc;** supplies controller types and route/model-binding attributes.
- Line 3. **using Microsoft.EntityFrameworkCore;** supplies LINQ query execution and EF model/provider operations.
- Line 4. **using backend.Api.Data;** supplies AppDbContext.
- Line 5. **using backend.Api.DTOs;** supplies HTTP data contracts.
- Line 6. **using backend.Api.Helpers;** supplies visibility, claims or staffing extensions.
- Line 7. **using backend.Api.Models;** supplies entities and enums.
- Line 9. **namespace backend.Api.Controllers;** supplies groups this file’s declarations.

## Connections and functions

- **List** GET /api/projects/{projectId}/files. Roles Any. Input ?taskId (optional). Result 200 FileDto[], 404. Storage Projects and visible Files read. React caller TaskDetailsModal.
- **Upload** POST /api/projects/{projectId}/files. Roles A,M,L,E. Input Multipart file and optional taskId. Result 200 empty, 400, 403, 404. Storage Files and History insert; disk write. React caller TaskDetailsModal upload.
- **Download** GET /api/projects/{projectId}/files/{fileId}/download. Roles Any. Input —. Result 200 bytes, 404. Storage Files read and disk streaming. React caller TaskDetailsModal and TeamSummaryCard.
- **List** (line 17). Check project scope, compose file scope, optionally constrain taskId, order recent first and return FileDto metadata.
- **Upload** (line 30). Validate project and size, check optional task within project and role ownership, then copy bytes to Uploads and stage file metadata and history.
- **Download** (line 85). Check visible project and file, build disk path using StoredName and return PhysicalFile if it exists.

## Code walkthrough

### Dependencies and class state (lines 1–15)

Projects.VisibleTo checks project scope, then Files.VisibleTo checks attachment scope. Request limits, length checks and optional task ownership checks run before writing. SQL stores file metadata and history while generated names locate disk content.

~~~csharp
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using backend.Api.Data;
using backend.Api.DTOs;
using backend.Api.Helpers;
using backend.Api.Models;

namespace backend.Api.Controllers;

[ApiController, Route("api/projects/{projectId}/files"), Authorize]
public class FilesController(AppDbContext db, IWebHostEnvironment env) : ControllerBase
{
    private string Folder => Path.Combine(env.ContentRootPath, "Uploads");
~~~


### List (lines 16–28)

Check project scope, compose file scope, optionally constrain taskId, order recent first and return FileDto metadata.

~~~csharp
    [HttpGet]
    public async Task<IActionResult> List(int projectId, [FromQuery] int? taskId)
    {
        if (!await db.Projects.VisibleTo(User).AnyAsync(p => p.Id == projectId)) return NotFound();
        var files = db.Files.VisibleTo(User).Where(file => file.ProjectId == projectId);
        if (taskId.HasValue)
            files = files.Where(file => file.TaskId == taskId.Value);

        return Ok(await files.OrderByDescending(file => file.UploadedAt)
            .Select(file => new FileDto(file.Id, file.FileName, file.Size,
                file.UploadedBy.FullName, file.UploadedAt, file.TaskId)).ToListAsync());
    }
~~~


### Upload (lines 29–83)

Validate project and size, check optional task within project and role ownership, then copy bytes to Uploads and stage file metadata and history.

~~~csharp
    [HttpPost, Authorize(Roles = "Admin,Manager,TeamLead,Employee"), RequestSizeLimit(25_000_000)]
    public async Task<IActionResult> Upload(int projectId, IFormFile file, [FromForm] int? taskId)
    {
        var isAdmin = User.IsInRole(nameof(UserRole.Admin));
        if (!await db.Projects.VisibleTo(User).AnyAsync(p => p.Id == projectId &&
                (isAdmin || p.Status == ProjectStatus.Active)))
            return NotFound();
        if (file is null) return BadRequest("Select a file");
        if (file.Length == 0) return BadRequest("Empty file");
        if (file.Length > 20_000_000) return BadRequest("File must be 20 MB or smaller");

        int? teamId = null;
        if (taskId.HasValue)
        {
            var task = await db.ProjectTasks.Include(item => item.Team)
                .FirstOrDefaultAsync(item => item.Id == taskId.Value && item.ProjectId == projectId);
            if (task is null) return NotFound("Task not found in this project");
            if (User.IsInRole(nameof(UserRole.Employee)) && task.AssignedToId != User.UserId())
                return Forbid();
            if (User.IsInRole(nameof(UserRole.TeamLead)) &&
                task.Team?.TeamLeadId != User.UserId())
                return Forbid();
            teamId = task.TeamId;
        }
        else if (User.IsInRole(nameof(UserRole.Employee)) || User.IsInRole(nameof(UserRole.TeamLead)))
        {
            return BadRequest("Select a task to attach this deliverable");
        }

        Directory.CreateDirectory(Folder);
        var stored = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
        await using (var fs = System.IO.File.Create(Path.Combine(Folder, stored)))
            await file.CopyToAsync(fs);

        db.Files.Add(new ProjectFile
        {
            ProjectId = projectId,
            TaskId = taskId,
            FileName = Path.GetFileName(file.FileName),
            StoredName = stored,
            ContentType = file.ContentType,
            Size = file.Length,
            UploadedById = User.UserId()
        });
        db.History.Add(new ProjectHistory
        {
            ProjectId = projectId,
            TeamId = teamId,
            PerformedById = User.UserId(),
            Action = $"File '{file.FileName}' uploaded"
        });
        await db.SaveChangesAsync();
        return Ok();
    }
~~~

### Download (lines 84–94)

Check visible project and file, build disk path using StoredName and return PhysicalFile if it exists.

~~~csharp
    [HttpGet("{fileId}/download")]
    public async Task<IActionResult> Download(int projectId, int fileId)
    {
        if (!await db.Projects.VisibleTo(User).AnyAsync(p => p.Id == projectId)) return NotFound();
        var f = await db.Files.VisibleTo(User).FirstOrDefaultAsync(x => x.Id == fileId && x.ProjectId == projectId);
        if (f is null) return NotFound();
        var path = Path.Combine(Folder, f.StoredName);
        return System.IO.File.Exists(path) ? PhysicalFile(path, f.ContentType, f.FileName) : NotFound();
    }
}
~~~


## Where each identifier goes

For project 12, task 31 and file 50, the route projectId checks project visibility. In List the optional taskId narrows metadata; in Upload the [FromForm] taskId links a selected work item; in Download the route fileId selects an existing file record. The task's team is copied to History.TeamId for the upload activity line. The newly uploaded deliverable metadata uses TaskId and leaves its own TeamId unset. Team resources supplied to TeamsController use the team association.

The Folder property is derived from IWebHostEnvironment.ContentRootPath. Upload creates the directory, builds a generated storage name plus the original extension, streams bytes and saves metadata/history. The list projection provides human filename, size, uploader, time and task ID. PhysicalFile uses the stored path and passes the response filename and content type. An absent physical file yields 404 even if metadata exists.

## Practical example

Uploading a small test file to task 31 produces metadata and a retrievable attachment.

## Viva practice

**Why generate StoredName independently of FileName?** It avoids collisions and decouples disk identity from the download name.

## Revision

Projects.VisibleTo checks project scope, then Files.VisibleTo checks attachment scope. Request limits, length checks and optional task ownership checks run before writing. SQL stores file metadata and history while generated names locate disk content.

[API reference](../../08_API_Reference.md) · [Business rules](../../12_Business_Logic.md)

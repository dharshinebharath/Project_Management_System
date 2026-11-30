# backend.Api/Controllers/RequestsController.cs

[Open actual source](../../../backend.Api/Controllers/RequestsController.cs) · [Study index](../../00_START_HERE.md)

## Purpose

Provide API-only Manager staffing requests and Admin decisions.

## Dependencies, types and declarations

GetAll filters Managers to their own requests. Create validates active ownership and employee, then blocks a current member or matching pending request. Review revalidates approval inside the staffing transaction and adds project membership and history.

- Line 1. **using Microsoft.AspNetCore.Authorization;** supplies identity and role attributes.
- Line 2. **using Microsoft.AspNetCore.Mvc;** supplies controller types and route/model-binding attributes.
- Line 3. **using Microsoft.EntityFrameworkCore;** supplies LINQ query execution and EF model/provider operations.
- Line 4. **using backend.Api.Data;** supplies AppDbContext.
- Line 5. **using backend.Api.DTOs;** supplies HTTP data contracts.
- Line 6. **using backend.Api.Helpers;** supplies visibility, claims or staffing extensions.
- Line 7. **using backend.Api.Models;** supplies entities and enums.
- Line 9. **namespace backend.Api.Controllers;** supplies groups this file’s declarations.

## Connections and functions

- **GetAll** GET /api/requests. Roles A,M. Input —. Result 200 RequestDto[]. Storage Requests plus Project/User names read. React caller —.
- **Create** POST /api/requests. Roles M. Input RequestCreateDto. Result 200 empty, 400, 403, 409. Storage Requests insert; ProjectMembers and Users check. React caller —.
- **Review** PUT /api/requests/{id}/review. Roles A. Input RequestReviewDto. Result 204, 400, 404, 409. Storage Requests update, conditional ProjectMembers and History insert. React caller —.
- **GetAll** (line 15). Select request projections in descending CreatedAt order. Admin sees all, Manager sees own requests.
- **Create** (line 26). Require a Manager's active project and active Employee. Block existing project membership and matching pending request. Save as Pending.
- **Review** (line 52). Acquire staffing lock, require Pending request, set decision time/status, revalidate active staffing on approval and add membership/history. Commit and return 204.

## Code walkthrough

### Dependencies and class state (lines 1–13)

GetAll filters Managers to their own requests. Create validates active ownership and employee, then blocks a current member or matching pending request. Review revalidates approval inside the staffing transaction and adds project membership and history.

~~~csharp
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using backend.Api.Data;
using backend.Api.DTOs;
using backend.Api.Helpers;
using backend.Api.Models;

namespace backend.Api.Controllers;

[ApiController, Route("api/[controller]"), Authorize]
public class RequestsController(AppDbContext db) : ControllerBase
{
~~~


### GetAll (lines 14–24)

Select request projections in descending CreatedAt order. Admin sees all, Manager sees own requests.

~~~csharp
    [HttpGet, Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> GetAll()
    {
        var q = db.Requests.AsQueryable();
        if (User.IsInRole("Manager")) q = q.Where(r => r.RequestedById == User.UserId());

        return Ok(await q.OrderByDescending(r => r.CreatedAt).Select(r => new RequestDto(
            r.Id, r.ProjectId, r.Project.Name, r.EmployeeId, r.Employee.FullName,
            r.RequestedBy.FullName, r.Note, r.Status, r.CreatedAt)).ToListAsync());
    }
~~~


### Create (lines 25–50)

Require a Manager's active project and active Employee. Block existing project membership and matching pending request. Save as Pending.

~~~csharp
    [HttpPost, Authorize(Roles = "Manager")]
    public async Task<IActionResult> Create(RequestCreateDto dto)
    {
        var me = User.UserId();
        if (!await db.Projects.AnyAsync(p => p.Id == dto.ProjectId && p.ManagerId == me &&
                p.Status == ProjectStatus.Active))
            return Forbid();
        if (!await db.Users.AnyAsync(u => u.Id == dto.EmployeeId && u.Role == UserRole.Employee && u.IsActive))
            return BadRequest("Invalid employee");
        if (await db.ProjectMembers.AnyAsync(m => m.ProjectId == dto.ProjectId && m.UserId == dto.EmployeeId))
            return Conflict("Employee already in this project");
        if (await db.Requests.AnyAsync(r => r.ProjectId == dto.ProjectId && r.EmployeeId == dto.EmployeeId
                                            && r.Status == RequestStatus.Pending))
            return Conflict("A pending request already exists");

        db.Requests.Add(new TeamRequest
        {
            ProjectId = dto.ProjectId,
            EmployeeId = dto.EmployeeId,
            RequestedById = me,
            Note = dto.Note
        });
        await db.SaveChangesAsync();
        return Ok();
    }
~~~


### Review (lines 51–86)

Acquire staffing lock, require Pending request, set decision time/status, revalidate active staffing on approval and add membership/history. Commit and return 204.

~~~csharp
    [HttpPut("{id}/review"), Authorize(Roles = "Admin")]
    public async Task<IActionResult> Review(int id, RequestReviewDto dto)
    {
        await using var transaction = await db.BeginUpdateAsync();
        var r = await db.Requests.Include(x => x.Employee).Include(x => x.Project)
            .FirstOrDefaultAsync(x => x.Id == id);
        if (r is null) return NotFound();
        if (r.Status != RequestStatus.Pending) return BadRequest("Already reviewed");

        r.Status = dto.Approve ? RequestStatus.Approved : RequestStatus.Rejected;
        r.ReviewedAt = DateTime.UtcNow;

        if (dto.Approve)
        {
            if (r.Project.Status != ProjectStatus.Active || !r.Employee.IsActive ||
                r.Employee.Role != UserRole.Employee)
                return Conflict("Approval requires an active project and employee");
            if (await db.EmployeesHaveOtherActiveProject(r.ProjectId, [r.EmployeeId]))
                return Conflict("This employee already belongs to another active project");
            if (await db.ProjectMembers.AnyAsync(member => member.ProjectId == r.ProjectId &&
                    member.UserId == r.EmployeeId))
                return Conflict("Employee already in this project");
            db.ProjectMembers.Add(new ProjectMember { ProjectId = r.ProjectId, UserId = r.EmployeeId });
            db.History.Add(new ProjectHistory
            {
                ProjectId = r.ProjectId,
                PerformedById = User.UserId(),
                Action = $"{r.Employee.FullName} added to the project (request approved)"
            });
        }
        await db.SaveChangesAsync();
        await transaction.CommitAsync();
        return NoContent();
    }
}
~~~


## Practical example

Manager requests Employee 25. An Admin decision can add project membership.

## Viva practice

**Does approving a request put the employee on a team?** It adds a ProjectMember. The team roster is managed separately.

## Revision

GetAll filters Managers to their own requests. Create validates active ownership and employee, then blocks a current member or matching pending request. Review revalidates approval inside the staffing transaction and adds project membership and history.

[API reference](../../08_API_Reference.md) · [Business rules](../../12_Business_Logic.md)

# backend.Api/Controllers/UsersController.cs

[Open actual source](../../../backend.Api/Controllers/UsersController.cs) · [Study index](../../00_START_HERE.md)

## Purpose

Admin account maintenance and filtered employee, manager and lead lookups.

## Dependencies, types and declarations

Create validates role, normalized email and password policy, then hashes. Update protects existing teams and open work before changing roles. Delete sets IsActive false. Lookups emit UserDto projections.

- Line 1. **using Microsoft.AspNetCore.Authorization;** supplies identity and role attributes.
- Line 2. **using Microsoft.AspNetCore.Mvc;** supplies controller types and route/model-binding attributes.
- Line 3. **using Microsoft.EntityFrameworkCore;** supplies LINQ query execution and EF model/provider operations.
- Line 4. **using System.ComponentModel.DataAnnotations;** supplies framework or local types.
- Line 5. **using System.Text;** supplies UTF-8 encoding and byte count.
- Line 6. **using backend.Api.Data;** supplies AppDbContext.
- Line 7. **using backend.Api.DTOs;** supplies HTTP data contracts.
- Line 8. **using backend.Api.Models;** supplies entities and enums.
- Line 10. **namespace backend.Api.Controllers;** supplies groups this file’s declarations.

## Connections and functions

- **GetAll** GET /api/users. Roles A. Input —. Result 200 UserDto[]. Storage Users read. React caller App workspace / TeamPage.
- **Employees** GET /api/users/employees. Roles A,M. Input —. Result 200 UserDto[]. Storage Active Employees read. React caller —.
- **Managers** GET /api/users/managers. Roles A. Input —. Result 200 UserDto[]. Storage Active Managers read. React caller App workspace / ProjectForm.
- **TeamLeads** GET /api/users/team-leads. Roles A,M. Input —. Result 200 UserDto[]. Storage Active Team Leads read. React caller —.
- **Create** POST /api/users. Roles A. Input UserCreateDto. Result 200 UserDto, 400, 409. Storage Users insert. React caller TeamPage / UserForm.
- **Update** PUT /api/users/{id}. Roles A. Input UserUpdateDto. Result 204, 400, 404, 409. Storage Users update; Teams, TeamMembers, ProjectTasks checks. React caller TeamPage / UserForm and activation toggle.
- **Delete** DELETE /api/users/{id}. Roles A. Input —. Result 204, 404, 409. Storage Set Users.IsActive false; led Teams check. React caller —.
- **GetAll** (line 16). Order all accounts by name, project public fields and return an array.
- **Employees** (line 23). Read active Employee rows ordered by name.
- **Managers** (line 29). Read active Manager rows ordered by name.
- **TeamLeads** (line 35). Read active TeamLead rows ordered by name.
- **Create** (line 42). Validate name, password size, permitted role and email. Check duplicate email, hash secret, insert account and return UserDto.
- **Update** (line 71). Load account, validate name/role/password and block role or activation changes that conflict with leadership/team/task responsibilities. Apply fields and optional hash, then save.
- **Delete** (line 101). Load account, check Team Lead responsibilities, then set IsActive false and persist.

## Code walkthrough

### Dependencies and class state (lines 1–14)

Create validates role, normalized email and password policy, then hashes. Update protects existing teams and open work before changing roles. Delete sets IsActive false. Lookups emit UserDto projections.

~~~csharp
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.Text;
using backend.Api.Data;
using backend.Api.DTOs;
using backend.Api.Models;

namespace backend.Api.Controllers;

[ApiController, Route("api/[controller]"), Authorize]
public class UsersController(AppDbContext db) : ControllerBase
{
~~~


### GetAll (lines 15–21)

Order all accounts by name, project public fields and return an array.

~~~csharp
    [HttpGet, Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAll() =>
        Ok(await db.Users.OrderBy(u => u.FullName)
            .Select(u => new UserDto(u.Id, u.FullName, u.Email, u.Role, u.Designation, u.IsActive))
            .ToListAsync());

    // Managers use this list when adding employees to a project
~~~


### Employees (lines 22–27)

Read active Employee rows ordered by name.

~~~csharp
    [HttpGet("employees"), Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> Employees() =>
        Ok(await db.Users.Where(u => u.Role == UserRole.Employee && u.IsActive)
            .Select(u => new UserDto(u.Id, u.FullName, u.Email, u.Role, u.Designation, u.IsActive))
            .ToListAsync());
~~~


### Managers (lines 28–33)

Read active Manager rows ordered by name.

~~~csharp
    [HttpGet("managers"), Authorize(Roles = "Admin")]
    public async Task<IActionResult> Managers() =>
        Ok(await db.Users.Where(u => u.Role == UserRole.Manager && u.IsActive)
            .Select(u => new UserDto(u.Id, u.FullName, u.Email, u.Role, u.Designation, u.IsActive))
            .ToListAsync());
~~~


### TeamLeads (lines 34–40)

Read active TeamLead rows ordered by name.

~~~csharp
    [HttpGet("team-leads"), Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> TeamLeads() =>
        Ok(await db.Users.Where(u => u.Role == UserRole.TeamLead && u.IsActive)
            .OrderBy(u => u.FullName)
            .Select(u => new UserDto(u.Id, u.FullName, u.Email, u.Role, u.Designation, u.IsActive))
            .ToListAsync());
~~~


### Create (lines 41–69)

Validate name, password size, permitted role and email. Check duplicate email, hash secret, insert account and return UserDto.

~~~csharp
    [HttpPost, Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(UserCreateDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.FullName) || string.IsNullOrWhiteSpace(dto.Email))
            return BadRequest("Full name and email are required");
        if (string.IsNullOrWhiteSpace(dto.Password) || dto.Password.Length < 8 || Encoding.UTF8.GetByteCount(dto.Password) > 72)
            return BadRequest("Use at least 8 characters and at most 72 UTF-8 bytes for the password");
        if (dto.Role is not (UserRole.Manager or UserRole.Employee or UserRole.TeamLead))
            return BadRequest("New team members must be Employees, Managers, or Team Leads");

        var email = dto.Email.Trim();
        if (!new EmailAddressAttribute().IsValid(email))
            return BadRequest("Enter a valid email address");
        if (await db.Users.AnyAsync(u => u.Email == email))
            return Conflict("Email already exists");

        var user = new User
        {
            FullName = dto.FullName.Trim(),
            Email = email,
            Role = dto.Role,
            Designation = string.IsNullOrWhiteSpace(dto.Designation) ? null : dto.Designation.Trim(),
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password)
        };
        db.Users.Add(user);
        await db.SaveChangesAsync();
        return Ok(new UserDto(user.Id, user.FullName, user.Email, user.Role, user.Designation, user.IsActive));
    }
~~~


### Update (lines 70–99)

Load account, validate name/role/password and block role or activation changes that conflict with leadership/team/task responsibilities. Apply fields and optional hash, then save.

~~~csharp
    [HttpPut("{id}"), Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(int id, UserUpdateDto dto)
    {
        var user = await db.Users.FindAsync(id);
        if (user is null) return NotFound();
        if (string.IsNullOrWhiteSpace(dto.FullName)) return BadRequest("Full name is required");
        if (!Enum.IsDefined(dto.Role)) return BadRequest("Invalid user role");
        if (!string.IsNullOrEmpty(dto.NewPassword) && (string.IsNullOrWhiteSpace(dto.NewPassword) ||
                dto.NewPassword.Length < 8 || Encoding.UTF8.GetByteCount(dto.NewPassword) > 72))
            return BadRequest("Use at least 8 characters and at most 72 UTF-8 bytes for the password");
        if ((dto.Role != UserRole.TeamLead || !dto.IsActive) &&
            await db.Teams.AnyAsync(team => team.TeamLeadId == id))
            return Conflict("Reassign this Team Lead's teams before changing their role or deactivating the account");
        if (dto.Role != UserRole.Employee &&
            await db.TeamMembers.AnyAsync(member => member.UserId == id))
            return Conflict("Remove this employee from teams before changing their role");
        if (dto.Role != user.Role &&
            await db.ProjectTasks.AnyAsync(task => task.AssignedToId == id &&
                task.Status != WorkStatus.Completed))
            return Conflict("Finish this account's open tasks before changing its role");
        user.FullName = dto.FullName.Trim(); user.Role = dto.Role;
        user.Designation = string.IsNullOrWhiteSpace(dto.Designation) ? null : dto.Designation.Trim();
        user.IsActive = dto.IsActive;
        if (!string.IsNullOrWhiteSpace(dto.NewPassword))
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
        await db.SaveChangesAsync();
        return NoContent();
    }

    // Soft delete keeps project history intact
~~~


### Delete (lines 100–112)

Load account, check Team Lead responsibilities, then set IsActive false and persist.

~~~csharp
    [HttpDelete("{id}"), Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var user = await db.Users.FindAsync(id);
        if (user is null) return NotFound();
        if (await db.Teams.AnyAsync(team => team.TeamLeadId == id))
            return Conflict("Reassign this Team Lead's teams before deactivating the account");
        user.IsActive = false;
        await db.SaveChangesAsync();
        return NoContent();
    }
}
~~~


## Practical example

Creating a distinct active Employee returns a profile DTO. SQL stores the password hash.

## Viva practice

**Why soft-deactivate?** Existing work and audit relationships retain their account reference.

## Revision

Create validates role, normalized email and password policy, then hashes. Update protects existing teams and open work before changing roles. Delete sets IsActive false. Lookups emit UserDto projections.

[API reference](../../08_API_Reference.md) · [Business rules](../../12_Business_Logic.md)

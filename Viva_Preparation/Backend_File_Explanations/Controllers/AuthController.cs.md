# backend.Api/Controllers/AuthController.cs

[Open actual source](../../../backend.Api/Controllers/AuthController.cs) · [Study index](../../00_START_HERE.md)

## Purpose

Handle login, profile and authenticated password changes.

## Dependencies, types and declarations

Uses AppDbContext, JwtService, claim helper, EF, BCrypt and Encoding. Login checks email and active flag. Profile projects a UserDto. ChangePassword compares the original hash in the UPDATE predicate, then checks affected row count.

- Line 1. **using Microsoft.AspNetCore.Mvc;** supplies controller types and route/model-binding attributes.
- Line 2. **using Microsoft.AspNetCore.Authorization;** supplies identity and role attributes.
- Line 3. **using System.Text;** supplies UTF-8 encoding and byte count.
- Line 4. **using Microsoft.EntityFrameworkCore;** supplies LINQ query execution and EF model/provider operations.
- Line 5. **using backend.Api.Data;** supplies AppDbContext.
- Line 6. **using backend.Api.DTOs;** supplies HTTP data contracts.
- Line 7. **using backend.Api.Services;** supplies JWT creation.
- Line 8. **using backend.Api.Helpers;** supplies visibility, claims or staffing extensions.
- Line 10. **namespace backend.Api.Controllers;** supplies groups this file’s declarations.

## Connections and functions

- **Login** POST /api/auth/login. Roles Public. Input LoginDto. Result 200 LoginResult, 401. Storage Users read. React caller LoginScreen submit.
- **Profile** GET /api/auth/profile. Roles Any. Input —. Result 200 UserDto, 404. Storage Users read. React caller ProfilePage.
- **ChangePassword** PUT /api/auth/password. Roles Any. Input ChangePasswordDto. Result 204, 400, 409. Storage Users conditional update. React caller ProfilePage changePassword.
- **Login** (line 16). String email/password DTO → Users query → BCrypt.Verify → LoginResult. The route is public. A missing user, deactivation or wrong password results in 401.
- **Profile** (line 26). CancellationToken follows request cancellation. Query active account ID claim, project to UserDto and return 200 or 404.
- **ChangePassword** (line 36). Validate new password, verify current hash, reject reuse, compute replacement hash and perform a conditional SQL update. One updated row gives 204. Concurrent change gives 409.

## Code walkthrough

### Dependencies and class state (lines 1–14)

Uses AppDbContext, JwtService, claim helper, EF, BCrypt and Encoding. Login checks email and active flag. Profile projects a UserDto. ChangePassword compares the original hash in the UPDATE predicate, then checks affected row count.

~~~csharp
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Text;
using Microsoft.EntityFrameworkCore;
using backend.Api.Data;
using backend.Api.DTOs;
using backend.Api.Services;
using backend.Api.Helpers;

namespace backend.Api.Controllers;

[ApiController, Route("api/[controller]")]
public class AuthController(AppDbContext db, JwtService jwt) : ControllerBase
{
~~~


### Login (lines 15–24)

String email/password DTO → Users query → BCrypt.Verify → LoginResult. The route is public. A missing user, deactivation or wrong password results in 401.

~~~csharp
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        var user = await db.Users.FirstOrDefaultAsync(u => u.Email == dto.Email && u.IsActive);
        if (user is null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
            return Unauthorized("Invalid email or password");

        return Ok(new LoginResult(jwt.Create(user), user.Id, user.FullName, user.Email, user.Role.ToString()));
    }
~~~


### Profile (lines 25–34)

CancellationToken follows request cancellation. Query active account ID claim, project to UserDto and return 200 or 404.

~~~csharp
    [HttpGet("profile"), Authorize]
    public async Task<IActionResult> Profile(CancellationToken cancellationToken)
    {
        var id = User.UserId();
        var profile = await db.Users.Where(user => user.Id == id && user.IsActive)
            .Select(user => new UserDto(user.Id, user.FullName, user.Email, user.Role, user.Designation, user.IsActive))
            .SingleOrDefaultAsync(cancellationToken);
        return profile is null ? NotFound() : Ok(profile);
    }
~~~


### ChangePassword (lines 35–58)

Validate new password, verify current hash, reject reuse, compute replacement hash and perform a conditional SQL update. One updated row gives 204. Concurrent change gives 409.

~~~csharp
    [HttpPut("password"), Authorize]
    public async Task<IActionResult> ChangePassword(ChangePasswordDto dto, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(dto.NewPassword) || dto.NewPassword.Length < 8 ||
            Encoding.UTF8.GetByteCount(dto.NewPassword) > 72)
            return BadRequest("Use at least 8 characters and at most 72 UTF-8 bytes");

        var id = User.UserId();
        var account = db.Users.Where(user => user.Id == id && user.IsActive);
        var hash = await account.Select(user => user.PasswordHash).SingleOrDefaultAsync(cancellationToken);
        if (hash is null || string.IsNullOrEmpty(dto.CurrentPassword) ||
            !BCrypt.Net.BCrypt.Verify(dto.CurrentPassword, hash))
            return BadRequest("Current password is incorrect");
        if (dto.CurrentPassword == dto.NewPassword)
            return BadRequest("Choose a different password");

        var newHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
        var updated = await account
            .Where(user => EF.Functions.Collate(user.PasswordHash, "Latin1_General_100_BIN2") == hash)
            .ExecuteUpdateAsync(setters => setters.SetProperty(user => user.PasswordHash, newHash), cancellationToken);
        return updated == 1 ? NoContent() : Conflict("The account changed. Sign in again and retry.");
    }
}
~~~


## Practical example

Active demo credentials return profile fields and a token.

## Viva practice

**Why check the old hash again in the update?** A concurrent password change could happen after verification.

## Revision

Uses AppDbContext, JwtService, claim helper, EF, BCrypt and Encoding. Login checks email and active flag. Profile projects a UserDto. ChangePassword compares the original hash in the UPDATE predicate, then checks affected row count.

[API reference](../../08_API_Reference.md) · [Business rules](../../12_Business_Logic.md)

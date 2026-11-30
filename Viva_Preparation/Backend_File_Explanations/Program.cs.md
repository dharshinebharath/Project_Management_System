# backend.Api/Program.cs

[Open actual source](../../backend.Api/Program.cs) · [Study index](../00_START_HERE.md)

## Purpose

Compose the host, register the scoped database and token generator, migrate the database, bootstrap an administrator, and install the HTTP pipeline.

## Dependencies, types and declarations

An empty development key is randomly generated. A first launch on an empty database needs configured Admin bootstrap values. JwtBearer rechecks active role using a no-tracking query. Development maps OpenAPI, production adds HTTPS redirection.

- Line 1. **using backend.Api.Data;** supplies AppDbContext.
- Line 2. **using backend.Api.Models;** supplies entities and enums.
- Line 3. **using backend.Api.Services;** supplies JWT creation.
- Line 4. **using Microsoft.AspNetCore.Authentication.JwtBearer;** supplies JWT bearer scheme and events.
- Line 5. **using Microsoft.EntityFrameworkCore;** supplies LINQ query execution and EF model/provider operations.
- Line 6. **using Microsoft.IdentityModel.Tokens;** supplies token parameters and signing credentials.
- Line 7. **using System.Security.Claims;** supplies identity and role claim APIs.
- Line 8. **using System.Security.Cryptography;** supplies random signing key bytes in development.
- Line 9. **using System.Text;** supplies UTF-8 encoding and byte count.

## Connections and functions

An empty development key is randomly generated. A first launch on an empty database needs configured Admin bootstrap values. JwtBearer rechecks active role using a no-tracking query. Development maps OpenAPI, production adds HTTPS redirection.

## Code walkthrough

### Host and services (lines 1–27)

Create builder; validate or create development JWT key; register scoped token, controller and SQL services.

~~~csharp
using backend.Api.Data;
using backend.Api.Models;
using backend.Api.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

var jwtKey = builder.Configuration["Jwt:Key"];
if (string.IsNullOrWhiteSpace(jwtKey) && builder.Environment.IsDevelopment())
    jwtKey = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));
if (string.IsNullOrWhiteSpace(jwtKey) || Encoding.UTF8.GetByteCount(jwtKey) < 32)
    throw new InvalidOperationException("Configure Jwt:Key with a secret of at least 32 bytes.");
builder.Configuration["Jwt:Key"] = jwtKey;

builder.Services.AddScoped<JwtService>();
builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("Default")
    ));
~~~


### Bearer and CORS (lines 28–69)

Configure signature, lifetime, issuer and audience and recheck the active database account. Set allowed browser origins.

~~~csharp
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidateAudience = true,
            ValidAudience = builder.Configuration["Jwt:Audience"],
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            ValidateLifetime = true,
            RoleClaimType = ClaimTypes.Role,
            NameClaimType = ClaimTypes.Name
        };
        options.Events = new JwtBearerEvents
        {
            OnTokenValidated = async context =>
            {
                var principal = context.Principal;
                var userIdValue = principal?.FindFirstValue(ClaimTypes.NameIdentifier);
                var role = principal?.FindFirstValue(ClaimTypes.Role);
                if (!int.TryParse(userIdValue, out var userId) || string.IsNullOrEmpty(role))
                {
                    context.Fail("Invalid account claims.");
                    return;
                }

                var db = context.HttpContext.RequestServices.GetRequiredService<AppDbContext>();
                var accountRole = await db.Users.AsNoTracking()
                    .Where(user => user.Id == userId && user.IsActive)
                    .Select(user => user.Role.ToString())
                    .FirstOrDefaultAsync(context.HttpContext.RequestAborted);
                if (accountRole is null || accountRole != role)
                    context.Fail("Account is inactive or its role has changed.");
            }
        };
    });
builder.Services.AddAuthorization();

var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
~~~


### Database startup and middleware (lines 70–119)

Open a scope, migrate, bootstrap the initial Admin when needed, then map the environment-aware HTTP pipeline.

~~~csharp
    ?? ["http://localhost:5173"];
builder.Services.AddCors(options => options.AddPolicy("Frontend", policy =>
    policy.WithOrigins(allowedOrigins).AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();

await using (var scope = app.Services.CreateAsyncScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();

    if (!await db.Users.AnyAsync(user => user.Role == UserRole.Admin))
    {
        var adminEmail = builder.Configuration["BootstrapAdmin:Email"];
        var adminPassword = builder.Configuration["BootstrapAdmin:Password"];
        if (string.IsNullOrWhiteSpace(adminEmail) || string.IsNullOrWhiteSpace(adminPassword) || adminPassword.Length < 12)
        {
            throw new InvalidOperationException(
                "No administrator exists. Configure BootstrapAdmin:Email and BootstrapAdmin:Password " +
                "(at least 12 characters) to create the initial administrator.");
        }

        db.Users.Add(new User
        {
            FullName = "Admin",
            Email = adminEmail,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(adminPassword),
            Role = UserRole.Admin,
            Designation = "Administrator"
        });
        await db.SaveChangesAsync();
    }
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}
app.UseCors("Frontend");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
~~~


## Startup reading exercise

- Lines 11–18 build host configuration and check the signing key before the app is built. The conditional development fallback supplies cryptographically random bytes, converted to text for the existing settings lookup.
- Lines 20–26 add scoped services, MVC controllers, OpenAPI and SQL Server EF. A scope is a lifetime boundary. Read AddDbContext as the API's equivalent of wiring a JPA persistence service.
- Lines 28–63 configure the Bearer authentication handler. The validation event runs for a token that passed the handler's checks. RequestServices resolves AppDbContext from that request and RequestAborted is passed to the database operation.
- Lines 66–72 bind a string array of CORS origins and register the named policy. The fallback development origin is the Vite default.
- Lines 73–103 build the host and create a disposable startup scope. MigrateAsync can change schema when actually starting the server. The seed block inserts an Admin only if no Admin-role user exists. It hashes the bootstrap password before Add.
- Lines 105–118 set environment-specific endpoint/middleware behavior and start the HTTP host. If the database is unavailable during startup, migration can prevent the app from serving requests.

## Practical example

Follow the relevant stage of the [demo project walkthrough](../11_End_to_End_Workflows.md) and locate the linked block.

## Viva practice

**What fails before the server listens?** Missing required JWT configuration, migration failure or missing required first-Admin credentials can stop startup.

## Revision

An empty development key is randomly generated. A first launch on an empty database needs configured Admin bootstrap values. JwtBearer rechecks active role using a no-tracking query. Development maps OpenAPI, production adds HTTPS redirection.

[API reference](../08_API_Reference.md) · [Business rules](../12_Business_Logic.md)

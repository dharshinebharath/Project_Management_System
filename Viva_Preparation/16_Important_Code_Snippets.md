# Thirty important code snippets

Read the excerpt, predict its output, then answer the question aloud. Some snippets are blocks from inside a method. The source line range locates the surrounding class and local variables.

## 1. Startup and service registration

[backend.Api/Program.cs](../backend.Api/Program.cs), lines 13–26

~~~csharp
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

The API gets a usable JWT key and registers scoped services and SQL Server. Without AddDbContext, controller dependency resolution fails.

**Examiner** Where does the API learn which database to use?

**Model answer** The Default connection string passes into UseSqlServer.

## 2. JWT middleware settings

[backend.Api/Program.cs](../backend.Api/Program.cs), lines 28–43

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
~~~

The handler validates issuer, audience, signature and expiration. Removing lifetime validation removes the intended expiration check.

**Examiner** Why configure a role claim type?

**Model answer** The authorization system needs to map a claim to the principal's roles.

## 3. Validate the current account

[backend.Api/Program.cs](../backend.Api/Program.cs), lines 46–63

~~~csharp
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
~~~

After token checks, SQL verifies the user is active and has the signed role. Removing this leaves deactivation and role changes invisible to existing tokens until expiry.

**Examiner** Does a token alone guarantee continued access?

**Model answer** The current account is also checked.

## 4. Startup migration and bootstrap

[backend.Api/Program.cs](../backend.Api/Program.cs), lines 70–115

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
~~~

MigrateAsync brings schema forward before serving. The conditional seed supplies the first Admin. Without the seed a fresh database cannot begin Admin-driven setup.

**Examiner** Why make a scope?

**Model answer** AppDbContext has scoped lifetime.

## 5. Verify credentials

[backend.Api/Controllers/AuthController.cs](../backend.Api/Controllers/AuthController.cs), lines 15–23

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

An active user query and BCrypt verification produce either 401 or a LoginResult. Removing the BCrypt check would remove password verification.

**Examiner** What is the successful response?

**Model answer** A signed token and the user's public session fields.

## 6. Build token claims

[backend.Api/Services/JwtService.cs](../backend.Api/Services/JwtService.cs), lines 16–27

~~~csharp

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, u.Id.ToString()),
            new Claim(ClaimTypes.Name, u.FullName),
            new Claim(ClaimTypes.Email, u.Email),
            new Claim(ClaimTypes.Role, u.Role.ToString())
        };
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
        var token = new JwtSecurityToken(cfg["Jwt:Issuer"], cfg["Jwt:Audience"], claims,
            expires: DateTime.UtcNow.AddHours(8),
            signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));
~~~

Identity and role claims are signed and serialized with an eight-hour expiry. Removing the role claim stops role authorization from seeing a role.

**Examiner** Is the password included?

**Model answer** No. Claims carry identity, email and role.

## 7. Concurrent password updates

[backend.Api/Controllers/AuthController.cs](../backend.Api/Controllers/AuthController.cs), lines 49–55

~~~csharp
            return BadRequest("Choose a different password");

        var newHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
        var updated = await account
            .Where(user => EF.Functions.Collate(user.PasswordHash, "Latin1_General_100_BIN2") == hash)
            .ExecuteUpdateAsync(setters => setters.SetProperty(user => user.PasswordHash, newHash), cancellationToken);
        return updated == 1 ? NoContent() : Conflict("The account changed. Sign in again and retry.");
~~~

Conditionally update the old hash using binary collation. One row gives 204. A concurrent hash change produces conflict. Removing the old-hash predicate permits overwriting newer password changes.

**Examiner** Why compare exactly?

**Model answer** Cryptographic hash strings must be matched precisely.

## 8. Scope project visibility

[backend.Api/Helpers/UserExtensions.cs](../backend.Api/Helpers/UserExtensions.cs), lines 12–34

~~~csharp
    public static IQueryable<Project> VisibleTo(this IQueryable<Project> q, ClaimsPrincipal u)
    {
        var id = u.UserId();
        if (u.IsInRole("Admin")) return q;
        q = q.Where(p => p.Status == ProjectStatus.Active || p.Status == ProjectStatus.Completed);
        if (u.IsInRole("Manager")) return q.Where(p => p.ManagerId == id);
        if (u.IsInRole("TeamLead"))
            return OneActiveProject(q.Where(p => p.Teams.Any(t => t.TeamLeadId == id)));
        if (u.IsInRole("Employee"))
            return OneActiveProject(q.Where(p => p.Members.Any(m => m.UserId == id) ||
                p.Teams.Any(t => t.Members.Any(m => m.UserId == id))));
        return q.Where(_ => false);
    }

    private static IQueryable<Project> OneActiveProject(IQueryable<Project> assignments)
    {
        // Keep legacy assignments and show the most recently started active project.
        var currentProject = assignments.Where(project => project.Status == ProjectStatus.Active)
            .OrderByDescending(project => project.StartDate).ThenByDescending(project => project.Id)
            .Select(project => project.Id).Take(1);
        return assignments.Where(project => project.Status == ProjectStatus.Completed ||
            currentProject.Contains(project.Id));
    }
~~~

Admin sees all. Other roles see allowed status and ownership or member links. Current active selection is deterministic. Removing visibility permits unrelated rows into the query.

**Examiner** Why order by ID after start date?

**Model answer** It breaks ties predictably.

## 9. Scope project files

[backend.Api/Helpers/UserExtensions.cs](../backend.Api/Helpers/UserExtensions.cs), lines 36–46

~~~csharp
    public static IQueryable<ProjectFile> VisibleTo(this IQueryable<ProjectFile> files, ClaimsPrincipal user)
    {
        var id = user.UserId();
        if (user.IsInRole(nameof(UserRole.TeamLead)))
            return files.Where(file => (file.Team == null || file.Team.TeamLeadId == id) &&
                (file.Task == null || file.Task.Team != null && file.Task.Team.TeamLeadId == id));
        if (user.IsInRole(nameof(UserRole.Employee)))
            return files.Where(file => file.TeamId == null &&
                (file.Task == null || file.Task.AssignedToId == id));
        return files;
    }
~~~

Applies team and task restrictions after the controller checks project visibility. Removing it widens lead/employee file access.

**Examiner** Why is it used twice, in list and download?

**Model answer** Both discovery and content access need scope checks.

## 10. Staffing transaction lock

[backend.Api/Helpers/ProjectStaffing.cs](../backend.Api/Helpers/ProjectStaffing.cs), lines 12–30

~~~csharp
    public static async Task<IDbContextTransaction> BeginUpdateAsync(this AppDbContext db)
    {
        var transaction = await db.Database.BeginTransactionAsync();
        try
        {
            await db.Database.ExecuteSqlRawAsync("""
                DECLARE @result int;
                EXEC @result = sys.sp_getapplock
                    @Resource = N'Novac.ProjectStaffing', @LockMode = 'Exclusive',
                    @LockOwner = 'Transaction', @LockTimeout = 10000;
                IF @result < 0 THROW 50001, 'Could not lock project staffing.', 1;
                """);
            return transaction;
        }
        catch
        {
            await transaction.DisposeAsync();
            throw;
        }
~~~

Return the transaction after acquiring the SQL application lock. It coordinates checks and writes. Removing it allows staffing races between relevant operations.

**Examiner** What releases the transaction-owned lock?

**Model answer** Transaction completion or disposal.

## 11. Check other assignments

[backend.Api/Helpers/ProjectStaffing.cs](../backend.Api/Helpers/ProjectStaffing.cs), lines 33–47

~~~csharp
    public static IQueryable<int> EmployeesInOtherActiveProjects(this AppDbContext db, int projectId) =>
        db.ProjectMembers.Where(member => member.ProjectId != projectId &&
            member.Project.Status == ProjectStatus.Active).Select(member => member.UserId)
        .Union(db.TeamMembers.Where(member => member.Team.ProjectId != projectId &&
            member.Team.Project.Status == ProjectStatus.Active).Select(member => member.UserId));

    public static Task<bool> EmployeesHaveOtherActiveProject(this AppDbContext db, int projectId, int[] ids) =>
        db.EmployeesInOtherActiveProjects(projectId).AnyAsync(id => ids.Contains(id));

    public static IQueryable<int> LeadsInOtherActiveProjects(this AppDbContext db, int projectId) =>
        db.Teams.Where(team => team.ProjectId != projectId &&
            team.Project.Status == ProjectStatus.Active).Select(team => team.TeamLeadId);

    public static Task<bool> LeadsHaveOtherActiveProject(this AppDbContext db, int projectId, int[] ids) =>
        db.LeadsInOtherActiveProjects(projectId).AnyAsync(id => ids.Contains(id));
~~~

Combine membership sources for employees and query team ownership for leads. Removing the team-member branch can miss a legacy team-only assignment.

**Examiner** Why exclude projectId?

**Model answer** The same project can contain multiple teams.

## 12. Keys and cascading

[backend.Api/Data/AppDbContext.cs](../backend.Api/Data/AppDbContext.cs), lines 19–28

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
~~~

Unique email and composite team roster key are mapped here. Changing the model needs a migration to change existing SQL.

**Examiner** Which key identifies one team membership?

**Model answer** TeamId plus UserId.

## 13. Create a member

[backend.Api/Controllers/UsersController.cs](../backend.Api/Controllers/UsersController.cs), lines 42–67

~~~csharp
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
~~~

Validate identity, password and role, hash the password and save. Output includes profile fields. Removing checks could turn input errors into bad records or DB errors.

**Examiner** Why return UserDto?

**Model answer** It avoids exposing PasswordHash.

## 14. Role-sensitive progress

[backend.Api/Controllers/ProjectsController.cs](../backend.Api/Controllers/ProjectsController.cs), lines 18–36

~~~csharp
    public async Task<IActionResult> GetAll([FromQuery] ProjectStatus? status)
    {
        var q = db.Projects.VisibleTo(User);
        if (status.HasValue) q = q.Where(p => p.Status == status);
        var userId = User.UserId();
        var isTeamLead = User.IsInRole(nameof(UserRole.TeamLead));
        var isEmployee = User.IsInRole(nameof(UserRole.Employee));

        var list = await q.OrderByDescending(p => p.StartDate).Select(p => new ProjectListDto(
            p.Id, p.Name, p.Status, p.StartDate, p.EndDate, p.Manager.FullName,
            isTeamLead
                ? p.Teams.Where(team => team.TeamLeadId == userId)
                    .SelectMany(team => team.Members).Select(member => member.UserId).Distinct().Count()
                : p.Members.Count,
            (int)(p.Tasks.Where(task => (!isTeamLead || task.Team != null && task.Team.TeamLeadId == userId) &&
                    (!isEmployee || task.AssignedToId == userId))
                .Average(task => task.Status == WorkStatus.Completed ? (double?)100 : 0) ?? 0)
        )).ToListAsync();
        return Ok(list);
~~~

Project a summary with scoped task progress. Progress 33 means one of three visible tasks completed. Removing task filters changes the results shown to roles.

**Examiner** What if a project has no matching tasks?

**Model answer** Average is null and the code yields 0.

## 15. Project reactivation

[backend.Api/Controllers/ProjectsController.cs](../backend.Api/Controllers/ProjectsController.cs), lines 98–124

~~~csharp
    public async Task<IActionResult> Update(int id, ProjectSaveDto dto)
    {
        if (!Enum.IsDefined(dto.Status)) return BadRequest("Invalid project status");
        await using var transaction = await db.BeginUpdateAsync();
        var p = await db.Projects.FindAsync(id);
        if (p is null) return NotFound();
        if (!await db.Users.AnyAsync(u => u.Id == dto.ManagerId &&
            u.Role == UserRole.Manager && u.IsActive))
            return BadRequest("Selected user is not an active manager");
        if (p.Status != ProjectStatus.Active && dto.Status == ProjectStatus.Active)
        {
            var employees = await db.ProjectMembers.Where(member => member.ProjectId == id)
                .Select(member => member.UserId)
                .Union(db.TeamMembers.Where(member => member.Team.ProjectId == id).Select(member => member.UserId))
                .ToArrayAsync();
            var leads = await db.Teams.Where(team => team.ProjectId == id)
                .Select(team => team.TeamLeadId).Distinct().ToArrayAsync();
            if (await db.EmployeesHaveOtherActiveProject(id, employees) ||
                await db.LeadsHaveOtherActiveProject(id, leads))
                return Conflict("An employee or Team Lead already belongs to another active project");
        }
        if (p.Status != dto.Status) Log(id, $"Status changed: {p.Status} → {dto.Status}");
        p.Name = dto.Name; p.Description = dto.Description; p.StartDate = dto.StartDate;
        p.EndDate = dto.EndDate; p.Status = dto.Status; p.ManagerId = dto.ManagerId;
        await db.SaveChangesAsync();
        await transaction.CommitAsync();
        return NoContent();
~~~

Acquire staffing lock, check conflicting active assignments, log status and save. Without conflict checks reactivation could violate the roster rule.

**Examiner** Does 100% progress call this action?

**Model answer** No. Admin explicitly edits the status.

## 16. Bulk allocation

[backend.Api/Controllers/ProjectsController.cs](../backend.Api/Controllers/ProjectsController.cs), lines 159–193

~~~csharp
    public async Task<IActionResult> AddMembers(int id, AddMembersDto dto)
    {
        if (dto.UserIds is null || dto.UserIds.Length == 0)
            return BadRequest("Select at least one employee");
        await using var transaction = await db.BeginUpdateAsync();
        if (!await db.Projects.VisibleTo(User).AnyAsync(p => p.Id == id && p.Status == ProjectStatus.Active))
            return NotFound();

        var userIds = dto.UserIds.Distinct().ToArray();
        var employees = await db.Users
            .Where(u => userIds.Contains(u.Id) && u.Role == UserRole.Employee && u.IsActive)
            .ToListAsync();
        if (employees.Count != userIds.Length)
            return BadRequest("All selected users must be active employees");

        var existingIds = await db.ProjectMembers
            .Where(m => m.ProjectId == id && userIds.Contains(m.UserId))
            .Select(m => m.UserId)
            .ToListAsync();
        var existing = existingIds.ToHashSet();
        var newMembers = employees.Where(employee => !existing.Contains(employee.Id)).ToList();
        if (newMembers.Count == 0)
            return Conflict("All selected employees are already in this project");
        if (await db.EmployeesHaveOtherActiveProject(id, newMembers.Select(employee => employee.Id).ToArray()))
            return Conflict("A selected employee already belongs to another active project");

        db.ProjectMembers.AddRange(newMembers.Select(employee =>
            new ProjectMember { ProjectId = id, UserId = employee.Id }));
        foreach (var employee in newMembers)
            Log(id, $"{employee.FullName} added to the project");

        await db.SaveChangesAsync();
        await transaction.CommitAsync();
        return Ok(new { addedCount = newMembers.Count });
    }
~~~

Deduplicate IDs, check project and choices, insert only new employees and return addedCount. Removing existing-member filtering can duplicate links.

**Examiner** Why skip existing IDs?

**Model answer** They already represent the requested project memberships.

## 17. Create team and roster

[backend.Api/Controllers/TeamsController.cs](../backend.Api/Controllers/TeamsController.cs), lines 80–115

~~~csharp
        if (!await db.Projects.VisibleTo(User).AnyAsync(project => project.Id == projectId &&
                project.Status == ProjectStatus.Active))
            return NotFound();
        if (string.IsNullOrWhiteSpace(dto.Name) || dto.Name.Trim().Length > 120)
            return BadRequest("Team name must be between 1 and 120 characters");
        if (!await IsActiveTeamLead(dto.TeamLeadId))
            return BadRequest("Select an active Team Lead");
        if (await db.Teams.AnyAsync(team =>
                team.ProjectId == projectId && team.Name == dto.Name.Trim()))
            return Conflict("A team with this name already exists in the project");

        var employeeIds = dto.EmployeeIds.Distinct().ToArray();
        if (!await AreActiveEmployees(employeeIds))
            return BadRequest("All team members must be active employees");
        if (await db.LeadsHaveOtherActiveProject(projectId, [dto.TeamLeadId]) ||
            await db.EmployeesHaveOtherActiveProject(projectId, employeeIds))
            return Conflict("The Team Lead or a selected employee already belongs to another active project");
        await AddProjectMembers(projectId, employeeIds);

        var team = new Team
        {
            ProjectId = projectId,
            Name = dto.Name.Trim(),
            TeamLeadId = dto.TeamLeadId,
            Members = employeeIds.Select(userId => new TeamMember { UserId = userId }).ToList()
        };
        db.Teams.Add(team);
        db.History.Add(new ProjectHistory
        {
            ProjectId = projectId,
            Team = team,
            PerformedById = User.UserId(),
            Action = $"Team '{team.Name}' created"
        });
        await SaveTeam(team, resources, transaction);
        return CreatedAtAction(nameof(GetAll), new { projectId }, new { team.Id });
~~~

Check active Manager scope, unique name, current Lead and staffing, then create memberships and history. Without AddProjectMembers a team allocation can omit project roster rows.

**Examiner** Can a Lead already assigned elsewhere join an active project?

**Model answer** The conflict check guards other active projects.

## 18. Team roster edit and open work

[backend.Api/Controllers/TeamsController.cs](../backend.Api/Controllers/TeamsController.cs), lines 148–183

~~~csharp
        var addedIds = employeeIds.Where(id => !existingIds.Contains(id)).ToArray();
        if (!await AreActiveEmployees(addedIds))
            return BadRequest("New team members must be active employees");
        if ((team.TeamLeadId != dto.TeamLeadId &&
                await db.LeadsHaveOtherActiveProject(projectId, [dto.TeamLeadId])) ||
            await db.EmployeesHaveOtherActiveProject(projectId, addedIds))
            return Conflict("The Team Lead or a selected employee already belongs to another active project");

        var requested = employeeIds.ToHashSet();
        var removedIds = team.Members.Where(member => !requested.Contains(member.UserId))
            .Select(member => member.UserId).ToArray();
        if (removedIds.Length > 0 && await db.ProjectTasks.AnyAsync(task =>
                task.TeamId == teamId && removedIds.Contains(task.AssignedToId ?? 0) &&
                task.Status != WorkStatus.Completed))
            return Conflict("Finish the removed employees' open team tasks before saving this team");
        if (team.TeamLeadId != dto.TeamLeadId && await db.ProjectTasks.AnyAsync(task =>
                task.TeamId == teamId && task.AssignedToId == team.TeamLeadId &&
                task.Status != WorkStatus.Completed))
            return Conflict("Finish the current Team Lead's open team tasks before changing the lead");

        await AddProjectMembers(projectId, addedIds);
        db.TeamMembers.RemoveRange(team.Members.Where(member => !requested.Contains(member.UserId)));
        foreach (var employeeId in addedIds)
            team.Members.Add(new TeamMember { TeamId = teamId, UserId = employeeId });

        team.Name = dto.Name.Trim();
        team.TeamLeadId = dto.TeamLeadId;
        db.History.Add(new ProjectHistory
        {
            ProjectId = projectId,
            TeamId = team.Id,
            PerformedById = User.UserId(),
            Action = $"Team '{team.Name}' updated"
        });
        await SaveTeam(team, resources, transaction);
        return NoContent();
~~~

Compute added and removed IDs, guard unfinished work, apply roster changes and save. Removing the guards can strand active tasks under a changed team.

**Examiner** Which removed employees are checked?

**Model answer** Users removed in the new selection with open work in that team.

## 19. Files and team-save coordination

[backend.Api/Controllers/TeamsController.cs](../backend.Api/Controllers/TeamsController.cs), lines 190–226

~~~csharp
    private async Task SaveTeam(Team team, List<IFormFile> resources, IDbContextTransaction transaction)
    {
        var storedPaths = new List<string>();
        try
        {
            if (resources.Count > 0)
            {
                var folder = Path.Combine(env.ContentRootPath, "Uploads");
                Directory.CreateDirectory(folder);
                foreach (var file in resources)
                {
                    var storedName = Guid.NewGuid().ToString();
                    var path = Path.Combine(folder, storedName);
                    await using var stream = new FileStream(path, FileMode.CreateNew, FileAccess.Write);
                    storedPaths.Add(path);
                    await file.CopyToAsync(stream, HttpContext.RequestAborted);
                    team.Resources.Add(new ProjectFile
                    {
                        ProjectId = team.ProjectId,
                        FileName = Path.GetFileName(file.FileName),
                        StoredName = storedName,
                        ContentType = string.IsNullOrWhiteSpace(file.ContentType) ? "application/octet-stream" : file.ContentType,
                        Size = file.Length,
                        UploadedById = User.UserId()
                    });
                }
            }
            await db.SaveChangesAsync();
            await transaction.CommitAsync();
        }
        catch
        {
            foreach (var path in storedPaths)
                System.IO.File.Delete(path);
            throw;
        }
    }
~~~

Write resources, save metadata and commit, then clean staged paths on error. Without cleanup an error can leave orphan disk files.

**Examiner** Does the SQL transaction manage the filesystem?

**Model answer** No. The app handles cleanup.

## 20. Validate task creation

[backend.Api/Controllers/TasksController.cs](../backend.Api/Controllers/TasksController.cs), lines 31–54

~~~csharp
    [HttpPost, Authorize(Roles = "TeamLead")]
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
        if (!dto.AssignedToId.HasValue) return BadRequest("Select a task assignee");
        var leadId = User.UserId();
        var assigneeId = dto.AssignedToId.Value;
        var teams = db.Teams.Where(team => team.ProjectId == projectId && team.TeamLeadId == leadId);
        if (dto.TeamId.HasValue) teams = teams.Where(team => team.Id == dto.TeamId);
        if (assigneeId != leadId)
            teams = teams.Where(team => team.Members.Any(member => member.UserId == assigneeId &&
                member.User.Role == UserRole.Employee && member.User.IsActive));
        var teamId = await teams.OrderBy(team => team.Id).Select(team => (int?)team.Id).FirstOrDefaultAsync();
        if (teamId is null)
            return BadRequest("Select yourself or an active employee on one of your teams");

~~~

Find a led team with eligible assignee, after deadline, title and priority checks. Excluding the led-team check would permit invalid assignments.

**Examiner** Why use a nullable ID for the query?

**Model answer** Null represents a lookup that found no team.

## 21. Write new work and history

[backend.Api/Controllers/TasksController.cs](../backend.Api/Controllers/TasksController.cs), lines 56–77

~~~csharp
        {
            ProjectId = projectId,
            Title = dto.Title.Trim(),
            Description = string.IsNullOrWhiteSpace(dto.Description) ? null : dto.Description.Trim(),
            AssignedToId = dto.AssignedToId,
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
~~~

Stage Todo task and project history, save and commit. The response returns 201 with ID. A missing SaveChangesAsync leaves changes unpersisted.

**Examiner** What chooses the initial status?

**Model answer** ProjectTask's Todo initializer.

## 22. Status rules

[backend.Api/Controllers/TasksController.cs](../backend.Api/Controllers/TasksController.cs), lines 80–109

~~~csharp
    [HttpPut("{taskId}/status"), Authorize(Roles = "Manager,TeamLead,Employee")]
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
~~~

Check active scope and role constraints for start and submit. Removing assignee check would allow eligible-role callers to act on the wrong task.

**Examiner** Which state precedes InReview for a normal assignee?

**Model answer** InProgress.

## 23. Review work

[backend.Api/Controllers/TasksController.cs](../backend.Api/Controllers/TasksController.cs), lines 129–159

~~~csharp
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
~~~

Verify role/team/assignee and require InReview, then persist Completed or InProgress. Removing the current-state check would let reviewers decide work prematurely.

**Examiner** Who reviews a lead's own task?

**Model answer** The project's Manager.

## 24. Staffing request decision

[backend.Api/Controllers/RequestsController.cs](../backend.Api/Controllers/RequestsController.cs), lines 51–83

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
~~~

An Admin decides a pending request. Successful approval adds a project link under the staffing lock. Removing the pending check permits reprocessing a decision.

**Examiner** Does it add a TeamMember?

**Model answer** No. It adds a ProjectMember.

## 25. Project dashboard aggregation

[backend.Api/Controllers/DashboardController.cs](../backend.Api/Controllers/DashboardController.cs), lines 77–106

~~~csharp
    [HttpGet("project/{id}")]
    public async Task<IActionResult> Project(int id)
    {
        if (!await db.Projects.VisibleTo(User).AnyAsync(p => p.Id == id)) return NotFound();

        var projectTasks = db.ProjectTasks.Where(t => t.ProjectId == id);
        if (User.IsInRole(nameof(UserRole.TeamLead)))
            projectTasks = projectTasks.Where(task =>
                task.Team != null && task.Team.TeamLeadId == User.UserId());
        else if (User.IsInRole(nameof(UserRole.Employee)))
            projectTasks = projectTasks.Where(task => task.AssignedToId == User.UserId());
        var groups = await projectTasks
            .GroupBy(t => t.Status).Select(g => new { g.Key, Count = g.Count() }).ToListAsync();

        var tasks = Enum.GetValues<WorkStatus>()
            .Select(s => new ChartItem(s.ToString(), groups.FirstOrDefault(g => g.Key == s)?.Count ?? 0)).ToList();

        var total = tasks.Sum(t => t.Value);
        var done = tasks.First(t => t.Label == nameof(WorkStatus.Completed)).Value;

        return Ok(new
        {
            tasksByStatus = tasks,
            progress = total == 0 ? 0 : done * 100 / total,
            memberCount = User.IsInRole(nameof(UserRole.TeamLead))
                ? await db.TeamMembers.CountAsync(member =>
                    member.Team.ProjectId == id && member.Team.TeamLeadId == User.UserId())
                : await db.ProjectMembers.CountAsync(m => m.ProjectId == id),
            fileCount = await db.Files.VisibleTo(User).CountAsync(f => f.ProjectId == id)
        });
~~~

Group scoped work statuses and calculate integer progress and counts. Removing scoped predicates changes role totals.

**Examiner** What is the zero-task result?

**Model answer** Progress 0.

## 26. HTTP wrapper

[frontend/src/api.js](../frontend/src/api.js), lines 1–30

~~~javascript
const API_URL = import.meta.env.VITE_API_URL || '/api'

export async function api(path, { token, ...options } = {}) {
  const headers = new Headers(options.headers)
  if (token) headers.set('Authorization', `Bearer ${token}`)

  if (options.body instanceof FormData) {
    // Let the browser set the multipart boundary.
  } else if (options.body && !headers.has('Content-Type')) {
    headers.set('Content-Type', 'application/json')
  }

  let response
  try {
    response = await fetch(`${API_URL}${path}`, { ...options, headers })
  } catch (error) {
    if (error instanceof TypeError) {
      throw new Error(`Cannot reach the Novac API. Start the backend and try again. (${error.message})`, { cause: error })
    }
    throw error
  }
  if (!response.ok) {
    const message = (await response.text()) || `Request failed (${response.status})`
    throw new Error(message)
  }
  if (response.status === 204) return null

  const contentType = response.headers.get('content-type') || ''
  return contentType.includes('application/json') ? response.json() : response.text()
}
~~~

Add bearer header, content-type handling, network exceptions and response parsing. Forcing JSON Content-Type on FormData breaks multipart binding.

**Examiner** What is returned for 204?

**Model answer** null.

## 27. Restore the session

[frontend/src/App.jsx](../frontend/src/App.jsx), lines 35–47

~~~jsx
function readSession() {
  try {
    const stored = localStorage.getItem(SESSION_KEY) || localStorage.getItem(PREVIOUS_SESSION_KEY)
    if (!stored) return null
    localStorage.setItem(SESSION_KEY, stored)
    localStorage.removeItem(PREVIOUS_SESSION_KEY)
    return JSON.parse(stored)
  } catch {
    localStorage.removeItem(SESSION_KEY)
    localStorage.removeItem(PREVIOUS_SESSION_KEY)
    return null
  }
}
~~~

Parse stored state and migrate the previous key. A bad value is discarded. Removing the initializer leaves the user needing to sign in after page load.

**Examiner** Where does the security enforcement happen?

**Model answer** The API validates bearer tokens on requests.

## 28. Load selected project

[frontend/src/App.jsx](../frontend/src/App.jsx), lines 154–175

~~~jsx

  useEffect(() => {
    if (!session?.token || !selectedProjectId) return
    let active = true
    const projectPath = `/projects/${selectedProjectId}`
    Promise.all([
      api(projectPath, { token: session.token }),
      role === 'Admin' ? [] : api(`${projectPath}/tasks`, { token: session.token }),
      api(`/dashboard/project/${selectedProjectId}`, { token: session.token }),
      role === 'Admin' ? [] : api(`${projectPath}/teams`, { token: session.token }),
      canStaffProject ? api(`${projectPath}/teams/available-people`, { token: session.token }) : [],
    ]).then(([detail, taskRows, stats, teams, staff]) => {
      if (!active) return
      setProjectData(detail)
      setTasks(taskRows)
      setProjectStats(stats)
      setProjectTeams(teams)
      setAvailableStaff(staff)
      setProjectLoadedId(selectedProjectId)
    }).catch((requestError) => {
      if (active) setError(requestError.message)
    })
~~~

Parallel reads populate project detail, tasks, stats, teams and eligible staff. Removing cleanup can let an obsolete view overwrite newer state.

**Examiner** Why use selectedProjectId as a dependency?

**Model answer** Choosing another project must load its data.

## 29. Coordinate UI mutations

[frontend/src/App.jsx](../frontend/src/App.jsx), lines 236–253

~~~jsx
  async function perform(action, successMessage) {
    setBusy(true)
    setError('')
    setActionError('')
    setNotice('')
    try {
      await action()
      setNotice(successMessage)
      setModal('')
      setReload((value) => value + 1)
      return true
    } catch (requestError) {
      setActionError(requestError.message)
      return false
    } finally {
      setBusy(false)
    }
  }
~~~

perform handles busy/error state, closes modal and increments reload on success. Removing reload leaves old data until another fetch trigger.

**Examiner** Why does it return a boolean?

**Model answer** Some callers close or refresh local state only when the action succeeded.

## 30. Task modal permissions and file list

[frontend/src/App.jsx](../frontend/src/App.jsx), lines 940–953

~~~jsx
  const isManager = role === 'Manager'
  const isTeamLead = role === 'TeamLead'
  const isEmployee = role === 'Employee' && task.assignedToId === id
  const isAssignedLead = isTeamLead && task.assignedToId === id
  const canWork = activeProject && (isEmployee || isAssignedLead)
  const canReview = activeProject && (isManager || (isTeamLead && !isAssignedLead)) && task.status === 4

  useEffect(() => {
    let active = true
    api(`/projects/${projectId}/files?taskId=${task.id}`, { token })
      .then((rows) => { if (active) { setFiles(rows); setFilesError('') } })
      .catch((requestError) => { if (active) setFilesError(requestError.message) })
    return () => { active = false }
  }, [projectId, setFilesError, task.id, token])
~~~

Compute action visibility from role/state and fetch associated files. Removing UI checks affects presentation, while server checks remain necessary.

**Examiner** Does hiding the Approve button alone prevent unauthorized review?

**Model answer** The API must enforce role and resource authorization.

[Revision notes](18_Quick_Revision_Notes.md)

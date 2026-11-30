# API reference

Use the backend URL from [launch settings](../backend.Api/Properties/launchSettings.json). The local Vite proxy targets `http://localhost:5025`. The paths below are relative to `/api`, except `/WeatherForecast`. IDs in braces are integer path parameters. **Any** means a valid authenticated identity. **A** Admin, **M** Manager, **L** TeamLead, **E** Employee. Protected endpoints may also return 401 for failed authentication or 403 for role denial. Framework-level binding can return 400 and content-type dispatch can return 415. Multipart transport may return 413. Explicit action responses are listed below. A dash in the React column means no direct caller was found.

| Controller / action | Verb | Path | Roles | Query/body | Result and explicit codes | Data | React caller |
|---|---|---|---|---|---|---|---|
| [Auth.Login](Backend_File_Explanations/Controllers/AuthController.cs.md) | POST | /auth/login | Public | LoginDto | 200 LoginResult, 401 | Users read | LoginScreen submit |
| [Auth.Profile](Backend_File_Explanations/Controllers/AuthController.cs.md) | GET | /auth/profile | Any | — | 200 UserDto, 404 | Users read | ProfilePage |
| [Auth.ChangePassword](Backend_File_Explanations/Controllers/AuthController.cs.md) | PUT | /auth/password | Any | ChangePasswordDto | 204, 400, 409 | Users conditional update | ProfilePage changePassword |
| [Users.GetAll](Backend_File_Explanations/Controllers/UsersController.cs.md) | GET | /users | A | — | 200 UserDto[] | Users read | App workspace / TeamPage |
| [Users.Employees](Backend_File_Explanations/Controllers/UsersController.cs.md) | GET | /users/employees | A,M | — | 200 UserDto[] | Active Employees read | — |
| [Users.Managers](Backend_File_Explanations/Controllers/UsersController.cs.md) | GET | /users/managers | A | — | 200 UserDto[] | Active Managers read | App workspace / ProjectForm |
| [Users.TeamLeads](Backend_File_Explanations/Controllers/UsersController.cs.md) | GET | /users/team-leads | A,M | — | 200 UserDto[] | Active Team Leads read | — |
| [Users.Create](Backend_File_Explanations/Controllers/UsersController.cs.md) | POST | /users | A | UserCreateDto | 200 UserDto, 400, 409 | Users insert | TeamPage / UserForm |
| [Users.Update](Backend_File_Explanations/Controllers/UsersController.cs.md) | PUT | /users/{id} | A | UserUpdateDto | 204, 400, 404, 409 | Users update; Teams, TeamMembers, ProjectTasks checks | TeamPage / UserForm and activation toggle |
| [Users.Delete](Backend_File_Explanations/Controllers/UsersController.cs.md) | DELETE | /users/{id} | A | — | 204, 404, 409 | Set Users.IsActive false; led Teams check | — |
| [Projects.GetAll](Backend_File_Explanations/Controllers/ProjectsController.cs.md) | GET | /projects | Any | ?status (optional) | 200 ProjectListDto[] | Projects, Users, memberships, ProjectTasks read | App workspace / ProjectsPage |
| [Projects.Get](Backend_File_Explanations/Controllers/ProjectsController.cs.md) | GET | /projects/{id} | Any | — | 200 ProjectDetailDto, 404 | Projects, Users, memberships read | App / ProjectView |
| [Projects.History](Backend_File_Explanations/Controllers/ProjectsController.cs.md) | GET | /projects/{id}/history | A,M,L,E | — | 200 HistoryDto[], 404 | Projects and History read, scoped to relevant teams for lead | App history / ProjectView |
| [Projects.Create](Backend_File_Explanations/Controllers/ProjectsController.cs.md) | POST | /projects | A | ProjectSaveDto | 200 {id}, 400 | Manager check; insert Projects and History | ProjectsPage / ProjectForm |
| [Projects.Update](Backend_File_Explanations/Controllers/ProjectsController.cs.md) | PUT | /projects/{id} | A | ProjectSaveDto | 204, 400, 404, 409 | Projects update; check staffing; History insert | ProjectView / ProjectForm |
| [Projects.Delete](Backend_File_Explanations/Controllers/ProjectsController.cs.md) | DELETE | /projects/{id} | A | — | 204, 404 | Projects delete, subject to DB relations | — |
| [Projects.AddMember](Backend_File_Explanations/Controllers/ProjectsController.cs.md) | POST | /projects/{id}/members | A,M | AddMemberDto | 200 empty, 404, 409 | ProjectMembers/History insert, Users and staffing check | — |
| [Projects.AddMembers](Backend_File_Explanations/Controllers/ProjectsController.cs.md) | POST | /projects/{id}/members/bulk | M | AddMembersDto | 200 {addedCount}, 400, 404, 409 | ProjectMembers/History insert, check roster | ProjectView / MemberForm |
| [Projects.RemoveMember](Backend_File_Explanations/Controllers/ProjectsController.cs.md) | DELETE | /projects/{id}/members/{userId} | A,M | — | 204, 404, 409 | Remove TeamMembers and ProjectMembers; history insert and task check | ProjectView |
| [Teams.GetAll](Backend_File_Explanations/Controllers/TeamsController.cs.md) | GET | /projects/{projectId}/teams | Any | — | 200 TeamDto[], 404 | Teams, membership, tasks and resources read | App / ProjectView apart from Admin |
| [Teams.Mine](Backend_File_Explanations/Controllers/TeamsController.cs.md) | GET | /teams/mine | Any | — | 200 TeamDto[], 403 on unrecognized role | Visible teams and nested data read | — |
| [Teams.AvailablePeople](Backend_File_Explanations/Controllers/TeamsController.cs.md) | GET | /projects/{projectId}/teams/available-people | M | — | 200 UserDto[], 404 | Users, project/team membership and lead scope read | ProjectView / TeamForm |
| [Teams.Create](Backend_File_Explanations/Controllers/TeamsController.cs.md) | POST | /projects/{projectId}/teams | M | TeamCreateDto JSON | 201 {id}, 400, 404, 409 | Teams, memberships and History insert | TeamForm submits multipart instead |
| [Teams.CreateWithResources](Backend_File_Explanations/Controllers/TeamsController.cs.md) | POST | /projects/{projectId}/teams | M | Multipart name, teamLeadId, employeeIds, resources | 201 {id}, 400, 404, 409 | Same as JSON plus Files and Uploads | ProjectView / TeamForm |
| [Teams.Update](Backend_File_Explanations/Controllers/TeamsController.cs.md) | PUT | /projects/{projectId}/teams/{teamId} | M | TeamUpdateDto JSON | 204, 400, 404, 409 | Teams and memberships update, History insert | TeamForm submits multipart instead |
| [Teams.UpdateWithResources](Backend_File_Explanations/Controllers/TeamsController.cs.md) | PUT | /projects/{projectId}/teams/{teamId} | M | Multipart name, teamLeadId, employeeIds, resources | 204, 400, 404, 409 | Same as JSON plus optional Files and Uploads | ProjectView / TeamForm |
| [Tasks.GetAll](Backend_File_Explanations/Controllers/TasksController.cs.md) | GET | /projects/{projectId}/tasks | Any | — | 200 TaskDto[], 404 | Projects and scoped ProjectTasks read | App / ProjectView and lead workspace |
| [Tasks.Create](Backend_File_Explanations/Controllers/TasksController.cs.md) | POST | /projects/{projectId}/tasks | L | TaskCreateDto | 201 {id}, 400, 404 | ProjectTasks and History insert, roster checks | ProjectView / TaskForm |
| [Tasks.UpdateStatus](Backend_File_Explanations/Controllers/TasksController.cs.md) | PUT | /projects/{projectId}/tasks/{taskId}/status | M,L,E | TaskStatusDto | 204, 400, 403, 404, 409 | ProjectTasks update and History insert | TaskDetailsModal start or submit |
| [Tasks.Review](Backend_File_Explanations/Controllers/TasksController.cs.md) | PUT | /projects/{projectId}/tasks/{taskId}/review | M,L | TaskReviewDto | 204, 403, 404, 409 | ProjectTasks update and History insert | TaskDetailsModal approve/return |
| [Files.List](Backend_File_Explanations/Controllers/FilesController.cs.md) | GET | /projects/{projectId}/files | Any | ?taskId (optional) | 200 FileDto[], 404 | Projects and visible Files read | TaskDetailsModal |
| [Files.Upload](Backend_File_Explanations/Controllers/FilesController.cs.md) | POST | /projects/{projectId}/files | A,M,L,E | Multipart file and optional taskId | 200 empty, 400, 403, 404 | Files and History insert; disk write | TaskDetailsModal upload |
| [Files.Download](Backend_File_Explanations/Controllers/FilesController.cs.md) | GET | /projects/{projectId}/files/{fileId}/download | Any | — | 200 bytes, 404 | Files read and disk streaming | TaskDetailsModal and TeamSummaryCard |
| [Requests.GetAll](Backend_File_Explanations/Controllers/RequestsController.cs.md) | GET | /requests | A,M | — | 200 RequestDto[] | Requests plus Project/User names read | — |
| [Requests.Create](Backend_File_Explanations/Controllers/RequestsController.cs.md) | POST | /requests | M | RequestCreateDto | 200 empty, 400, 403, 409 | Requests insert; ProjectMembers and Users check | — |
| [Requests.Review](Backend_File_Explanations/Controllers/RequestsController.cs.md) | PUT | /requests/{id}/review | A | RequestReviewDto | 204, 400, 404, 409 | Requests update, conditional ProjectMembers and History insert | — |
| [Dashboard.Summary](Backend_File_Explanations/Controllers/DashboardController.cs.md) | GET | /dashboard/summary | Any | — | 200 project/task aggregates, user/manager counts per role | Projects, ProjectTasks, Users aggregate | App / Overview |
| [Dashboard.TeamLead](Backend_File_Explanations/Controllers/DashboardController.cs.md) | GET | /dashboard/team-lead | L | — | 200 active-team roster, status and overdue counts | Teams, TeamMembers and ProjectTasks aggregate | App / TeamLeadDashboard |
| [Dashboard.Project](Backend_File_Explanations/Controllers/DashboardController.cs.md) | GET | /dashboard/project/{id} | Any | — | 200 scoped task, member and file counts, 404 | Projects, tasks, memberships and Files aggregate | App / ProjectView |
| [WeatherForecast.Get](Backend_File_Explanations/Controllers/WeatherForecastController.cs.md) | GET | /WeatherForecast | Public | — | 200 WeatherForecast[] | No database; random template data | — |

## Postman examples

Use `baseUrl = http://localhost:5025`, and local Postman variables for `token`, `managerId`, `leadId`, `employeeId`, `projectId`, `taskId` and role-specific tokens. Send `Content-Type: application/json` for JSON and `Authorization: Bearer {{token}}` except on login. In form-data mode Postman supplies the multipart boundary. Use IDs returned by the current demo environment. The [checked-in collection](../Novac.postman_collection.json) has login, setup and task workflow requests. The examples below use placeholders. Codes shown are expected from source.

| Request in Postman | Body or parameter | Successful outcome |
|---|---|---|
| POST {{baseUrl}}/api/auth/login | `{"email":"{{email}}","password":"{{password}}"}` | 200 with token, id, fullName, email, role |
| GET {{baseUrl}}/api/auth/profile | Bearer, no body | 200 UserDto |
| PUT {{baseUrl}}/api/auth/password | `{"currentPassword":"{{password}}","newPassword":"{{newPassword}}"}` | 204 |
| POST {{baseUrl}}/api/users | `{"fullName":"Priya Demo","email":"priya@example.test","password":"{{employeePassword}}","role":3,"designation":"QA"}` as Admin | 200 new user's id and profile |
| POST {{baseUrl}}/api/projects | `{"name":"Onboarding Portal","description":"Demo","startDate":"{{startDate}}","endDate":"{{endDate}}","status":1,"managerId":{{managerId}}}` as Admin | 200 `{"id":...}` |
| POST {{baseUrl}}/api/projects/{{projectId}}/members/bulk | `{"userIds":[{{employeeId}}]}` as Manager | 200 `{"addedCount":1}` |
| POST {{baseUrl}}/api/projects/{{projectId}}/teams | `{"name":"QA","teamLeadId":{{leadId}},"employeeIds":[{{employeeId}}]}` as Manager | 201 with id |
| POST {{baseUrl}}/api/projects/{{projectId}}/tasks | `{"title":"Verify onboarding form","assignedToId":{{employeeId}},"dueDate":"{{dueDate}}","priority":2}` as TeamLead | 201 with id |
| PUT {{baseUrl}}/api/projects/{{projectId}}/tasks/{{taskId}}/status | `{"status":2}` to start, then `{"status":4}` to submit as assigned Employee | 204 each |
| PUT {{baseUrl}}/api/projects/{{projectId}}/tasks/{{taskId}}/review | `{"approve":false}` to return, or `{"approve":true}` on InReview as eligible reviewer | 204 |
| POST {{baseUrl}}/api/projects/{{projectId}}/files | form-data `file` (File), `taskId` (Text), as assigned Employee | 200 empty |
| GET {{baseUrl}}/api/projects/{{projectId}}/files?taskId={{taskId}} | Bearer, no body | 200 JSON array |
| POST {{baseUrl}}/api/requests | `{"projectId":{{projectId}},"employeeId":{{otherEmployeeId}},"note":"Need a tester"}` as project Manager | 200 empty, if eligible |
| PUT {{baseUrl}}/api/requests/{{requestId}}/review | `{"approve":true}` as Admin | 204 if pending and still eligible |
| GET {{baseUrl}}/api/projects?status=1 | Bearer, no body | 200 visible active project summaries |

Use YYYY-MM-DD for a DateOnly value and ISO 8601 for timestamps. GET retrieves representations. POST creates or submits data. PUT changes a known resource or workflow state. DELETE removes a project/member or deactivates a user under the endpoint's rules. The controllers implement no PATCH endpoint. Development can also expose framework-generated OpenAPI; it is separate from the business endpoints.

[DTO definitions](../backend.Api/DTOs/Dtos.cs) · [End-to-end traces](11_End_to_End_Workflows.md)

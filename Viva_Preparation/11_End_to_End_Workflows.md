# End-to-end workflows

Each row follows user action → UI and HTTP → server rules → persistence and screen result. All core mutations through App.perform show feedback and trigger refresh when successful.

| Workflow | Browser/API | Server validation and write | Result |
|---|---|---|---|
| Login | LoginScreen.submit → POST /auth/login | Active-user query and BCrypt in Auth.Login, then JwtService.Create | 200 LoginResult. App stores session and loads workspace. |
| Create or manage an account | TeamPage/UserForm callbacks → POST /users or PUT /users/{id} | Users.Create/Update (Admin). Validate identity, role, password and existing responsibilities. Hash secret, write Users. | 200 UserDto on create, 204 update. Refresh member list. |
| Create project/assign manager | ProjectsPage/ProjectForm → POST /projects | Projects.Create (Admin), active Manager required. Insert Projects and history. | 200 ID. Refresh list. |
| Edit project/complete | ProjectView/ProjectForm → PUT /projects/{id} | Projects.Update (Admin). Validate status and manager, lock staffing, check conflicts on reactivation, save project and history. | 204. Progress still comes from tasks. Completion is an explicit project status. |
| Allocate employees | ProjectView/MemberForm → POST /projects/{id}/members/bulk | Projects.AddMembers (Manager), visible active project, distinct active employees, ignore existing IDs, reject conflicting active projects. Insert membership and history. | 200 addedCount. Roster grows. |
| Remove employee | ProjectView → DELETE /projects/{id}/members/{userId} | Projects.RemoveMember validates scope and blocks unfinished assigned tasks, removes team links and project link, logs action. | 204. New roster appears. |
| Create or edit team/assign lead | ProjectView and TeamForm → POST /projects/{id}/teams, PUT /projects/{id}/teams/{teamId} | Teams shared create/update methods validate manager ownership, active project, name, lead, employees and conflicts. Add missing project members, set team membership, write history and optional resources. | 201 id or 204. Refreshed teams show roster and counts. |
| Create and assign task | ProjectView/TaskForm → POST /projects/{id}/tasks | Tasks.Create requires TeamLead with visible active project and eligible team/assignee. Validate title, deadline, date order, priority and description. Insert ProjectTasks and History. | 201 id. Task appears in scoped lists as Todo. |
| Start | TaskDetailsModal → PUT /projects/{id}/tasks/{taskId}/status, status 2 | Tasks.UpdateStatus checks active visible project, assignment and transition. Write task status and history. | 204. UI shows Submit for review. |
| Submit or resubmit | Same modal and route, status 4 | Assignee must be InProgress. Update task and history. | 204. UI shows waiting state; reviewer can see task in review. |
| Review or return | Same modal → PUT /projects/{id}/tasks/{taskId}/review | Tasks.Review requires Manager or owning TeamLead, forbids Lead self-review, task must be InReview. Update status/reviewer/time and history. | 204. Approved task is Completed. Rejected task becomes InProgress and can be resubmitted. |
| Calculate progress | Workspace effect → GET /projects | Projects.GetAll averages 100/0 over visible tasks and returns an integer. Dashboard.Project also returns scoped aggregate counts. | 200. Progress UI updates after refresh. |
| Deliverables | TaskDetailsModal → multipart POST /projects/{id}/files, then GET list with taskId; download GET /download | Files.Upload checks project scope, file size and attachment restrictions. Save bytes under generated storage name, SQL metadata and history. Download checks scope and disk existence. | 200 empty upload response; listing returns FileDto array, download returns bytes. |
| Team resources | TeamForm includes resources in multipart team create/update | SaveTeam stores each file and links it to Team. Failure cleanup deletes files written during the operation. | Team card shows authorized resource links. |
| Request employee | Postman/API → POST /requests | Requests.Create requires owner Manager and active project and employee, checks duplicates. Insert Pending request. | 200. GET /requests lists requests scoped to caller. |
| Approve or decline request | Postman/API → PUT /requests/{id}/review | Requests.Review (Admin) only once. Approval checks employee/project eligibility and inserts ProjectMembers and History. Decline updates request only. | 204. Approval adds project membership. |
| Activity and alerts | App polls lead project history every 10s while the tab is visible; mutation feedback is timed | Projects.History applies role visibility and returns recent rows. History is recorded by selected writes. | 200 leads see team-related activity. The activity panel shows history, while time-limited UI messages report actions and errors. |
| Comments | TaskComment / TaskComments exist | Migrations create linkage to task and author. | No comment action or screen in current source. |

```mermaid
sequenceDiagram
  participant M as Manager
  participant L as Team Lead
  participant E as Employee
  participant API as Novac API
  participant DB as SQL Server
  M->>API: Create team with lead and employee IDs
  API->>DB: Validate staffing and save team, memberships, history
  L->>API: Create assigned task
  API->>DB: Insert Todo task and history
  E->>API: PUT status 2 then status 4
  API->>DB: Store InProgress then InReview
  L->>API: PUT review approve=false
  API->>DB: Record return and status InProgress
  E->>API: PUT status 4
  L->>API: PUT review approve=true
  API->>DB: Record approval and status Completed
  M->>API: GET projects
  API-->>M: Updated scoped progress
```

```mermaid
sequenceDiagram
  participant MF as Manager TeamForm
  participant T as TeamsController
  participant FS as Uploads directory
  participant DB as SQL Server
  MF->>T: Multipart roster and resources
  T->>DB: Lock and check staffing
  T->>FS: Save resource bytes
  T->>DB: Save team, links, metadata and history
  T-->>MF: 201 or 204
```

[Endpoint details](08_API_Reference.md) · [Business rules](12_Business_Logic.md)

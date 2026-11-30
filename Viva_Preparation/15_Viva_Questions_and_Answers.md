# Viva questions and model answers

Practice the answer aloud before looking at the next line. The earlier sections start with definitions. Source-specific and scenario questions become more demanding. For personal experience or tests, use your own observed evidence.

## Project overview

1. **What does Novac do?**  
   It coordinates project ownership, team staffing, task assignment, review and progress in one workspace.
2. **Who uses it?**  
   Admins, Project Managers, Team Leads and Employees.
3. **What can you demonstrate end to end?**  
   Create a project, staff a team, assign a task, submit it, return or approve it, and see progress.
4. **What exceeds basic CRUD?**  
   The task state rules, authorization scope, staffing conflict checks and progress projections.
5. **Why use a single workspace?**  
   It links delivery decisions to the project, responsible users and relevant files.
6. **Are requests in the browser UI?**  
   They exist through RequestsController. The React app has no request page.
7. **Can I demonstrate comments?**  
   The SQL table and EF entity exist. The source has no corresponding HTTP action or page.

## Project objectives

8. **What is the main objective?**  
   Give accountable owners a shared record of progress and decisions.
9. **How does it improve accountability?**  
   Data associates a project with a Manager, a team with its Lead and a task with its assignee and reviewer.
10. **What is the objective of history?**  
   Record selected actions with a user and time so changes can be explained later.
11. **Why put constraints on staffing?**  
   To keep a person from joining multiple active projects under the implemented rules.
12. **Why distinguish role and membership?**  
   Role determines eligible actions. Membership and ownership identify accessible resources.
13. **What did you personally implement?**  
   Personalize this with two exact files or changes you owned. Explain the outcome and what you verified.
14. **What challenge did you face?**  
   Personalize this with a real symptom, what you checked, your change and an observed result.

## Project architecture

15. **What is the request flow?**  
   React → fetch wrapper → ASP.NET middleware/controller → EF Core → SQL Server → HTTP response → React state.
16. **Where is business logic?**  
   Mainly controller actions, with reusable visibility and staffing rules in helpers.
17. **Why are DTOs separate from entities?**  
   DTOs control the endpoint shape without exposing all entity fields or navigation graphs.
18. **Where do uploaded bytes live?**  
   In the API's Uploads directory. SQL stores path identifiers and metadata.
19. **How does dependency injection work?**  
   Program registers services and the host constructs controllers with AppDbContext and other dependencies.
20. **How do frontend and backend communicate locally?**  
   The frontend calls /api, and the Vite proxy targets the backend HTTP port.
21. **Is the server stateless?**  
   Requests carry their own token, but the server uses SQL account state and filesystem uploads. It has no server-side login session mechanism shown.
22. **Can you replace React?**  
   Yes, an alternative client could implement the same HTTP contract and auth flow.

## C# fundamentals

23. **What does string? mean?**  
   The nullable annotation allows the property to be treated as possibly absent.
24. **What is a positional record?**  
   A concise type that defines properties from a parameter list, used for DTOs.
25. **What is an auto-property?**  
   A property with compiler-supplied backing storage, such as public int Id { get; set; }.
26. **What is the primary constructor in TasksController?**  
   The parameters after the class name provide constructor dependencies used in the class.
27. **What does the lambda t => t.ProjectId == projectId express?**  
   A predicate selecting tasks in a given project.
28. **What does null! do on a navigation?**  
   It suppresses a nullability warning where EF is expected to populate a required navigation.
29. **What is nameof(UserRole.Manager)?**  
   A compile-time name string, helping avoid duplicated role-name literals in code.
30. **What do Task and Task<T> represent?**  
   A future completion, and a future completion with a value. They are similar in purpose to Java futures.
31. **Why use DateOnly for task start?**  
   The input represents a calendar date with no required time of day.

## .NET fundamentals

32. **What is C# versus .NET?**  
   C# is the language. .NET provides runtime, libraries and tooling.
33. **Which .NET target does the project declare?**  
   net10.0 in backend.Api.csproj.
34. **What is NuGet?**  
   The package manager for restore of .NET dependencies.
35. **What is the ASP.NET Web SDK?**  
   The project SDK bringing web-hosting and build conventions into the application.
36. **What does implicit usings enable?**  
   The SDK can supply common namespace imports.
37. **How do environment overrides work in Novac?**  
   Configuration reads settings and environment values. Double underscores represent nested keys such as ConnectionStrings__Default.
38. **Why scoped services?**  
   A request can reuse its own DbContext and JWT service instances when resolving those dependencies.

## ASP.NET Core

39. **What does ApiController add?**  
   API conventions such as binding source inference and automatic model validation responses.
40. **What is an IActionResult?**  
   A controller return contract for HTTP status/body results, such as Ok and NotFound.
41. **What is attribute routing?**  
   HttpGet, HttpPost and Route metadata determine which URLs and verbs reach an action.
42. **What is middleware?**  
   Code arranged in a request pipeline. Novac includes CORS, authentication and authorization.
43. **Why authenticate before authorization?**  
   Role checks rely on a valid user principal populated from the token.
44. **How does route binding work?**  
   A value such as projectId in the URL is bound to the action's integer parameter.
45. **What is Consumes for?**  
   It selects/supports a request media type, letting Teams use JSON and multipart on the same route.
46. **Where is OpenAPI mapped?**  
   Program.cs maps it in Development.

## Entity Framework Core

47. **What is a DbSet?**  
   A typed entry point for querying and staging changes to mapped entity rows.
48. **What is DbContext?**  
   A unit of work and query interface comparable to a JPA EntityManager.
49. **When does an IQueryable execute?**  
   When a terminal operator such as ToListAsync or AnyAsync asks the provider for a result.
50. **Why project DTOs before ToListAsync?**  
   EF can select required columns and calculations in SQL before materializing data.
51. **When is SaveChangesAsync required?**  
   After staging tracked changes, to send those changes to the database.
52. **When does Novac use ExecuteUpdateAsync?**  
   ChangePassword updates a row under an exact old-hash predicate.
53. **What does AsNoTracking do?**  
   It avoids change tracking for a read such as the bearer account check.
54. **Where does EF migration run?**  
   Program creates a startup scope and calls db.Database.MigrateAsync.
55. **Why use Include in Teams.UpdateTeam?**  
   The method needs existing roster rows to compute added and removed memberships.

## React.js

56. **What starts React?**  
   main.jsx creates a root from the index.html root element and renders App.
57. **What is a prop?**  
   An input to a component, such as ProjectView receiving selected project data and callbacks.
58. **Why use state?**  
   A change in a state value lets React update the corresponding UI.
59. **What is a controlled input?**  
   A field whose displayed value and change handler are connected to React state.
60. **Where is useEffect used?**  
   Workspace, selected project and history effects coordinate HTTP with current state.
61. **Why clean up effects?**  
   To stop obsolete requests or timers from updating an inactive context.
62. **Does Novac use a routing package?**  
   App uses page state and conditional rendering.
63. **What is useMemo used for?**  
   Derived filtered project results based on the project list and search input.
64. **Why does each list row get a key?**  
   React uses a stable key to associate the element with its item across updates.
65. **What is the shell's login guard?**  
   App returns LoginScreen when session is absent. The API still applies security rules.

## JavaScript

66. **How does async/await help?**  
   It makes promise-based requests readable in execution order and works with try/catch.
67. **What does Promise.all do in workspace loading?**  
   It waits for all supplied promises and returns data in input order, or rejects on a failure.
68. **What is optional chaining?**  
   session?.token returns an undefined-like result safely when session is null or undefined.
69. **Why use a Map to build assignee options?**  
   Each ID becomes one entry, avoiding duplicate options for repeated assignments.
70. **What does JSON.stringify do in jsonBody?**  
   It serializes a value to a JSON string for the request body.
71. **What is FormData used for?**  
   It sends team roster values and resources or task file data as multipart fields.
72. **How does browser download work in api.js?**  
   Fetch reads bytes into a Blob, creates an object URL and clicks a temporary anchor.
73. **What does import.meta.env supply?**  
   Vite-exposed settings such as VITE_API_URL.

## SQL Server

74. **Why choose SQL Server?**  
   It models relational constraints and transactions and supports the application lock this project uses.
75. **What is SSMS?**  
   A SQL Server client for inspecting or querying the server.
76. **What does sp_getapplock do?**  
   It acquires a named lock in SQL Server. Novac uses transaction ownership for staffing coordination.
77. **What does datetime2 store?**  
   Date and time. The app uses UTC values for history and reviewed timestamps.
78. **Why use bigint for file size?**  
   C# long maps to bigint, an integer width appropriate for sizes.
79. **Why index email uniquely?**  
   It enforces one row per email, including if requests race.
80. **How can you identify applied EF migrations?**  
   Inspect the EF migration history table in the relevant database.

## Database design

81. **What is the Teams-to-Projects relationship?**  
   One project can own many teams, each team points to one project.
82. **Why are there two membership tables?**  
   Project access and team roster are different relationships.
83. **What is the key of TeamMembers?**  
   TeamId plus UserId.
84. **Why does ProjectTask have three different user references?**  
   It can track assignee, assigner and reviewer separately.
85. **Why is TeamId nullable on Tasks?**  
   Schema allows legacy or unscoped rows even though current task creation chooses a team.
86. **Why is Files.TeamId nullable?**  
   Files can be project-wide or task attachments, in addition to team resources.
87. **Do comments have a foreign key?**  
   Yes, they link to a task and a user author.
88. **What is referential integrity?**  
   SQL verifies referenced rows exist for foreign keys and applies rules on deletion.
89. **What is the main idea of normalization here?**  
   Store profiles, projects and teams once and relate them with keys.

## REST APIs

90. **Why GET /api/projects?**  
   It reads project summaries visible to the caller.
91. **Why use POST for creation?**  
   The server validates the data and creates a new resource such as a task.
92. **Why use PUT for /status?**  
   The task ID is known and the request changes its workflow state.
93. **What does DELETE /api/users/{id} do?**  
   It marks the user inactive, with a guard for Team Leads.
94. **When is 201 used?**  
   Task and team creation use CreatedAtAction and return an ID.
95. **When do you see 204?**  
   Actions such as task review succeeded and return no response body.
96. **What is 409 for?**  
   A state conflict, such as reviewing a task that is outside InReview.
97. **What is one API-only operation?**  
   Admin can review staffing requests through PUT /api/requests/{id}/review.
98. **Where do you find all controllers?**  
   backend.Api/Controllers, with actual route attributes and roles listed in the API guide.

## Authentication

99. **How does login verify a password?**  
   Auth.Login compares the password with the stored BCrypt hash after finding an active user.
100. **Why hash passwords?**  
   Verification can work while the server stores a password-derived representation instead of the original.
101. **How does the login response represent role?**  
   LoginResult uses a string such as TeamLead. UserDto's role is an enum value.
102. **What is the purpose of OnTokenValidated?**  
   Check the account exists, is active and still has the token's role.
103. **What does logout change?**  
   It clears the browser session and resets workspace state.
104. **Does password change invalidate every token?**  
   The token check looks at active account and role. Existing unexpired tokens can remain usable.
105. **How does a new database get an Admin?**  
   Program migrates then seeds one from bootstrap configuration if no Admin row exists.

## JWT

106. **What are the parts of JWT?**  
   Header, payload and signature.
107. **What does the signature prove?**  
   The protected bytes match the configured key and signing algorithm.
108. **Which signing algorithm is used?**  
   HMAC SHA-256.
109. **How long does a token last?**  
   JwtService sets expiration eight hours from UTC creation.
110. **What is a claim?**  
   A statement about the authenticated identity, such as ID, email or role.
111. **Why validate issuer and audience?**  
   They identify the expected issuer and consumers of the token.
112. **What does Bearer mean?**  
   The client presents the token in the Authorization header as proof of possession.

## Authorization

113. **What does Authorize on a controller mean?**  
   Actions require an authenticated user unless access policy says otherwise.
114. **What does Authorize(Roles = "Manager,TeamLead") mean?**  
   Either role can enter the action before resource checks.
115. **Can a Manager inspect a different Manager's project?**  
   The project's visibility helper restricts Manager scope to ownership.
116. **Why check assignment after checking the role?**  
   An Employee may work only on their own task, and role alone applies to all Employees.
117. **Why might a real project return 404?**  
   The visibility-scoped query excluded it for the current caller.
118. **Can a Team Lead review own work?**  
   No, Tasks.Review blocks a lead from reviewing a task assigned to themselves.
119. **What access does a valid token give after deactivation?**  
   Protected requests fail the active account recheck.

## Project management workflow

120. **Who assigns a Manager to a project?**  
   Admin through ProjectForm and ProjectsController.
121. **Who creates the team?**  
   The Manager of the active project.
122. **Who creates a task?**  
   A Team Lead on the visible active project.
123. **What happens when the Employee starts work?**  
   The status endpoint verifies assignment and moves Todo to InProgress and records history.
124. **What happens after submit?**  
   The task enters InReview and becomes available to a reviewer.
125. **What happens when a reviewer returns the task?**  
   Status goes back to InProgress and review metadata and history are recorded.
126. **How does an Employee resubmit?**  
   From InProgress they set status 4 again.
127. **How is project completion represented?**  
   Admin updates ProjectStatus. Task percentage is separately computed.
128. **What does the staffing request approval add?**  
   A project membership if the Employee/project is still eligible.

## Business logic

129. **How is progress computed?**  
   Average 100 for visible Completed tasks and 0 for other visible tasks, with empty result 0 and integer conversion.
130. **What if one of three visible tasks is complete?**  
   The response reports 33.
131. **Why is the Completed value 3?**  
   It preserves the historical storage value used for Done.
132. **What counts as overdue?**  
   A task whose due date precedes the current UTC time and whose status is outside Completed.
133. **Can a team update remove an employee with open team work?**  
   The controller returns a conflict for such a removal.
134. **What if a conflicting project becomes active?**  
   Projects.Update checks the roster under the staffing lock before permitting reactivation.
135. **Why use distinct selected IDs?**  
   Duplicate inputs should represent one membership and should not inflate the validation count.
136. **Why does team removal leave project membership?**  
   Team roster editing and removal from the overall project are distinct operations.
137. **What happens if reload is never incremented after a successful mutation?**  
   The UI may continue rendering previously fetched lists until another refresh trigger.

## Testing

138. **What is Postman used for here?**  
   It runs manual HTTP scenarios for login, setup and role-transition workflow.
139. **How would you confirm protected API behavior?**  
   Compare a valid privileged call, an authenticated wrong-role call and a call lacking authentication.
140. **What is a good task regression sequence?**  
   Start, submit, return, resubmit and approve. Confirm state and history after each step.
141. **What negative workflow case is in the collection?**  
   Employee review, expected to return 403.
142. **How would you check dry-run progress?**  
   Prepare known task statuses and compare scoped progress for the Manager and an assigned Employee.
143. **Which tests passed?**  
   Personalize with results you observed. The checked-in collection defines a test scenario by itself.
144. **What would you test for concurrency?**  
   On a demo database, simultaneous staffing changes that would allocate the same eligible person to two active projects should not both succeed.

## Security

145. **What is CORS?**  
   A browser policy mechanism for permission to read cross-origin responses.
146. **Which storage holds the frontend session?**  
   localStorage under the Novac session key.
147. **What is the localStorage security trade-off?**  
   Same-origin script can access the stored Bearer token.
148. **How are password rules enforced?**  
   Users and Auth check minimum length and BCrypt's maximum UTF-8 byte length.
149. **Why use a generated path for uploads?**  
   It decouples storage identity from client-supplied names and avoids same-name collisions.
150. **Why avoid showing configuration values in a viva?**  
   Connection credentials and signing keys must remain private.
151. **What could improve login protection?**  
   Add throttling, monitoring and a session revocation strategy.

## Error handling

152. **What does api.js do on non-success HTTP?**  
   It extracts error information from the response and throws an Error for the caller to display.
153. **What does 401 mean?**  
   The request lacks valid authentication or submitted credentials do not verify.
154. **What does 403 mean?**  
   The caller lacks required role or resource permission.
155. **Why can teams return 409?**  
   Duplicate name, staffing conflict or removal of someone with open work conflicts with current state.
156. **How does SaveTeam recover when a write fails?**  
   It deletes newly written paths and rethrows. Uncommitted SQL changes are rolled back on disposal.
157. **How does the workspace handle stale loads?**  
   Effects use active flags or cancellation and avoid updating obsolete state.
158. **How does a 204 affect response parsing?**  
   The API wrapper returns no parsed body.

## Deployment

159. **What are the Compose services responsible for?**  
   SQL Server persists data, ASP.NET serves APIs, and nginx serves the built frontend and proxies API calls.
160. **What does the Vite build produce?**  
   Browser assets in the frontend distribution output.
161. **How do overrides reach containers?**  
   Environment settings supply nested configuration and connection values.
162. **Why run migrations at startup?**  
   A compatible schema is prepared before the API begins serving requests.
163. **Where can OpenAPI be inspected?**  
   Development maps an OpenAPI route through ASP.NET Core.
164. **What is the risk of ephemeral upload storage?**  
   Existing SQL metadata can outlive local files if container storage is replaced.
165. **Which checks should you report?**  
   Only the runs and observed outcomes from your own test or rehearsal.

## Project limitations

166. **Are comments fully implemented?**  
   Storage and model exist. An endpoint and screen still need implementation.
167. **Are staffing requests fully visible in React?**  
   The API supports them. The frontend lacks a request screen.
168. **How does activity update?**  
   Project history reloads after relevant changes and polls for the Team Lead on a visible tab.
169. **Is there deep-linkable routing?**  
   Current UI navigation is state-driven and refresh can reset the view.
170. **Does project percent automatically complete a project?**  
   No. Admin changes project state through the project update operation.
171. **Are delivery files stored as SQL blobs?**  
   The DB keeps metadata and file bytes live on the API filesystem.
172. **Is the weather endpoint part of business operations?**  
   It is a template sample using generated data.

## Future enhancements

173. **How would you add comments?**  
   Add authorized task-scoped create/list actions, DTOs and React display against the existing comment model.
174. **How would you add a requests page?**  
   Expose Manager creation/list and Admin review views backed by existing APIs.
175. **How would you make uploads more durable?**  
   Use backed-up persistent storage or an object store with authorization mediated by the API.
176. **How can you improve navigation?**  
   Introduce URL routes and test restoring selected project/task state.
177. **How can you make progress richer?**  
   Add weighted milestones, deadlines or metrics with clear semantics.
178. **How could you reduce polling?**  
   Use a server-pushed notification mechanism and keep access checks consistent.
179. **How would you prevent concurrent task review overwrites?**  
   Consider optimistic concurrency with version checking and return a conflict for stale decisions.

[Quick revision](18_Quick_Revision_Notes.md) · [Mock viva](19_Mock_Viva.md)

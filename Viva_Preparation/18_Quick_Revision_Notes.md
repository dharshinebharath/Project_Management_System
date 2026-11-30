# Quick revision

## P0 recall

- React page and selection state → api.js → ASP.NET controller → AppDbContext → SQL Server. api.js parses the response and App updates state.
- Sign-in verifies an active account using BCrypt. JWT identifies ID, name, email and role, and is signed for eight hours. The API rechecks the active user and matching role.
- 401 means authentication did not succeed. 403 means access is refused. A visibility-scoped resource can return 404.
- Admin sets up accounts/projects. Manager staffs owned projects. Team Lead creates tasks and reviews eligible work. Employee works on assignments.
- Task statuses are **1 Todo → 2 In Progress → 4 In Review → 3 Completed**. Negative review returns the task to 2. Lead self-assignment is reviewed by the Manager.
- Progress is completed task ratio after task scoping, cast to an integer. No tasks means 0. Project completion is a manual status change.
- ProjectMembers is project scope. TeamMembers is team scope and uses a composite key. Team creation can add missing project membership.
- EF translates IQueryable expressions and persists tracked changes on SaveChangesAsync. SQL Server manages relational keys and the staffing lock.
- Files rows represent metadata. Actual bytes are in Uploads. Check authorization on listing, uploading and downloading.
- In the current frontend, requests have no screen and comments have no API or screen. Activity polling and UI feedback exist.

## Last fifteen minutes

Draw the system and the two membership links from memory. Say the role and route for task creation, submission and approval. Practice one 401/403/404 distinction and one task-progress dry run. Open Program.cs, TasksController.cs and App.jsx at their marked sections. Keep real credentials out of slides and shared screens.

[Viva bank](15_Viva_Questions_and_Answers.md) · [Code practice](16_Important_Code_Snippets.md)

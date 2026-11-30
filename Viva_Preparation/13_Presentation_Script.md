# Presentation script

## 1. Project title

- **Slide** Novac Project Management System
- **Say** “I will show how Novac takes work from project setup to approved delivery.”
- **Remember** Name all four roles.
- **Examiner** What does Novac manage?

## 2. Introduction

- **Slide** One workspace for projects, people, tasks and progress
- **Say** “An IT company needs a shared view of ownership and delivery status.”
- **Remember** Explain project, team and task as separate levels.
- **Examiner** Who uses the application?

## 3. Problem statement

- **Slide** Scattered ownership, deadlines and approvals
- **Say** “Without a shared workflow it is difficult to tell who owns a task or whether it has passed review.”
- **Remember** Use a realistic example from a software delivery team.
- **Examiner** What operational problem matters most?

## 4. Existing system

- **Slide** Example baseline of spreadsheets, chat and shared drives
- **Say** “These tools can record the work, but decisions can be spread across the separate records.”
- **Remember** Describe this as an illustrative baseline.
- **Examiner** Which manual step is hardest to track?

## 5. Proposed system

- **Slide** Role-based project delivery dashboard
- **Say** “Novac connects assignment, work status, review and file evidence in one workflow.”
- **Remember** Scope is enforced by API queries and role attributes.
- **Examiner** How does the system enforce responsibilities?

## 6. Objectives

- **Slide** Assign responsibility, track progress and keep activity
- **Say** “Each operation has a defined role, and approved work feeds progress.”
- **Remember** Progress is derived from tasks.
- **Examiner** How do you measure progress?

## 7. Technology stack

- **Slide** React, Vite, ASP.NET Core, EF Core, SQL Server, JWT
- **Say** “React owns UI state and the server owns the workflow rules.”
- **Remember** Explain .NET runtime vs C# language.
- **Examiner** Why choose this stack?

## 8. Architecture

- **Slide** Browser → API → EF Core → SQL, with file bytes on server disk
- **Say** “The client sends HTTP and receives DTOs or download bytes.”
- **Remember** Controllers and middleware have different responsibilities.
- **Examiner** What happens on an authenticated request?

## 9. Main modules

- **Slide** Accounts, projects, teams, tasks, files, dashboards and activity
- **Say** “The task module is the core demonstration. Requests also exist through the API.”
- **Remember** Comments are schema groundwork.
- **Examiner** Which module implements approval?

## 10. User roles

- **Slide** Admin, Manager, Team Lead, Employee
- **Say** “Admin assigns a Manager. Manager creates teams. Lead assigns work. Employee submits.”
- **Remember** An owning Manager can review a lead's self-assigned task.
- **Examiner** Can an Employee approve work?

## 11. Database design

- **Slide** Users, projects, rosters, tasks, history, files and requests
- **Say** “A project roster and team roster describe different memberships.”
- **Remember** TeamMembers has a composite key. Files stores metadata.
- **Examiner** Explain many-to-many membership.

## 12. Workflow

- **Slide** Todo → In Progress → In Review → Completed
- **Say** “A review can return work to In Progress and the assignee can resubmit.”
- **Remember** Database values are 1 → 2 → 4 → 3.
- **Examiner** Why is In Review numeric 4?

## 13. Implementation

- **Slide** Project visibility, staffing coordination and review state
- **Say** “I will point to TasksController and explain validation before the write.”
- **Remember** SQL application lock covers staffing checks.
- **Examiner** What happens if two Managers staff the same employee?

## 14. Demonstration

- **Slide** Admin setup → Manager staffing → Lead assignment → Employee submit → Lead review
- **Say** “I will show a single task moving through review and the project progress changing.”
- **Remember** Use separate session contexts or sign out between roles.
- **Examiner** How will you show a returned task?

## 15. Testing

- **Slide** Postman workflow and expected HTTP results
- **Say** “The provided collection defines login, setup and task review checks. I will report only outcomes observed in my own rehearsal.”
- **Remember** Expected Employee review is 403. A rejected transition can be 400 or 409.
- **Examiner** Which positive and negative cases did you run?

## 16. Advantages

- **Slide** Consistent ownership, progress and review history
- **Say** “The system connects who did an action to project and team context.”
- **Remember** History is recorded for selected actions.
- **Examiner** What does this add beyond CRUD?

## 17. Limitations

- **Slide** API-only requests, schema-only comments, polling and local upload storage
- **Say** “I will distinguish what is built and what could be enhanced.”
- **Remember** Navigation uses state, and access scopes differ by role.
- **Examiner** What feature needs a UI?

## 18. Future enhancements

- **Slide** Comments, request screen, durable uploads and deeper verification
- **Say** “The existing comment schema offers a starting point for a complete discussion feature.”
- **Remember** A complete feature would need an API, authorization, UI and verification.
- **Examiner** Which enhancement would you prioritize?

## 19. Conclusion

- **Slide** A traceable path from assignment to reviewed delivery
- **Say** “One realistic task illustrates why explicit role boundaries and review steps matter.”
- **Remember** Close with the lifecycle and one verified demo result.
- **Examiner** What is the main takeaway?

## Two-minute introduction

Good morning. My project is Novac Project Management System, a web application for coordinating project work in an IT team. A project brings together people, tasks, deadlines and decisions. When those details are held in separate spreadsheets and messages, it can be difficult to see who owns a task and whether it has actually passed review.

Novac organizes that work by role. The Admin creates accounts and projects and chooses the responsible Project Manager. The Manager sets up the project team, chooses a Team Lead and adds Employees. A Team Lead assigns tasks to eligible people. An Employee starts a task, can attach a deliverable, and submits the task for review. A reviewer can return it for changes or approve it. Approval marks the task Completed and contributes to progress for the relevant project view.

The frontend uses React and Vite. It calls an ASP.NET Core Web API using HTTP. The controllers enforce permissions and workflow rules. Entity Framework Core maps the data to SQL Server. The login endpoint verifies a BCrypt password hash and returns a signed JWT, which the frontend sends with later API calls.

I will demonstrate how one assigned task moves through the system and how the UI and API reflect the review decision. I will also point out the backend scope checks that determine which projects and tasks a user can access.

## Five-minute explanation

**0:00–0:50 · Problem and users.** Use the introduction's first paragraph. Explain that Novac connects work ownership, deadlines and approval. Introduce the four roles and the relationship between a project and a team. Give the example of a QA team validating an onboarding portal.

**0:50–1:45 · Architecture.** The browser starts at index.html and mounts React in main.jsx. App.jsx holds the current session and screen, fetches workspace data and passes handlers to forms and task dialogs. A handler calls api.js, which sends HTTP to ASP.NET Core. Middleware establishes identity, authorization restricts access and MVC binds request data to a DTO. The controller calls AppDbContext to query SQL Server. On a successful write, the UI reloads the affected data.

**1:45–2:35 · Data model.** A project refers to a Manager account. A team belongs to one project and refers to a Team Lead. Membership tables link Employees to projects and teams. Tasks refer to a project, and can store a team, assignee, creator and reviewer. When a user uploads a deliverable, the database records its name and association while the underlying bytes are stored in the API's Uploads directory.

**2:35–3:30 · Authentication and permissions.** A sign-in request finds the active account and verifies the BCrypt hash. The server signs claims about identity and role for eight hours. Protected calls get a Bearer header. Signature, lifetime and account checks happen before actions use the claims. Role attributes decide what kind of operation is allowed, and resource filters check whether the caller actually owns or belongs to the relevant project or team.

**3:30–4:30 · Workflow and progress.** A Team Lead creates a Todo task and the Employee starts and submits it. The reviewer either returns it to In Progress or approves it to Completed. A Lead cannot review self-assigned work. During a review, the API stores the reviewer and UTC time and logs activity. The project progress calculation assigns 100 to every completed task and zero to every other visible task, then averages. One approved task out of three yields 33 percent.

**4:30–5:00 · Scope and close.** Point to the Postman checks you have personally rehearsed. Mention that staffing requests are API-only and discussion comments are schema groundwork. End with the benefit of a traceable delivery workflow and show the approved task.

Personalize “How did you implement it?”, “What did you contribute?”, “What challenges did you face?” and the testing slide using your actual work and observations. [Live demonstration](14_Live_Demo_Script.md)

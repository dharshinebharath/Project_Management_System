# Novac Project Management System

**Beginner answer.** Novac is a shared workspace where an IT company can create a project, choose who runs it, form teams, assign tasks, upload work, and see when the work is approved. A project management system connects what needs to be delivered with the people, dates and decisions that drive delivery.

**Viva answer.** Novac is a role-based project tracking application. A React dashboard calls ASP.NET Core controllers over HTTP. Entity Framework Core maps the workflow to SQL Server. An Admin manages users and the project lifecycle, a Project Manager staffs the project, Team Leads assign work, and Employees submit work for review. Visible completed tasks determine progress. The history records selected business actions.

| Question | Novac answer |
|---|---|
| What problem? | Project information can become scattered across spreadsheets, messages and file shares. The same task can appear complete to one person and pending to another. |
| Why needed? | A shared workflow makes ownership, deadlines, review and the current state easier to verify. |
| Objectives | Define project ownership, enforce role and membership boundaries, route work to reviewers, report progress and retain relevant activity. |
| Users | Admins, Project Managers, Team Leads and Employees working on IT projects. |
| Main features | Login and profile, user management, projects, teams, assignments, task review, deliverables, dashboards and activity. Manager requests and Admin review also exist at API level. |
| What exceeds basic CRUD? | An Employee cannot jump straight to Completed. Approval involves an authorized reviewer, updates review metadata and affects the progress projection. Staffing operations coordinate concurrent changes. |
| Advantages | Shared view of work, explicit accountability, role-specific screens, centralized roster constraints and file attachment context. |
| Limits | Comments exist only at schema/model level. Requests lack a React page. The Team Lead activity view uses polling. Uploads depend on API filesystem storage. Navigation is controlled by React state. |
| Future | Comment and request screens, searchable audit records, durable object storage, authorization and workflow tests, pagination and deep linking. |

Example. An IT team can create a “Client onboarding portal” project, give QA its own team, let the QA Lead assign verification to an Employee, and have the lead return a deliverable for changes. Management sees approved progress build as work passes review. [Workflow walkthrough](11_End_to_End_Workflows.md)

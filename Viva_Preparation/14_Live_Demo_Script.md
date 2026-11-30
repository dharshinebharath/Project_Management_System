# Live demonstration

**Local launch commands from README.** In backend.Api run dotnet run --launch-profile http using your existing demo settings; in frontend run npm run dev when dependencies are already provisioned. The HTTP API is usually at http://localhost:5025 and the frontend at http://localhost:5173. For a fresh demo DB, backend startup applies migrations and may require first-Admin bootstrap settings.

Use an authorized demo database with seeded or rehearsal accounts. Keep passwords and tokens private. Have one Admin, Manager, Team Lead and Employee ready. Use a unique project name such as “Onboarding Portal Demo” and choose employees and a lead free from other active projects. Run the backend and Vite using the project's setup instructions before the presentation, or use the available Compose setup. Use the local launch profile and frontend port shown by tooling.

| Time | Account and page | Action | What to say |
|---|---|---|---|
| 0:00 | Admin / Overview | Sign in and point out project and organization counts. | Login verifies a BCrypt hash, then React receives a JWT. |
| 0:35 | Admin / Employee Management | Show the Manager, Lead and Employee accounts. Create a demo account if setup is part of the demonstration. | Accounts carry roles and an active flag. |
| 1:05 | Admin / Projects | Create an Active demo project and select the Manager. | ManagerId is stored on Projects. |
| 1:45 | Manager / My Projects → demo project | Create the QA team, select the Team Lead and Employee, and optionally add a harmless small resource file. | Team creation validates staffing and adds missing project memberships. |
| 2:35 | Team Lead / My Projects | Open the project and create “Verify onboarding form,” assigned to the Employee with a deadline. | Valid assignees are the lead or eligible active employees in a led team. |
| 3:25 | Employee / My Projects → task | Start the task, optionally upload a small demo file, then Submit for review. | Employee actions move 1 → 2 → 4. File transfer stores metadata and bytes separately. |
| 4:10 | Team Lead / Dashboard or Review Queue | Open the submitted item and Return for changes. | The task goes back to In Progress. |
| 4:55 | Employee / same task | Resubmit. | Review is an explicit action and the status must be In Review. |
| 5:25 | Team Lead / submitted task | Approve, then show the Completed badge and Activity. | The controller records reviewer, time and history. |
| 6:05 | Manager / demo project | Refresh and show project progress. | With one completed task and no others, this project reads 100%. |
| Optional | Admin / project edit | Show the project status change only if planned for the demonstration. | Project completion is explicitly set and is separate from calculated progress. |

Deliberately test role differences in your rehearsal. The collection has an Employee review request whose expected result is 403. If pre-existing staffing prevents creating a team, use a rehearsed project with a valid roster or select eligible accounts. If sign-in fails, verify the server and database are running and the account is active. Use separate browser profiles for simultaneous roles because same-origin localStorage is shared across tabs. Have screenshots from your rehearsal as a fallback if you actually captured them.

The current UI supports the walkthrough above. If showing resource requests, use Postman as a separate optional segment and get IDs from the demo data. [API examples](08_API_Reference.md) · [Presentation](13_Presentation_Script.md)

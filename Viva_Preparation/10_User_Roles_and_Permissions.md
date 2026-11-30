# User roles and permissions

| Capability | Admin | Manager | TeamLead | Employee |
|---|---|---|---|---|
| Landing | Overview, Projects and Employee Management | Overview and My Projects | Dashboard, My Projects and Review Queue | Overview |
| Projects | All statuses | Own active or completed | Led projects, completed plus most recent active | Membership projects, completed plus most recent active |
| Account administration | List, create, update and soft-deactivate | Active employees/leads lookup via API | Own profile/password | Own profile/password |
| Create/edit/delete projects | Create and edit UI, delete API | Read own | Scoped read | Scoped read |
| Project member operations | Single add through API, remove from project view or API | Single or bulk add, remove, available-people list | Read group scoped to led teams | Project member detail as provided by API |
| Teams | Project-scoped reads via API | Create/update and upload team resources on owned active projects | See led teams and resources | See joined teams, resources hidden from employee team DTOs |
| Task creation | No | No | In active led teams, for self or active employee team member | No |
| Status changes | No | Own active projects, Todo or InProgress subject to rules | Assigned work | Assigned work |
| Review | No | Own active project tasks in review | Led team tasks in review, excluding own | No |
| Files | Project visibility | Project visibility | Team/task scope | Assigned-task uploads; scoped reads |
| Staffing requests | List and review | Create for active owned project, list own | No | No |

Admin creates manager, lead and employee identities in Users and assigns the project manager via Projects.ManagerId. Manager uses project ownership to add members, choose a team lead and create a team. A lead is linked as Teams.TeamLeadId. Employees have ProjectMembers and TeamMembers links and receive ProjectTasks.AssignedToId. Team leads can assign work to themselves, and the project manager reviews that work. Employees start and submit tasks, upload deliverables, and see review status. All roles can open their own profile through the account menu.

The UI supports the main staffing and review workflow, with API access wider in places. User creation accepts Manager, Employee and TeamLead. The update API accepts any defined role subject to its assignment checks, while the Admin choice is displayed in UserForm only for an existing Admin. For example, App skips loading tasks and teams on the Admin project page, while their GET actions can authorize an Admin. A valid user also needs a visible resource. [API reference](08_API_Reference.md) · [Visibility helper](../backend.Api/Helpers/UserExtensions.cs)

# Frontend and React guide

Read [main.jsx](Frontend_File_Explanations/src/main.jsx.md) → [App.jsx](Frontend_File_Explanations/src/App.jsx.md) → [api.js](Frontend_File_Explanations/src/api.js.md). There is one large application file with named page, form and display components. App stores navigation in page state. A missing session renders LoginScreen. The server checks access even when a user manually calls a URL from outside the UI.

| Concept | Actual example and effect |
|---|---|
| Component and JSX | LoginScreen receives onLogin, renders an email/password form and returns JSX. TaskRow renders a selectable row. |
| Props | ProjectView gets detail, teams, tasks and callbacks. Child callbacks report actions upward. |
| State | App holds server responses and current screen. Forms have local input states. Changing state schedules rendering from new values. |
| useEffect | App fetches session-dependent project data, selected-project details, and history. Cleanup prevents stale results from updating inactive views. |
| useMemo | App derives filtered projects from current search and project list. |
| useCallback, useRef, context | useNotification uses a stable callback and an effect timer. AccountMenu uses refs for DOM elements, and ActionFeedback lets modal closure clear feedback. |
| Events and controlled input | Form inputs pair value with onChange. Submit prevents the standard full-page form navigation. |
| Conditional rendering | TaskDetailsModal renders Start on status 1 and Submit on status 2 for the work flow. Role checks determine whether approval buttons appear. |
| Lists and keys | Project cards, task rows, user rows and file rows are mapped to elements with IDs that help React track identity. |
| Promise and async | api.js awaits fetch. App loads parallel resources with Promise.all and uses the returned data to populate the screens. |
| Browser storage | readSession reads the Novac session, including a legacy-key migration. Logout removes it. |
| Error handling | api.js creates errors for network and non-success responses. Components store messages and App shows a workspace error if a stale session receives a failed response. Sign out and sign in again to get a fresh session. |
| Lifecycle | Effects run after rendering to synchronize with HTTP and timers. Dependency changes and unmount trigger cleanup. |

App.css sets the shell, sidebar, cards, tables, dialogs and responsive layouts. index.css sets global styles and CSS variables. Flexbox groups controls along one axis. Grid structures statistics cards and larger content columns. Media queries adapt the sidebar, grids and forms to narrower widths.

Implemented UI includes sign-in, Overview and Team Lead Dashboard, projects, Admin team-member administration, teams inside projects, task filters, task details, review, file uploads/downloads, activity and profile. Requests are available through API calls. The comments schema represents groundwork. [Frontend calls](08_API_Reference.md) · [Workflows](11_End_to_End_Workflows.md)

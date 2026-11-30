# Novac Project Management System — complete source theory

Use the line numbers beside each explanation to follow along in the original source. Consecutive lines belonging to the same statement are grouped. You can read the whole explanation here and open the source only when you want to see the syntax. Configuration values that could contain secrets are omitted. Generated EF companions, the dependency lockfile and build outputs are outside the walkthrough. Static images and template references are explained by their purpose.

## The story to remember

Novac lets an IT team coordinate projects, staff teams, assign work and review delivery. The Admin sets up the accounts and creates a project with a Manager. The Manager sets up a team with a Team Lead and employees. The Lead assigns a task. Its assignee starts work, submits it, and can attach a file. The Lead or Manager reviews it. Approval marks it Completed and contributes to the project’s task progress. Comments have storage defined, and the staffing request workflow is available through the API.

The browser starts at **index.html**, which loads **main.jsx** to mount React. **App.jsx** renders the page from current state and uses **api.js** to send HTTP requests. **Program.cs** wires the ASP.NET host, database and authentication. The **controllers** apply role and resource rules, query or update entities using **AppDbContext**, and return HTTP results. SQL Server stores accounts, work and relationships. The uploads directory holds actual attachment bytes.

## Terms that make the lines easier to read

- **State** is data React remembers between renders. A setter schedules a new render. **Props** are values passed from a parent to a child. A callback prop lets a child report a click or submission back to the parent.
- **JSX** describes browser elements and React components. Braces inside JSX evaluate a JavaScript expression. A condition can hide a panel, and mapping a list creates one row per item. A key identifies a row across renders.
- **Effect** means work synchronized with rendering, such as a request or timer. The dependency list tells React when to rerun it. Cleanup stops stale work. A **promise** represents a result which may arrive later. JavaScript awaits it before continuing that async function.
- **Controller** is the ASP.NET equivalent of the part of Spring MVC that handles routes and returns a response. **Middleware** surrounds that work to handle concerns like authentication. **Dependency injection** lets the host create and pass the database context or token service through the constructor.
- **DTO** means a data transfer object. It defines which fields are accepted in an HTTP request or returned to the browser. An **entity** represents a persistent record, similar to a JPA entity. Its relationship fields link to other records.
- **LINQ** composes queries using operations such as Where and Select. EF Core translates supported expressions into SQL. Execution methods fetch results. SaveChangesAsync sends pending inserts, updates or deletes. An EF **migration** records a schema change.
- **Authentication** verifies the caller’s identity. **Authorization** checks what a caller can do. Novac verifies the JWT signature, claims and current account and then checks both role and project or team scope.
- **HTTP result** communicates the outcome. Common ones here are 200 for success with an optional result, 201 for creation, 204 for success without a body, 400 for invalid input, 401 for missing/failed authentication, 403 for access refused, 404 for an unavailable resource and 409 for a conflict with current data.

## Contents

**Start with the execution path.** [React application](#react-application) → [HTTP client](#frontend-api-client) → [Backend startup](#backend-startup) → [Login controller](#auth-controller) → [Database context](#database-context). Then follow [Projects](#projects-controller), [Teams](#teams-controller), and [Tasks](#tasks-controller).

- [Browser entry, screens, HTTP and styling](#part-1) · 6 files
- [Backend startup, authentication and data model](#part-2) · 9 files
- [Feature controllers](#part-3) · 7 files
- [Database migrations and SQL](#part-4) · 8 files
- [Configuration, templates and repository references](#part-5) · 24 files

<a id="part-1"></a>

## Browser entry, screens, HTTP and styling

### frontend/index.html

[Open original source](../frontend/index.html)

Supply document title, favicon, metadata and root element for React.

The module script loads src/main.jsx. The viewport meta tag helps responsive CSS scale on mobile devices.

#### Implementation · 1–14

- **1** · Tells the browser to interpret this document as modern HTML.
- **2** · Declares the page language and opens the document.
- **3** · Starts metadata and document resources.
- **4** · Selects UTF-8 so names and symbols display correctly.
- **5–7** · Sets an appropriate viewport scale for phones and responsive CSS.
- **8–9** · Sets the text shown in the browser tab.
- **10** · Starts the visible page content.
- **11** · Provides the DOM element that main.jsx mounts React into.
- **12–14** · Loads main.jsx as the JavaScript module entry point.

### frontend/src/main.jsx

[Open original source](../frontend/src/main.jsx)

Start the React root inside the HTML mount node.

Imports StrictMode, createRoot, Bootstrap CSS, global CSS and App. StrictMode checks development behavior, including effect cleanup.

#### Implementation · 1–11

- **1** · Imports from **react**. **StrictMode** enables additional development checks.
- **2** · Imports from **react-dom/client**. **createRoot** mounts React inside the browser DOM.
- **3** · Loads the **bootstrap/dist/css/bootstrap.min.css** stylesheet so its CSS applies when the frontend is built.
- **4** · Loads the **./index.css** stylesheet so its CSS applies when the frontend is built.
- **5** · Imports from **./App.jsx**. **App** is the root workspace component.
- **7** · Finds the root element in index.html, creates the React root and renders the application inside it.
- **8** · Renders **StrictMode**.
- **9–11** · Renders **App**.

<a id="react-application"></a>

### frontend/src/App.jsx

[Open original source](../frontend/src/App.jsx)

Own navigation, authentication state and the role-specific Novac workspace.

This is the main browser program. A React component returns a description of what should be rendered from its state and props. App owns the session, current page and server results. Child components display data and call callbacks when the user interacts. Most database writes start in those callbacks and go through perform, which refreshes the relevant views after success.

#### Imports and state contracts · 1–17

Numeric labels match server enums. Session keys and timeouts drive shared workspace behavior.

- **1** · Imports from **react**. **createContext** creates the feedback channel available to child components. **useCallback** preserves a callback’s identity between renders while dependencies stay stable. **useContext** reads the nearest matching context provider. **useEffect** synchronizes rendered state with effects such as requests and timers. **useId** creates a unique ID for accessibility labels. **useMemo** reuses a computed value until a dependency changes. **useRef** stores a persistent reference without triggering a render. **useState** creates a value and setter that can trigger rendering.
- **2** · Imports from **./api**. **api** sends HTTP requests through the shared client. **downloadFile** retrieves and downloads an authorized attachment. **jsonBody** serializes input for a JSON request.
- **3** · Loads the **./App.css** stylesheet so its CSS applies when the frontend is built.
- **5** · Maps values from the API to user-facing project status labels.
- **6** · Maps values from the API to user-facing task status labels.
- **7** · Maps values from the API to user-facing task priority labels.
- **8** · Maps values from the API to user-facing role names labels.
- **9** · Provides the **1** field or option for the surrounding object.
- **10–11** · Provides the **Admin** field or option for the surrounding object.
- **12** · Computes **SESSION_KEY** for session key.
- **13** · Computes **PREVIOUS_SESSION_KEY** for previous session key.
- **14** · Creates the ActionFeedback channel so nested dialogs can read and dismiss shared messages.
- **15** · Defines 4.5 seconds as the automatic dismissal delay for feedback.
- **16** · Defines the 10-second interval used for project history polling by the Team Lead.

#### useNotification · 18–34

No arguments. Returns [message, showMessage]. A stable callback stores a new message object. The effect starts a timeout for that object, and cleanup cancels it when the message changes or component unmounts. App and smaller components consume it for feedback.

- **18** · Declares **useNotification**. This reusable helper runs when its owning component or callback calls it.
- **19** · Keeps the current time-limited message object in **notification**. The **setNotification** setter schedules a render. This starts without data.
- **20** · Keeps the callback reference stable between renders so other hooks can depend on it.
- **21** · Updates the current time-limited message object using **setNotification**.
- **22** · Ends the hook and lists the values React compares on later renders before rerunning it.
- **24** · Starts a React effect. The effect runs after render and runs again when its dependency values change. Returning cleanup prevents the old effect from surviving a dependency change or unmount.
- **25** · Checks the condition before carrying out this action. If the guard matches, execution returns early.
- **26** · Computes **timeout** for timeout. It schedules a callback after a delay.
- **27** · Updates the current time-limited message object using **setNotification**.
- **28** · Uses the configured feedback timeout to dismiss the current message.
- **29** · Returns the result of this block to its caller or to React. It cancels the pending callback.
- **30** · Ends the hook and lists the values React compares on later renders before rerunning it.
- **32–33** · Returns the result of this block to its caller or to React.

#### readSession · 35–48

No arguments. Reads current and legacy localStorage entries, moves the legacy session when needed and JSON-parses it. Parsing failure yields null so App renders LoginScreen.

- **35** · Declares **readSession**. This reusable helper runs when its owning component or callback calls it.
- **36** · Runs the request or operation inside a block that can catch failures.
- **37** · Uses browser storage that persists between page visits on this origin. It reads the named value from browser storage.
- **38** · Checks the condition before carrying out this action. If the guard matches, execution returns early.
- **39** · Uses browser storage that persists between page visits on this origin. It writes the named value to browser storage.
- **40** · Uses browser storage that persists between page visits on this origin. It clears the named stored value.
- **41** · Returns the result of this block to its caller or to React. It converts JSON text back to a value.
- **42** · Catches the failed operation so the screen can display feedback or clean up.
- **43** · Uses browser storage that persists between page visits on this origin. It clears the named stored value.
- **44** · Uses browser storage that persists between page visits on this origin. It clears the named stored value.
- **45–47** · Returns the result of this block to its caller or to React.

#### formatDate · 49–53

Accepts an API date. Returns locale-formatted display text and a fallback when absent. Dashboards and history use it.

- **49** · Declares **formatDate**. This reusable helper runs when its owning component or callback calls it.
- **50** · Checks the condition before carrying out this action. If the guard matches, execution returns early.
- **51–52** · Returns the result of this block to its caller or to React.

#### formatTaskDate · 54–57

Accepts an optional task date. Returns a date label, accounting for date-only and timestamp input.

- **54** · Declares **formatTaskDate**. This reusable helper runs when its owning component or callback calls it.
- **55–56** · Returns the result of this block to its caller or to React. It takes a portion of the list or string.

#### teamFormBody · 58–66

Accepts a roster object with name, lead ID, employee IDs and resources. Returns FormData with one field per roster ID or file. It is passed as a fetch body from create and update.

- **58** · Accepts the team name, lead ID, employee IDs and attachments as one roster object and builds a multipart request body.
- **59** · Creates the multipart request body for form fields, repeated identifiers and file data.
- **60** · It adds a field to the multipart body.
- **61** · Converts the team lead’s numeric identifier to a form field value.
- **62** · Appends one form entry per selected employee, so ASP.NET can bind the repeated field to an integer array.
- **63** · Appends one binary form entry per attached team resource.
- **64–65** · Returns the result of this block to its caller or to React.

#### localDateString · 67–73

Takes an optional Date defaulting to the current local date. Returns a local YYYY-MM-DD value for date inputs.

- **67** · Declares **localDateString**. This reusable helper runs when its owning component or callback calls it.
- **68** · Computes **year** for year.
- **69** · Computes **month** for month. It pads short text on the left.
- **70** · Computes **day** for day. It pads short text on the left.
- **71–72** · Returns the result of this block to its caller or to React.

#### initials · 74–77

Takes a name string defaulting to blank. Returns a short display label for avatar treatments.

- **74** · Declares **initials**. This reusable helper runs when its owning component or callback calls it.
- **75–76** · Returns the result of this block to its caller or to React. It splits the string into parts, then takes a portion of the list or string, then transforms each item into a new value or rendered row, then joins the parts into text, then makes the display text uppercase.

#### Application state · 78–109

Each state pair has a current value and setter. Role, ID and staffing eligibility are derived.

- **78** · Declares **App**. React calls this component with its inputs and renders the JSX it returns.
- **79** · Keeps the signed-in user and token in **session**. The **setSession** setter schedules a render. React calls the initializer to restore the saved session on mount.
- **80** · Keeps the selected navigation screen in **page**. The **setPage** setter schedules a render.
- **81** · Keeps the project list returned by the API in **projects**. The **setProjects** setter schedules a render. The list starts empty.
- **82** · Keeps the aggregate workspace response in **summary**. The **setSummary** setter schedules a render. This starts without data.
- **83** · Keeps the account rows used by the Admin in **people**. The **setPeople** setter schedules a render. The list starts empty.
- **84** · Keeps active manager choices for project creation or editing in **managers**. The **setManagers** setter schedules a render. The list starts empty.
- **85** · Keeps eligible team leads and employees for the selected project in **availableStaff**. The **setAvailableStaff** setter schedules a render. The list starts empty.
- **86** · Keeps server counts for the Lead dashboard in **teamLeadStats**. The **setTeamLeadStats** setter schedules a render. This starts without data.
- **87** · Keeps active-project tasks enriched with project data for the Lead workspace in **teamLeadTasks**. The **setTeamLeadTasks** setter schedules a render. The list starts empty.
- **88** · Keeps the project currently open in **selectedProject**. The **setSelectedProject** setter schedules a render. This starts without data.
- **89** · Keeps the details and roster of the current project in **projectData**. The **setProjectData** setter schedules a render. This starts without data.
- **90** · Keeps the current project’s team data in **projectTeams**. The **setProjectTeams** setter schedules a render. The list starts empty.
- **91** · Keeps the selected project’s task rows in **tasks**. The **setTasks** setter schedules a render. The list starts empty.
- **92** · Keeps activity entries linked to the selected project in **history**. The **setHistory** setter schedules a render. This starts without data.
- **93** · Keeps the selected project’s aggregate counts in **projectStats**. The **setProjectStats** setter schedules a render. This starts without data.
- **94** · Keeps the ID associated with the completed project load in **projectLoadedId**. The **setProjectLoadedId** setter schedules a render. This starts without data.
- **95** · Keeps the task opened in the details modal in **selectedTaskId**. The **setSelectedTaskId** setter schedules a render. This starts without data.
- **96** · Keeps the current project search text in **search**. The **setSearch** setter schedules a render.
- **97** · Keeps the kind of form dialog shown in **modal**. The **setModal** setter schedules a render.
- **98** · Keeps the account selected for editing in **editingPerson**. The **setEditingPerson** setter schedules a render. This starts without data.
- **99** · Keeps whether a shared write is running in **busy**. The **setBusy** setter schedules a render.
- **100–103** · Keeps whether initial workspace data is loading in **loading**. The **setLoading** setter schedules a render.
- **104** · Keeps the revision counter that causes relevant effects to refetch in **reload**. The **setReload** setter schedules a render.
- **105** · Computes **role** for role.
- **106** · Computes **displayName** for display name.
- **107** · Computes **selectedProjectId** for selected project id.
- **108** · Computes **canStaffProject** for can staff project.

#### Workspace loader · 110–153

Nested async effect work. Gets visible projects and summary, fetches Admin lookups or Team Lead work, and updates state only while the effect instance is active. Errors become UI messages and loading ends in finally.

- **110** · Starts a React effect. The effect runs after render and runs again when its dependency values change. Returning cleanup prevents the old effect from surviving a dependency change or unmount.
- **111** · Stops the workspace loader when there is no session token, such as before sign-in.
- **112** · Marks this effect instance as active. Its cleanup flips the flag so a late response from an older session cannot overwrite the new screen.
- **113** · Declares **loadWorkspace**. Loads shared data and the caller’s role-specific workspace data.
- **114** · Runs the request or operation inside a block that can catch failures.
- **115** · Waits for the independent operations together. Results retain input order, and a rejected request rejects the combined promise.
- **116** · Calls the HTTP client for **/projects**. It passes the session token for Bearer authentication.
- **117–118** · Calls the HTTP client for **/dashboard/summary**. It passes the session token for Bearer authentication.
- **119** · Ignores the results if the workspace effect was replaced before these requests finished.
- **120** · Updates the project list returned by the API using **setProjects**.
- **121** · If a project was open, finds its refreshed row by ID or clears the selection when it is no longer visible.
- **122** · Updates the aggregate workspace response using **setSummary**.
- **124** · Branches into Admin-only data loading, because the account list and project manager choices require that role.
- **125** · Waits for the independent operations together. Results retain input order, and a rejected request rejects the combined promise.
- **126** · Calls the HTTP client for **/users**. It passes the session token for Bearer authentication.
- **127–128** · Calls the HTTP client for **/users/managers**. It passes the session token for Bearer authentication.
- **129** · Checks the condition before carrying out this action. If the guard matches, execution returns early.
- **130** · Updates the account rows used by the Admin using **setPeople**.
- **131** · Updates active manager choices for project creation or editing using **setManagers**.
- **132** · Branches into Team Lead dashboard loading for the active projects returned to this user.
- **133** · Waits for the independent operations together. Results retain input order, and a rejected request rejects the combined promise.
- **134** · Calls the HTTP client for **/dashboard/team-lead**. It passes the session token for Bearer authentication.
- **135** · Waits for the independent operations together. Results retain input order, and a rejected request rejects the combined promise.
- **136** · Calls the HTTP client for **/projects/{project.id}/tasks**. It passes the session token for Bearer authentication.
- **137–139** · Adds each task’s project identifier and name so the Review Queue can reopen that task in its original project.
- **140** · Checks the condition before carrying out this action. If the guard matches, execution returns early.
- **141** · Updates server counts for the Lead dashboard using **setTeamLeadStats**.
- **142–143** · Updates active-project tasks enriched with project data for the Lead workspace using **setTeamLeadTasks**.
- **144** · Updates error using **setError**.
- **145** · Catches the failed operation so the screen can display feedback or clean up.
- **146** · Updates error using **setError**.
- **147** · Runs cleanup after the asynchronous operation succeeds or fails.
- **148–151** · Updates whether initial workspace data is loading using **setLoading**. Turns the flag off.
- **152** · Returns the result of this block to its caller or to React.
- **153** · Changes to the reload counter, role, token or feedback callback cause the workspace effect to resynchronize.

#### Project loader · 154–175

Fetch details, tasks, teams, statistics and eligible staff concurrently. Store each response in state. Skip Admin task and team reads.

- **155** · Starts a React effect. The effect runs after render and runs again when its dependency values change. Returning cleanup prevents the old effect from surviving a dependency change or unmount.
- **156** · Checks the condition before carrying out this action. If the guard matches, execution returns early.
- **157** · Computes **active** for active.
- **158** · Computes **projectPath** for project path.
- **159–160** · Waits for the independent operations together. Results retain input order, and a rejected request rejects the combined promise.
- **161** · Calls the HTTP client for **{projectPath}/tasks**. It passes the session token for Bearer authentication.
- **162** · Requests counts for the selected project in parallel with the detail load.
- **163** · Calls the HTTP client for **{projectPath}/teams**. It passes the session token for Bearer authentication.
- **164** · Calls the HTTP client for **{projectPath}/teams/available-people**. It passes the session token for Bearer authentication.
- **165** · Continues the **Project loader** operation. It uses the successful result of the promise.
- **166** · Checks the condition before carrying out this action. If the guard matches, execution returns early.
- **167** · Stores the selected project detail including its roster returned by the API.
- **168** · Updates the selected project’s task rows using **setTasks**.
- **169** · Updates the selected project’s aggregate counts using **setProjectStats**.
- **170** · Updates the current project’s team data using **setProjectTeams**.
- **171** · Stores the eligible staffing choices returned to the Manager.
- **172** · Associates the loaded detail with this project ID so the display avoids combining old data with a new selection.
- **173** · Continues the **Project loader** operation. It handles a rejected promise.
- **174–175** · Updates error using **setError**.

#### History loader · 176–208

Takes a showError boolean. Serializes history fetches within an effect, passes an AbortSignal and associates rows with a project. The timer calls it in a visible tab and cleanup clears the timer and aborts.

- **176** · Returns the result of this block to its caller or to React.
- **177** · Ends the hook and lists the values React compares on later renders before rerunning it.
- **179** · Starts a React effect. The effect runs after render and runs again when its dependency values change. Returning cleanup prevents the old effect from surviving a dependency change or unmount.
- **180** · Skips the project history effect where there is no token or project, and on the Admin project view.
- **181** · Creates a cancellation controller. The effect supplies its signal to fetch and aborts stale work in cleanup.
- **182** · Computes **loadingHistory** for loading history.
- **184** · Declares **loadHistory**. Fetches the selected project’s activity and guards concurrent requests.
- **185** · Avoids starting a second history request while one is already running.
- **186** · Assigns the new value to **loadingHistory**.
- **187** · Runs the request or operation inside a block that can catch failures.
- **188** · Calls the HTTP client for **/projects/{selectedProjectId}/history**. The surrounding action supplies the request options and handles the result.
- **189–190** · Provides the **token** field or option for the surrounding object.
- **191** · Stores the history together with the project ID after checking the request has not been aborted.
- **192** · Catches the failed operation so the screen can display feedback or clean up.
- **193** · Updates error using **setError**.
- **194** · Runs cleanup after the asynchronous operation succeeds or fails.
- **195–199** · Assigns the new value to **loadingHistory**.
- **200** · Computes **timer** for timer. It runs the callback periodically.
- **201** · While the tab is visible, repeats the history fetch on the timer without showing ordinary polling errors.
- **202** · Uses the configured interval to poll activity while the page is visible.
- **203** · Returns the result of this block to its caller or to React.
- **204** · It cancels the pending request.
- **205–206** · It stops the periodic callback.
- **207** · Ends the hook and lists the values React compares on later renders before rerunning it.

#### Derived search and event handlers · 209–267

The search uses useMemo and checks name, Manager and status. Callbacks coordinate session clearing, requests and navigation.

- **209** · Computes derived data and keeps the computed result until the listed dependencies change.
- **210** · Computes **query** for query. It strips whitespace from the ends, then normalizes text for a lowercase comparison.
- **211** · Checks the condition before carrying out this action. If the guard matches, execution returns early.
- **212** · Returns the result of this block to its caller or to React. It keeps the items that satisfy a condition.
- **213–214** · It normalizes text for a lowercase comparison, then tests whether the value is contained.
- **215** · Ends the hook and lists the values React compares on later renders before rerunning it.
- **217** · Declares **signOut**. This reusable helper runs when its owning component or callback calls it.
- **218** · Uses browser storage that persists between page visits on this origin. It clears the named stored value.
- **219** · Uses browser storage that persists between page visits on this origin. It clears the named stored value.
- **220** · Updates the signed-in user and token using **setSession**. Clears its value.
- **221** · Updates the project currently open using **setSelectedProject**. Clears its value.
- **222** · Updates the task opened in the details modal using **setSelectedTaskId**. Clears its value.
- **223** · Updates the ID associated with the completed project load using **setProjectLoadedId**. Clears its value.
- **224** · Updates activity entries linked to the selected project using **setHistory**. Clears its value.
- **225** · Updates the project list returned by the API using **setProjects**. Resets the collection to an empty list.
- **226** · Updates the aggregate workspace response using **setSummary**. Clears its value.
- **227** · Updates the account rows used by the Admin using **setPeople**. Resets the collection to an empty list.
- **228** · Updates whether initial workspace data is loading using **setLoading**. Turns the flag on.
- **229** · Updates the kind of form dialog shown using **setModal**.
- **230** · Updates action error using **setActionError**.
- **231** · Updates error using **setError**.
- **232** · Updates notice using **setNotice**.
- **233–234** · Updates the selected navigation screen using **setPage**.
- **236** · Declares **perform**. This reusable helper runs when its owning component or callback calls it.
- **237** · Updates whether a shared write is running using **setBusy**. Turns the flag on.
- **238** · Updates error using **setError**.
- **239** · Updates action error using **setActionError**.
- **240** · Updates notice using **setNotice**.
- **241–242** · Runs the request or operation inside a block that can catch failures.
- **243** · Uses the successful mutation result to display the success notice.
- **244** · Updates the kind of form dialog shown using **setModal**.
- **245** · Increments the revision counter, which is a dependency of the fetch effects, causing them to load updated rows.
- **246** · Returns the result of this block to its caller or to React.
- **247** · Catches the failed operation so the screen can display feedback or clean up.
- **248** · Updates action error using **setActionError**.
- **249** · Returns the result of this block to its caller or to React.
- **250** · Runs cleanup after the asynchronous operation succeeds or fails.
- **251–253** · Updates whether a shared write is running using **setBusy**. Turns the flag off.
- **255** · Declares **openTeamTask**. This reusable helper runs when its owning component or callback calls it.
- **256** · Computes **project** for project. It looks up the first matching item.
- **257** · Checks the condition before carrying out this action. If the guard matches, execution returns early.
- **258** · Updates the selected navigation screen using **setPage**.
- **259** · Updates the project currently open using **setSelectedProject**.
- **260–261** · Updates the task opened in the details modal using **setSelectedTaskId**.
- **263** · Declares **openProfile**. This reusable helper runs when its owning component or callback calls it.
- **264** · Updates the project currently open using **setSelectedProject**. Clears its value.
- **265** · Updates the task opened in the details modal using **setSelectedTaskId**. Clears its value.
- **266–267** · Updates the selected navigation screen using **setPage**.

#### Session gate and shell · 268–347

Missing session renders LoginScreen. The workspace selects navigation and renders role-specific controls.

- **269** · Uses the absence of a session to decide whether to show LoginScreen instead of the workspace.
- **270** · Renders **LoginScreen**.
- **271** · Persists the full login response as the browser’s current session. The application uses this value for later Bearer headers.
- **272** · Updates the signed-in user and token using **setSession**.
- **273–275** · Updates the selected navigation screen using **setPage**.
- **277–285** · Computes **navItems** for nav items.
- **286–287** · Continues the **Session gate and shell** operation.
- **289–290** · Returns the result of this block to its caller or to React.
- **291** · Provides the **error** field or option for the surrounding object.
- **292–293** · Updates action error using **setActionError**.
- **294** · Renders a layout wrapper with **app-shell** styling.
- **295** · Renders **aside**.
- **296** · Renders **a** with **brand** styling. It prevents the browser from performing its default action.
- **297** · Renders short inline content with **brand-mark** styling.
- **298–299** · Renders short inline content.
- **300** · Renders a layout wrapper with **workspace-label** styling.
- **301** · Renders **nav** with **side-nav** styling.
- **302** · Continues the **Session gate and shell** operation. It transforms each item into a new value or rendered row.
- **303** · Renders an actionable button. The controls or list identity depend on **item.label**.
- **304–306** · Renders short inline content with **nav-icon** styling. The displayed or conditional data depend on **item.icon**, **item.label**.
- **307** · Renders an actionable button with **nav-item** styling. Events invoke **signOut**. The displayed or conditional data depend on **signOut**.
- **308–310** · Renders short inline content with **nav-icon** styling.
- **311** · Renders a layout wrapper with **sidebar-bottom** styling.
- **312** · Renders **AccountMenu**. The displayed or conditional data depend on **displayName**, **role**, **openProfile**, **signOut**.
- **313–315** · Renders an actionable button with **signout-icon** styling. Events invoke **signOut**. The displayed or conditional data depend on **signOut**.
- **317** · Renders **main** with **main-content** styling.
- **318** · Renders **header** with **topbar** styling.
- **319** · Renders a layout wrapper with **breadcrumbs** styling.
- **320** · Renders short inline content with **crumb-slash** styling.
- **321–322** · Renders an emphasized value. The displayed or conditional data depend on **selectedProject**.
- **323** · Renders a layout wrapper with **topbar-actions** styling.
- **324** · Renders short inline content with **today-label** styling.
- **325–327** · Renders **AccountMenu**. The displayed or conditional data depend on **displayName**, **role**, **openProfile**, **signOut**.
- **329** · Renders a layout wrapper with **page-content** styling.
- **330** · Renders a layout wrapper, short inline content, an actionable button with **alert** styling.
- **331** · Renders a layout wrapper, short inline content, an actionable button with **alert** styling. Events invoke **setNotice**. The displayed or conditional data depend on **notice**.
- **332–335** · Renders a layout wrapper, short inline content with **loading-state** styling. The displayed or conditional data depend on **loading**.
- **336** · Assigns the new value to **key**.
- **337** · Assigns the new value to **project**.
- **338** · Assigns the new value to **detail**.
- **339** · Assigns the new value to **tasks**.
- **340** · Assigns the new value to **stats**.
- **341** · Assigns the new value to **history**.
- **342** · Assigns the new value to **projectLoading**.
- **343** · Assigns the new value to **people**. It keeps the items that satisfy a condition.
- **344** · Assigns the new value to **session**.
- **345** · Assigns the new value to **managers**.
- **346** · Assigns the new value to **teamLeads**. It keeps the items that satisfy a condition.
- **347** · Assigns the new value to **teams**.

#### Project panels and write handlers · 348–481

API mutations are passed as props. perform displays feedback and triggers the reload effects.

- **348** · Assigns the new value to **selectedTask**. It looks up the first matching item.
- **349** · Assigns the new value to **role**.
- **350** · Assigns the new value to **busy**.
- **351** · Updates the project currently open using **setSelectedProject**. Clears its value.
- **352** · Assigns the new value to **canEditProject**.
- **353** · Updates the kind of form dialog shown using **setModal**.
- **354** · Updates the kind of form dialog shown using **setModal**.
- **355** · Updates the kind of form dialog shown using **setModal**.
- **356** · Updates the kind of form dialog shown using **setModal**.
- **357** · Assigns the new value to **onOpenTask**.
- **358** · Updates the task opened in the details modal using **setSelectedTaskId**. Clears its value.
- **359** · Calls the HTTP client for **/projects/{selectedProject.id}/members/bulk**. The surrounding action supplies the request options and handles the result.
- **360–361** · Provides the **token** field or option for the surrounding object.
- **362** · Calls the HTTP client for **/projects/{selectedProject.id}/members/{userId}**. The surrounding action supplies the request options and handles the result.
- **363–364** · Provides the **token** field or option for the surrounding object.
- **365** · Calls the HTTP client for **/projects/{selectedProject.id}/tasks**. The surrounding action supplies the request options and handles the result.
- **366–367** · Sends the TaskForm result as JSON to the selected project task route.
- **368** · Calls the HTTP client for **/projects/{selectedProject.id}/teams**. The surrounding action supplies the request options and handles the result.
- **369–370** · Sends the team roster and optional resources using FormData and POST.
- **371** · Calls the HTTP client for **/projects/{selectedProject.id}/teams/{teamId}**. The surrounding action supplies the request options and handles the result.
- **372–373** · Sends the updated team roster and optional resources using FormData and PUT.
- **374** · Calls the HTTP client for **/projects/{selectedProject.id}**. The surrounding action supplies the request options and handles the result.
- **375–376** · Provides the **token** field or option for the surrounding object.
- **377** · Calls the HTTP client for **/projects/{selectedProject.id}/tasks/{taskId}/status**. The surrounding action supplies the request options and handles the result.
- **378–379** · Sends the chosen task status in the body of the existing task’s status request.
- **380** · Calls the HTTP client for **/projects/{selectedProject.id}/tasks/{taskId}/review**. The surrounding action supplies the request options and handles the result.
- **381–382** · Sends the reviewer’s approval flag to the task review endpoint so the server owns the state transition.
- **383** · Assigns the new value to **onUploadTaskFile**.
- **384** · Creates the multipart request body for form fields, repeated identifiers and file data.
- **385** · It adds a field to the multipart body.
- **386** · It adds a field to the multipart body.
- **387** · Calls the HTTP client for **/projects/{selectedProject.id}/files**. The surrounding action supplies the request options and handles the result.
- **388–390** · Provides the **token** field or option for the surrounding object.
- **391** · Calls the HTTP client for **/projects/{selectedProject.id}/files/{file.id}/download**. The returned file is downloaded in the browser.
- **392** · Assigns the new value to **editProjectModal**.
- **393** · Assigns the new value to **taskModal**.
- **394** · Assigns the new value to **teamModal**.
- **395** · Assigns the new value to **memberModal**.
- **396–399** · Updates the kind of form dialog shown using **setModal**.
- **400** · Assigns the new value to **summary**.
- **401** · Assigns the new value to **projects**.
- **402** · Assigns the new value to **role**.
- **403** · Updates the project currently open using **setSelectedProject**.
- **404–407** · Assigns the new value to **onNavigate**.
- **408** · Assigns the new value to **stats**.
- **409** · Assigns the new value to **projects**.
- **410** · Assigns the new value to **tasks**.
- **411** · Assigns the new value to **userId**.
- **412** · Updates the project currently open using **setSelectedProject**.
- **413–416** · Assigns the new value to **onOpenTask**.
- **417** · Assigns the new value to **projects**.
- **418** · Assigns the new value to **search**.
- **419** · Assigns the new value to **onSearch**.
- **420** · Assigns the new value to **onOpenProject**.
- **421** · Assigns the new value to **canCreate**.
- **422** · Updates the kind of form dialog shown using **setModal**.
- **423** · Assigns the new value to **projectModal**.
- **424** · Assigns the new value to **managers**.
- **425** · Assigns the new value to **busy**.
- **426** · Updates the kind of form dialog shown using **setModal**.
- **427** · Calls the HTTP client for **/projects**. The surrounding action supplies the request options and handles the result.
- **428–432** · Provides the **token** field or option for the surrounding object.
- **433** · Assigns the new value to **tasks**. It keeps the items that satisfy a condition.
- **434–436** · Assigns the new value to **onOpenTask**.
- **437–439** · Renders **ProfilePage**. The displayed or conditional data depend on **session**, **displayName**.
- **440** · Assigns the new value to **people**.
- **441** · Updates the kind of form dialog shown using **setModal**.
- **442** · Assigns the new value to **userModal**.
- **443** · Assigns the new value to **busy**.
- **444** · Updates the kind of form dialog shown using **setModal**.
- **445** · Calls the HTTP client for **/users**. The surrounding action supplies the request options and handles the result.
- **446–447** · Provides the **token** field or option for the surrounding object.
- **448** · Updates the account selected for editing using **setEditingPerson**.
- **449** · Assigns the new value to **editingPerson**.
- **450** · Updates the account selected for editing using **setEditingPerson**. Clears its value.
- **451** · Calls the HTTP client for **/users/{id}**. The surrounding action supplies the request options and handles the result.
- **452** · Provides the **token** field or option for the surrounding object.
- **453** · Updates the account selected for editing using **setEditingPerson**. Clears its value. It uses the successful result of the promise.
- **454** · Calls the HTTP client for **/users/{person.id}**. The surrounding action supplies the request options and handles the result.
- **455** · Sends the same account update shape with the active flag toggled. The server still validates account role and existing responsibilities.
- **456** · Provides the **method** field or option for the surrounding object.
- **457** · Provides the **body** field or option for the surrounding object.
- **458** · Provides the **fullName** field or option for the surrounding object.
- **459** · Provides the **role** field or option for the surrounding object.
- **460** · Provides the **designation** field or option for the surrounding object.
- **461** · Provides the **isActive** field or option for the surrounding object.
- **462–467** · Provides the **newPassword** field or option for the surrounding object.
- **468** · Assigns the new value to **summary**.
- **469** · Assigns the new value to **projects**.
- **470** · Assigns the new value to **role**.
- **471** · Updates the project currently open using **setSelectedProject**.
- **472–480** · Assigns the new value to **onNavigate**.

#### LoginScreen · 482–521

Receives onLogin and returns a controlled credentials form. The submit handler calls POST /auth/login and hands LoginResult upward, while errors and progress update local state.

- **482** · Declares **LoginScreen**. React calls this component with its inputs and renders the JSX it returns.
- **483** · Keeps the value from the email input in **email**. The **setEmail** setter schedules a render.
- **484–485** · Keeps the value from the password input in **password**. The **setPassword** setter schedules a render.
- **486** · Keeps whether a shared write is running in **busy**. The **setBusy** setter schedules a render.
- **488** · Declares **submit**. Runs the current form’s validation and delegates the submission.
- **489** · Keeps the browser from navigating or reloading on form submit so React can perform the request.
- **490** · Updates whether a shared write is running using **setBusy**. Turns the flag on.
- **491** · Updates error using **setError**.
- **492** · Runs the request or operation inside a block that can catch failures.
- **493–494** · Calls the HTTP client for **/auth/login**. The surrounding action supplies the request options and handles the result.
- **495** · Catches the failed operation so the screen can display feedback or clean up.
- **496** · Updates error using **setError**.
- **497** · Runs cleanup after the asynchronous operation succeeds or fails.
- **498–500** · Updates whether a shared write is running using **setBusy**. Turns the flag off.
- **502** · Returns the result of this block to its caller or to React.
- **503** · Renders **main** with **login-page** styling.
- **504** · Renders a layout wrapper, short inline content with **login-brand** styling.
- **505** · Renders a grouped section of this screen with **login-card** styling.
- **506** · Renders a layout wrapper with **eyebrow** styling.
- **507** · Renders the page heading.
- **508** · Renders descriptive text with **login-subtitle** styling.
- **509** · Renders a layout wrapper with **alert** styling. The displayed or conditional data depend on **error**.
- **510** · Renders a form that gathers and submits input with **form-stack** styling. Events invoke **submit**. The displayed or conditional data depend on **submit**.
- **511** · Renders a label associated with a control, an input control. The controls or list identity depend on **email**.
- **512** · Renders a label associated with a control, an input control. The controls or list identity depend on **password**.
- **513–514** · Renders an actionable button, short inline content with **button** styling. The controls or list identity depend on **busy**.
- **515–516** · Renders descriptive text with **login-footnote** styling.
- **517–520** · Renders descriptive text with **login-copyright** styling.

#### Overview · 522–565

Receives summaries, projects, role and navigation callbacks. Counts active projects, averages listed project progress, sorts recent projects and renders the summary and work panels.

- **522** · Declares **Overview**. React calls this component with its inputs and renders the JSX it returns.
- **523** · Computes **active** for active. It keeps the items that satisfy a condition.
- **524** · Computes **progress** for progress. It combines the items into one result.
- **525** · Computes **recent** for recent. It orders the items, then takes a portion of the list or string.
- **526** · Computes **taskCounts** for task counts.
- **527** · Computes **totalTasks** for total tasks. It combines the items into one result.
- **528** · Computes **reviewTasks** for review tasks. It looks up the first matching item.
- **529** · Computes **heading** for heading.
- **530–534** · Computes **subtitle** for subtitle.
- **536–537** · Returns the result of this block to its caller or to React.
- **538** · Renders a layout wrapper with **page-heading** styling.
- **539** · Renders a layout wrapper, the page heading, descriptive text with **eyebrow** styling. The displayed or conditional data depend on **heading**, **subtitle**.
- **540–541** · Renders an actionable button, short inline content with **button** styling. Events invoke **onNavigate**.
- **542** · Renders a grouped section of this screen.
- **543** · Renders **StatCard**. The controls or list identity depend on **projects.length**. The displayed or conditional data depend on **active**.
- **544** · Renders **StatCard**. The controls or list identity depend on **role**. It looks up the first matching item.
- **545** · Renders **StatCard**. The controls or list identity depend on **summary**.
- **546** · Renders **StatCard**. The displayed or conditional data depend on **progress**.
- **547–548** · Renders **StatCard**. The controls or list identity depend on **reviewTasks**.
- **549** · Renders a grouped section of this screen with **content-grid** styling.
- **550** · Renders a layout wrapper with **panel** styling.
- **551** · Renders a layout wrapper, a section heading, descriptive text, an actionable button, short inline content with **panel-heading** styling. Events invoke **onNavigate**.
- **552–553** · Renders a layout wrapper, **ProjectRow**, **EmptyState** with **project-list** styling. Events invoke **onOpenProject**. The controls or list identity depend on **project.id**. The displayed or conditional data depend on **recent.length**, **recent**, **project**. It transforms each item into a new value or rendered row.
- **554** · Renders a layout wrapper with **panel** styling.
- **555** · Renders a layout wrapper, a section heading, descriptive text, short inline content with **panel-heading** styling.
- **556** · Renders a layout wrapper, supporting metadata, short inline content with **snapshot-progress** styling. The displayed or conditional data depend on **progress**.
- **557** · Renders a layout wrapper, short inline content with **progress-track** styling. The displayed or conditional data depend on **progress**.
- **558** · Renders a layout wrapper, short inline content with **snapshot-meta** styling. The displayed or conditional data depend on **active**, **projects.length**.
- **559–564** · Renders a layout wrapper, short inline content, descriptive text with **focus-note** styling.

#### StatCard · 566–569

Receives label, value, icon, display tone and optional detail. Returns the corresponding statistic markup.

- **566** · Declares **StatCard**. React calls this component with its inputs and renders the JSX it returns.
- **567–568** · Renders **article**, a layout wrapper, short inline content, an emphasized value with **stat-card** styling. The displayed or conditional data depend on **tone**, **icon**, **label**, **value**, **detail**.

#### ProjectsPage · 570–583

Receives visible projects, a controlled search value and callbacks, plus Admin create form state. Renders project cards and the creation modal where available.

- **570** · Declares **ProjectsPage**. React calls this component with its inputs and renders the JSX it returns.
- **571–572** · Returns the result of this block to its caller or to React.
- **573** · Renders a layout wrapper with **page-heading** styling.
- **574** · Renders a layout wrapper, the page heading, descriptive text with **eyebrow** styling. The displayed or conditional data depend on **canCreate**.
- **575–576** · Renders an actionable button, short inline content with **button** styling. Events invoke **onCreate**. The displayed or conditional data depend on **canCreate**, **onCreate**.
- **577** · Renders a layout wrapper, a label associated with a control, short inline content, an input control with **toolbar** styling. The controls or list identity depend on **search**. The displayed or conditional data depend on **projects.length**.
- **578** · Renders a layout wrapper, **ProjectCard**, **EmptyState** with **projects-grid** styling. Events invoke **onOpenProject**. The controls or list identity depend on **project.id**. The displayed or conditional data depend on **projects.length**, **projects**, **project**, **search**. It transforms each item into a new value or rendered row.
- **579–582** · Renders **Modal**, **ProjectForm**. Events invoke **onCreateProject**. The displayed or conditional data depend on **projectModal**, **onCloseModal**, **managers**, **busy**, **onCreateProject**.

#### ProjectCard · 584–595

Receives project and onClick. Renders information, progress and status as an actionable card.

- **584** · Declares **ProjectCard**. React calls this component with its inputs and renders the JSX it returns.
- **585** · Returns the result of this block to its caller or to React.
- **586** · Renders an actionable button with **project-card** styling. Events invoke **onClick**. The displayed or conditional data depend on **onClick**.
- **587** · Renders a layout wrapper, short inline content, **StatusPill** with **project-card-top** styling. The controls or list identity depend on **PROJECT_STATUS**.
- **588** · Renders a smaller section heading, descriptive text with **project-card-manager** styling. The displayed or conditional data depend on **project.name**, **project.managerName**.
- **589** · Renders a layout wrapper, short inline content with **project-card-meta** styling. The displayed or conditional data depend on **project.memberCount**.
- **590** · Renders a layout wrapper, short inline content, an emphasized value with **project-progress-label** styling. The displayed or conditional data depend on **project.progress**.
- **591–594** · Renders a layout wrapper, short inline content with **progress-track** styling. The displayed or conditional data depend on **project.progress**.

#### ProjectRow · 596–607

Receives project and onClick. Renders a compact actionable project row in summary sections.

- **596** · Declares **ProjectRow**. React calls this component with its inputs and renders the JSX it returns.
- **597** · Returns the result of this block to its caller or to React.
- **598** · Renders an actionable button with **project-row** styling. Events invoke **onClick**. The displayed or conditional data depend on **onClick**.
- **599** · Renders short inline content with **project-symbol** styling.
- **600** · Renders short inline content, an emphasized value, supporting metadata with **row-project-name** styling. The displayed or conditional data depend on **project.name**, **project.managerName**.
- **601** · Renders short inline content, supporting metadata with **row-progress** styling. The displayed or conditional data depend on **project.progress**.
- **602** · Renders **StatusPill**. The controls or list identity depend on **PROJECT_STATUS**.
- **603–606** · Renders short inline content with **row-chevron** styling.

#### ProjectView · 608–681

Receives project detail, role-scoped task/team/history data and action callbacks. Derives available people and task assignees, then presents roster, team, task and activity sections and the relevant modals.

- **608–613** · Declares **ProjectView**. React calls this component with its inputs and renders the JSX it returns.
- **614** · Computes **activeProject** for active project.
- **615** · Computes **isAdmin** for is admin.
- **616** · Computes **canCreateTask** for can create task.
- **617** · Computes **canManageTeam** for can manage team.
- **618** · Builds a Set of current project membership IDs to exclude them from the available employee picker.
- **619** · Computes **availablePeople** for available people. It keeps the items that satisfy a condition.
- **620** · Combines members across visible teams, removes inactive entries and deduplicates assignees by user ID.
- **621** · Continues the **ProjectView** operation. It keeps the items that satisfy a condition.
- **622** · Continues the **ProjectView** operation. It transforms each item into a new value or rendered row.
- **624–625** · Returns the result of this block to its caller or to React.
- **626** · Renders an actionable button with **back-link** styling. Events invoke **onBack**. The displayed or conditional data depend on **onBack**.
- **627** · Renders a layout wrapper with **page-heading** styling.
- **628** · Renders a layout wrapper, the page heading, descriptive text with **eyebrow** styling. The displayed or conditional data depend on **project.name**, **detail**.
- **629–630** · Renders a layout wrapper, an actionable button, **StatusPill** with **project-heading-actions** styling. Events invoke **onEditProject**. The controls or list identity depend on **PROJECT_STATUS**. The displayed or conditional data depend on **canEditProject**, **onEditProject**.
- **631** · Renders a grouped section of this screen.
- **632** · Renders **StatCard**. The displayed or conditional data depend on **stats**.
- **633** · Renders **StatCard**. The controls or list identity depend on **stats**. The displayed or conditional data depend on **project.managerName**.
- **634** · Renders **StatCard**. The controls or list identity depend on **stats**.
- **635–636** · Renders **StatCard**. The controls or list identity depend on **project.endDate**.
- **637** · Renders a grouped section of this screen. The displayed or conditional data depend on **isAdmin**.
- **638–639** · Renders a layout wrapper. The displayed or conditional data depend on **isAdmin**.
- **640** · Renders a layout wrapper, a section heading, an actionable button, short inline content with **panel-heading** styling. Events invoke **onAddTask**. The controls or list identity depend on **projectLoading**. The displayed or conditional data depend on **canCreateTask**, **onAddTask**.
- **641–642** · Renders a layout wrapper, short inline content, **ProjectTaskList** with **loading-state** styling. The displayed or conditional data depend on **projectLoading**, **tasks**, **canCreateTask**, **onOpenTask**.
- **643** · Renders a layout wrapper with **team-section** styling.
- **644** · Renders a layout wrapper with **subheading** styling.
- **645** · Renders a smaller section heading, short inline content. The displayed or conditional data depend on **detail**.
- **646–647** · Renders an actionable button with **text-button** styling. Events invoke **onAddMember**. The controls or list identity depend on **projectLoading**. The displayed or conditional data depend on **canManageTeam**, **onAddMember**.
- **648–649** · Renders a layout wrapper, short inline content, an emphasized value, supporting metadata, an actionable button, descriptive text with **member-list** styling. Events invoke **onRemoveMember**. The controls or list identity depend on **member.userId**. The displayed or conditional data depend on **detail**, **detail.members**, **member.fullName**, **canManageTeam**. It transforms each item into a new value or rendered row.
- **650** · Renders a layout wrapper with **team-section** styling.
- **651** · Renders a layout wrapper, a smaller section heading, short inline content, an actionable button with **subheading** styling. Events invoke **onAddTeam**. The controls or list identity depend on **projectLoading**. The displayed or conditional data depend on **teams.length**, **canManageTeam**, **onAddTeam**.
- **652–654** · Renders a layout wrapper, **TeamSummaryCard**, descriptive text with **team-card-list** styling. The controls or list identity depend on **team.id**. The displayed or conditional data depend on **teams.length**, **teams**, **team**, **canManageTeam**, **people**, **teamLeads**, **busy**, **onUpdateTeam**, **onDownloadTaskFile**. It transforms each item into a new value or rendered row.
- **655** · Renders a layout wrapper, a section heading, descriptive text with **panel** styling.
- **656–658** · Renders a layout wrapper, short inline content, descriptive text, supporting metadata, **EmptyState** with **activity-list** styling. The controls or list identity depend on **item.id**. The displayed or conditional data depend on **history.length**, **item.action**, **item.performedBy**. It takes a portion of the list or string, then transforms each item into a new value or rendered row.
- **659** · Renders **Modal**, **TaskForm**. Events invoke **onCreateTask**. The displayed or conditional data depend on **taskModal**, **onCloseModal**, **taskAssignees**, **session**, **busy**, **onCreateTask**.
- **660** · Renders **Modal**, **TeamForm**. Events invoke **onCreateTeam**. The displayed or conditional data depend on **teamModal**, **onCloseModal**, **people**, **teamLeads**, **busy**, **onCreateTeam**.
- **661** · Renders **Modal**, **MemberForm**. Events invoke **onAddMemberToProject**. The displayed or conditional data depend on **memberModal**, **onCloseModal**, **availablePeople**, **busy**, **onAddMemberToProject**.
- **662–663** · Renders **Modal**, **ProjectForm**. Events invoke **onUpdateProject**. The displayed or conditional data depend on **editProjectModal**, **onCloseModal**, **detail**, **managers**, **busy**, **onUpdateProject**.
- **664** · Assigns the new value to **key**.
- **665** · Assigns the new value to **projectId**.
- **666** · Assigns the new value to **task**.
- **667** · Assigns the new value to **session**.
- **668** · Assigns the new value to **activeProject**.
- **669** · Assigns the new value to **busy**.
- **670** · Assigns the new value to **onClose**.
- **671** · Assigns the new value to **onUpdate**.
- **672** · Assigns the new value to **onReview**.
- **673** · Assigns the new value to **onUploadFile**.
- **674–678** · Assigns the new value to **onDownloadFile**.
- **680** · Computes **EMPTY_TASK_FILTERS** for empty task filters.

#### ProjectTaskList · 682–719

Receives tasks and filter permissions. Derives distinct assignees, stores filters, applies status/date/assignee predicates and maps visible tasks to TaskRow.

- **682** · Declares **ProjectTaskList**. React calls this component with its inputs and renders the JSX it returns.
- **683** · Keeps the current task filter criteria in **filters**. The **setFilters** setter schedules a render.
- **684** · Computes **hasFilters** for has filters.
- **685** · Computes **assignees** for assignees. It transforms each item into a new value or rendered row.
- **686** · Continues the **ProjectTaskList** operation. It orders the items.
- **687** · Filters task rows only when the filter UI is enabled and at least one criterion is selected. It combines the assignee, status and date checks.
- **688** · Computes **deadline** for deadline. It takes a portion of the list or string.
- **689–693** · Returns the result of this block to its caller or to React.
- **695–696** · Declares **changeFilter**. This reusable helper runs when its owning component or callback calls it.
- **697–698** · Updates the current task filter criteria using **setFilters**.
- **700** · Returns the result of this block to its caller or to React.
- **701** · Renders a layout wrapper with **form-stack** styling. The displayed or conditional data depend on **showFilters**.
- **702** · Renders a label associated with a control, a choice list. Events invoke **changeFilter**. The controls or list identity depend on **filters.assignee**. The displayed or conditional data depend on **changeFilter**.
- **703** · Renders an option in the choice list.
- **704–705** · Renders an option in the choice list. The controls or list identity depend on **id**. The displayed or conditional data depend on **assignees**, **name**. It transforms each item into a new value or rendered row.
- **706** · Renders a label associated with a control, a choice list. Events invoke **changeFilter**. The controls or list identity depend on **filters.status**. The displayed or conditional data depend on **changeFilter**.
- **707** · Renders an option in the choice list.
- **708–709** · Renders an option in the choice list. The controls or list identity depend on **id**. The displayed or conditional data depend on **label**. It transforms each item into a new value or rendered row.
- **710** · Renders a label associated with a control, an input control. Events invoke **changeFilter**. The controls or list identity depend on **filters.from**. The displayed or conditional data depend on **changeFilter**.
- **711** · Renders a label associated with a control, an input control. Events invoke **changeFilter**. The controls or list identity depend on **filters.through**. The displayed or conditional data depend on **changeFilter**.
- **712–713** · Renders an actionable button with **text-button** styling. Events invoke **setFilters**. The displayed or conditional data depend on **hasFilters**.
- **714** · Renders a layout wrapper, **TaskRow** with **task-list** styling. The controls or list identity depend on **task.id**. The displayed or conditional data depend on **visibleTasks.length**, **visibleTasks**, **task**. It transforms each item into a new value or rendered row.
- **715** · Renders **EmptyState**.
- **716–718** · Renders **EmptyState**. The displayed or conditional data depend on **canCreateTask**.

#### TaskRow · 720–731

Receives task and onOpen. Returns a button row with assignee, deadline and status information.

- **720** · Declares **TaskRow**. React calls this component with its inputs and renders the JSX it returns.
- **721** · Returns the result of this block to its caller or to React.
- **722** · Renders an actionable button with **task-row** styling. Events invoke **onOpen**. The displayed or conditional data depend on **onOpen**.
- **723** · Renders short inline content. The displayed or conditional data depend on **task.status**.
- **724** · Renders short inline content, an emphasized value, supporting metadata with **task-copy** styling. The displayed or conditional data depend on **task.title**.
- **725** · Renders short inline content. The displayed or conditional data depend on **task.status**.
- **726** · Renders short inline content with **task-due** styling.
- **727–730** · Renders short inline content with **row-chevron** styling.

#### TeamSummaryCard · 732–761

Receives TeamDto, optional Manager edit inputs and resource callbacks. Maintains edit state, delegates save and handles file download errors.

- **732** · Declares **TeamSummaryCard**. React calls this component with its inputs and renders the JSX it returns.
- **733–734** · Keeps editing in **editing**. The **setEditing** setter schedules a render.
- **735** · Declares **save**. This reusable helper runs when its owning component or callback calls it.
- **736** · Computes **success** for success.
- **737–738** · Updates editing using **setEditing**. Turns the flag off.
- **739** · Declares **download**. This reusable helper runs when its owning component or callback calls it.
- **740** · Updates download error using **setDownloadError**.
- **741–742** · Runs the request or operation inside a block that can catch failures.
- **743** · Catches the failed operation so the screen can display feedback or clean up.
- **744–746** · Updates download error using **setDownloadError**.
- **747** · Returns the result of this block to its caller or to React.
- **748** · Renders **article** with **team-card** styling.
- **749** · Renders a layout wrapper, an emphasized value, supporting metadata, an actionable button with **team-card-heading** styling. Events invoke **setEditing**. The displayed or conditional data depend on **team.name**, **team.teamLeadName**, **canEdit**.
- **750** · Renders a layout wrapper, short inline content with **team-member-chips** styling. The controls or list identity depend on **member.userId**. The displayed or conditional data depend on **team.members**, **member.fullName**. It transforms each item into a new value or rendered row.
- **751** · Renders a layout wrapper, short inline content with **team-progress-counts** styling. The displayed or conditional data depend on **team.totalTasks**, **team.reviewTasks**, **team.completedTasks**, **team.overdueTasks**.
- **752** · Renders a layout wrapper with **task-files** styling.
- **753** · Renders an emphasized value.
- **754** · Renders a layout wrapper, short inline content, an emphasized value, an actionable button with **task-file** styling. Events invoke **download**. The controls or list identity depend on **file.id**. The displayed or conditional data depend on **team.resources**, **file.fileName**. It transforms each item into a new value or rendered row.
- **755–756** · Renders descriptive text with **form-error** styling. The displayed or conditional data depend on **downloadError**.
- **757–760** · Renders **Modal**, **TeamForm**. Events invoke **save**. The displayed or conditional data depend on **editing**, **team.name**, **team**, **people**, **teamLeads**, **busy**, **save**.

#### TeamForm · 762–795

Uses name, lead, employee ID and resource state. Combines current roster with selectable employees and invokes onSubmit with the final roster/files.

- **762** · Declares **TeamForm**. React calls this component with its inputs and renders the JSX it returns.
- **763** · Keeps name in **name**. The **setName** setter schedules a render.
- **764** · Keeps team lead id in **teamLeadId**. The **setTeamLeadId** setter schedules a render.
- **765** · Keeps the employee identifiers selected for this team in **employeeIds**. The **setEmployeeIds** setter schedules a render.
- **766–767** · Keeps resources in **resources**. The **setResources** setter schedules a render. The list starts empty.
- **768** · Computes **employees** for employees. It transforms each item into a new value or rendered row.
- **769** · Continues the **TeamForm** operation. It transforms each item into a new value or rendered row.
- **770** · Computes **leads** for leads.
- **771–772** · Checks the condition before carrying out this action.
- **773** · Declares **toggleEmployee**. This reusable helper runs when its owning component or callback calls it.
- **774–775** · Updates the employee identifiers selected for this team using **setEmployeeIds**. It tests whether the value is contained, then keeps the items that satisfy a condition.
- **776** · Declares **submit**. Runs the current form’s validation and delegates the submission.
- **777** · Keeps the browser from navigating or reloading on form submit so React can perform the request.
- **778** · Checks the condition before carrying out this action.
- **779** · Continues the **TeamForm** operation. It combines the items into one result.
- **780–782** · Updates error using **setError**.
- **783** · Updates error using **setError**.
- **784–785** · It strips whitespace from the ends.
- **786** · Renders a form that gathers and submits input with **form-stack** styling. Events invoke **submit**. The displayed or conditional data depend on **submit**.
- **787** · Renders a label associated with a control, an input control. The controls or list identity depend on **name**.
- **788** · Renders a label associated with a control, a choice list, an option in the choice list. The controls or list identity depend on **teamLeadId**, **person.id**. The displayed or conditional data depend on **leads.length**, **leads**, **person.fullName**. It transforms each item into a new value or rendered row.
- **789** · Renders a layout wrapper, short inline content, a label associated with a control, an input control, an emphasized value, supporting metadata, descriptive text with **field-label** styling. Events invoke **toggleEmployee**. The controls or list identity depend on **person.id**, **employeeIds.includes**. The displayed or conditional data depend on **employees.length**, **employees**, **person.fullName**, **person.email**. It transforms each item into a new value or rendered row, then tests whether the value is contained.
- **790** · Renders a label associated with a control, an input control. The displayed or conditional data depend on **team**.
- **791** · Renders descriptive text with **form-error** styling. The displayed or conditional data depend on **error**.
- **792–794** · Renders **FormActions**. The displayed or conditional data depend on **busy**, **team**. It strips whitespace from the ends.

#### TeamLeadDashboard · 796–822

Uses typed count fields, visible projects and enriched tasks. Includes work awaiting the lead's review and current project/task navigation. It filters out assigned-to-self review candidates.

- **796** · Declares **TeamLeadDashboard**. React calls this component with its inputs and renders the JSX it returns.
- **797–805** · Computes **cards** for cards.
- **806** · Includes waiting-review tasks in the dashboard queue only when they are assigned to someone other than the signed-in Team Lead.
- **807–808** · Returns the result of this block to its caller or to React.
- **809** · Renders a layout wrapper, the page heading, descriptive text with **page-heading** styling.
- **810** · Renders a grouped section of this screen, **StatCard** with **stat-grid** styling. The controls or list identity depend on **label**, **value**. The displayed or conditional data depend on **cards**, **icon**, **tone**. It transforms each item into a new value or rendered row.
- **811** · Renders a grouped section of this screen with **content-grid** styling.
- **812** · Renders a layout wrapper, a section heading, descriptive text with **panel** styling.
- **813–814** · Renders a layout wrapper, **ProjectRow**, **EmptyState** with **project-list** styling. Events invoke **onOpenProject**. The controls or list identity depend on **project.id**. The displayed or conditional data depend on **projects.length**, **projects**, **project**. It transforms each item into a new value or rendered row.
- **815** · Renders a layout wrapper, a section heading, descriptive text, short inline content with **panel** styling.
- **816–821** · Renders a layout wrapper, **TaskRow**, **EmptyState** with **task-list** styling. The controls or list identity depend on **task.id**. The displayed or conditional data depend on **reviewTasks.length**, **task**. It takes a portion of the list or string, then transforms each item into a new value or rendered row.

#### TeamLeadTasksPage · 823–833

Receives task rows and open callback. Shows the Team Lead's Review Queue task list and opens the selected project task.

- **823** · Declares **TeamLeadTasksPage**. React calls this component with its inputs and renders the JSX it returns.
- **824–825** · Returns the result of this block to its caller or to React.
- **826** · Renders a layout wrapper, the page heading with **page-heading** styling.
- **827** · Renders a layout wrapper with **panel** styling.
- **828–832** · Renders **TaskRow**, **EmptyState**. The controls or list identity depend on **task.id**. The displayed or conditional data depend on **tasks.length**, **task**. It transforms each item into a new value or rendered row.

#### AccountMenu · 834–870

Receives display name, role, profile and logout callbacks. Tracks whether its menu is open and attaches event handlers for closure.

- **834** · Declares **AccountMenu**. React calls this component with its inputs and renders the JSX it returns.
- **835** · Keeps whether a menu or edit panel is expanded in **open**. The **setOpen** setter schedules a render.
- **836** · **menu** persists the corresponding DOM reference between renders without causing a render when it changes.
- **837** · **trigger** persists the corresponding DOM reference between renders without causing a render when it changes.
- **838** · Creates an ID that links the dialog to its title for accessibility.
- **840** · Starts a React effect. The effect runs after render and runs again when its dependency values change. Returning cleanup prevents the old effect from surviving a dependency change or unmount.
- **841** · Checks the condition before carrying out this action. If the guard matches, execution returns early.
- **842** · Declares **dismiss**. Closes the account menu when the pointer event occurs outside the trigger and menu.
- **843–844** · Updates whether a menu or edit panel is expanded using **setOpen**. Turns the flag off.
- **845** · It subscribes to the browser event.
- **846** · Returns the result of this block to its caller or to React. It removes the previous subscription.
- **847** · Ends the hook and lists the values React compares on later renders before rerunning it.
- **849** · Declares **handleEscape**. This reusable helper runs when its owning component or callback calls it.
- **850** · Checks the condition before carrying out this action. If the guard matches, execution returns early.
- **851** · Updates whether a menu or edit panel is expanded using **setOpen**. Turns the flag off.
- **852–853** · It moves keyboard focus to the element.
- **855** · Returns the result of this block to its caller or to React.
- **856–858** · Updates whether a menu or edit panel is expanded using **setOpen**. Turns the flag off.
- **859** · Updates whether a menu or edit panel is expanded using **setOpen**.
- **860** · Renders short inline content with **avatar** styling. The displayed or conditional data depend on **sidebar**.
- **861–863** · Renders short inline content, an emphasized value, supporting metadata with **profile-text** styling. The displayed or conditional data depend on **displayName**.
- **864** · Renders a layout wrapper with **account-options** styling. The displayed or conditional data depend on **open**, **menuId**.
- **865** · Renders an actionable button.
- **866–869** · Renders an actionable button.

#### ProfilePage · 871–933

Reads the current profile using AbortController. Holds password input state, feedback and busy state. It renders profile data and credential change controls.

- **871** · Declares **ProfilePage**. React calls this component with its inputs and renders the JSX it returns.
- **872** · Keeps whether a shared write is running in **busy**. The **setBusy** setter schedules a render.
- **873–875** · Keeps profile in **profile**. The **setProfile** setter schedules a render. This starts without data.
- **877** · Starts a React effect. The effect runs after render and runs again when its dependency values change. Returning cleanup prevents the old effect from surviving a dependency change or unmount.
- **878** · Creates a cancellation controller. The effect supplies its signal to fetch and aborts stale work in cleanup.
- **879** · Calls the HTTP client for **/auth/profile**. It passes the session token for Bearer authentication.
- **880** · Updates profile using **setProfile**. It uses the successful result of the promise.
- **881** · Updates error using **setError**. It handles a rejected promise.
- **882** · Returns the result of this block to its caller or to React. It cancels the pending request.
- **883** · Ends the hook and lists the values React compares on later renders before rerunning it.
- **885** · Declares **changePassword**. This reusable helper runs when its owning component or callback calls it.
- **886** · Keeps the browser from navigating or reloading on form submit so React can perform the request.
- **887** · Computes **form** for the controlled fields for this form.
- **888** · Creates the multipart request body for form fields, repeated identifiers and file data.
- **889** · Updates error using **setError**.
- **890** · Updates notice using **setNotice**.
- **891** · Checks the condition before carrying out this action.
- **892–894** · Updates error using **setError**.
- **895** · Updates whether a shared write is running using **setBusy**. Turns the flag on.
- **896** · Runs the request or operation inside a block that can catch failures.
- **897–898** · Calls the HTTP client for **/auth/password**. It passes the session token for Bearer authentication.
- **899** · Updates notice using **setNotice**.
- **900** · Catches the failed operation so the screen can display feedback or clean up.
- **901** · Updates error using **setError**.
- **902** · Runs cleanup after the asynchronous operation succeeds or fails.
- **903–905** · Updates whether a shared write is running using **setBusy**. Turns the flag off.
- **907** · Returns the result of this block to its caller or to React.
- **908** · Renders a layout wrapper, the page heading with **page-heading** styling.
- **909** · Renders a grouped section of this screen with **panel** styling.
- **910** · Renders short inline content with **avatar** styling.
- **911** · Renders a layout wrapper.
- **912** · Renders a section heading.
- **913** · Renders descriptive text. The displayed or conditional data depend on **profile**.
- **914** · Renders **dl** with **profile-details** styling.
- **915** · Renders a layout wrapper, **dt**, **dd**.
- **916–919** · Renders a layout wrapper, **dt**, **dd**. The displayed or conditional data depend on **profile**.
- **920** · Renders a grouped section of this screen with **panel** styling.
- **921** · Renders a section heading.
- **922** · Renders a form that gathers and submits input with **form-stack** styling. Events invoke **changePassword**. The displayed or conditional data depend on **changePassword**.
- **923** · Renders a label associated with a control, an input control.
- **924** · Renders a label associated with a control, an input control. The displayed or conditional data depend on **8**.
- **925** · Renders a label associated with a control, an input control.
- **926** · Renders descriptive text with **form-error** styling. The displayed or conditional data depend on **error**.
- **927** · Renders descriptive text with **alert** styling. The displayed or conditional data depend on **notice**.
- **928–932** · Renders **FormActions**. The displayed or conditional data depend on **busy**.

#### TaskDetailsModal · 934–1011

Receives task, session, project activity state and callbacks. Computes work/review availability, fetches task files and renders status transitions, file links and deliverable controls.

- **934** · Declares **TaskDetailsModal**. React calls this component with its inputs and renders the JSX it returns.
- **935–936** · Keeps the attached files or the loading sentinel in **files**. The **setFiles** setter schedules a render. This starts without data.
- **937–939** · Keeps whether the file action is in flight in **fileBusy**. The **setFileBusy** setter schedules a render.
- **940** · Computes **isManager** for is manager.
- **941** · Computes **isTeamLead** for is team lead.
- **942** · Computes **isEmployee** for is employee.
- **943** · Computes **isAssignedLead** for is assigned lead.
- **944** · Allows work controls in an active project for an Employee in this scoped task view or a lead who is the assignee.
- **945** · Shows review controls for a Manager or another eligible Team Lead only while the task is InReview in an active project.
- **947** · Starts a React effect. The effect runs after render and runs again when its dependency values change. Returning cleanup prevents the old effect from surviving a dependency change or unmount.
- **948** · Computes **active** for active.
- **949** · Calls the HTTP client for **/projects/{projectId}/files?taskId={task.id}**. It passes the session token for Bearer authentication.
- **950** · On success, stores the returned task attachment list if the request still belongs to this modal instance.
- **951** · Updates files error using **setFilesError**. It handles a rejected promise.
- **952** · Returns the result of this block to its caller or to React.
- **953** · Ends the hook and lists the values React compares on later renders before rerunning it.
- **955** · Declares **uploadFile**. This reusable helper runs when its owning component or callback calls it.
- **956** · Computes **file** for file.
- **957** · Checks the condition before carrying out this action. If the guard matches, execution returns early.
- **958** · Updates whether the file action is in flight using **setFileBusy**. Turns the flag on.
- **959** · Updates file error using **setFileError**.
- **960** · Computes **success** for success.
- **961** · Checks the condition before carrying out this action.
- **962** · Runs the request or operation inside a block that can catch failures.
- **963** · Calls the HTTP client for **/projects/{projectId}/files?taskId={task.id}**. It passes the session token for Bearer authentication.
- **964** · Updates files error using **setFilesError**.
- **965** · Catches the failed operation so the screen can display feedback or clean up.
- **966–969** · Updates files error using **setFilesError**.
- **970–971** · Updates whether the file action is in flight using **setFileBusy**. Turns the flag off.
- **973** · Declares **download**. This reusable helper runs when its owning component or callback calls it.
- **974** · Updates file error using **setFileError**.
- **975–976** · Runs the request or operation inside a block that can catch failures.
- **977** · Catches the failed operation so the screen can display feedback or clean up.
- **978–980** · Updates file error using **setFileError**.
- **982** · Returns the result of this block to its caller or to React.
- **983** · Renders **Modal**. The displayed or conditional data depend on **onClose**.
- **984** · Renders a layout wrapper with **task-detail** styling.
- **985** · Renders a layout wrapper, a smaller section heading, **StatusPill** with **task-detail-title** styling. The controls or list identity depend on **TASK_STATUS**. The displayed or conditional data depend on **task.title**.
- **986** · Renders a layout wrapper with **task-detail-meta** styling.
- **987** · Renders short inline content, an emphasized value.
- **988** · Renders short inline content, an emphasized value.
- **989** · Renders short inline content, an emphasized value. The displayed or conditional data depend on **task.startDate**.
- **990** · Renders short inline content, an emphasized value.
- **991–992** · Renders short inline content, an emphasized value. The displayed or conditional data depend on **task.teamName**.
- **993** · Renders descriptive text with **task-description** styling. The displayed or conditional data depend on **task.description**.
- **995** · Shows Start task when the role can work on the active task and the status is Todo. The click requests status 2.
- **996** · Shows Submit for review when the task is InProgress. The click requests status 4.
- **997** · Displays a pending review message and identifies the Project Manager as reviewer when the task is assigned to the Team Lead.
- **998** · Shows Approve and Return for changes buttons only for eligible reviewers and passes the corresponding boolean to the review request.
- **1000** · Renders a grouped section of this screen with **deliverables-section** styling.
- **1001** · Renders a layout wrapper, a smaller section heading, short inline content with **subheading** styling. The displayed or conditional data depend on **files**.
- **1002** · Renders descriptive text with **alert** styling. The displayed or conditional data depend on **filesError**.
- **1003** · Renders descriptive text with **alert** styling. The displayed or conditional data depend on **fileError**.
- **1004** · Switches among loading, a list of downloaded-by-button attachments and the no-deliverables message.
- **1005–1010** · Renders a label associated with a control, an input control with **file-upload** styling. Events invoke **uploadFile**. The controls or list identity depend on **fileBusy**. The displayed or conditional data depend on **activeProject**, **uploadFile**.

#### TeamPage · 1012–1026

Receives people, modal states and Admin callbacks. Filters by role and renders create/edit actions and activation toggles.

- **1012** · Declares **TeamPage**. React calls this component with its inputs and renders the JSX it returns.
- **1013** · Keeps the currently selected account-role filter in **roleFilter**. The **setRoleFilter** setter schedules a render.
- **1014** · Computes **filteredPeople** for filtered people. It keeps the items that satisfy a condition.
- **1015–1016** · Returns the result of this block to its caller or to React.
- **1017** · Renders a layout wrapper, the page heading, descriptive text, an actionable button, short inline content with **page-heading** styling. Events invoke **onCreate**. The displayed or conditional data depend on **onCreate**.
- **1018** · Renders a layout wrapper, a section heading, descriptive text, a label associated with a control, a choice list, an option in the choice list with **panel** styling. The controls or list identity depend on **roleFilter**. The displayed or conditional data depend on **filteredPeople.length**, **people.length**.
- **1019–1020** · Renders a layout wrapper, a table of records, column headings, one table row, **th**, the table data rows, **td**, short inline content, an emphasized value, supporting metadata, an actionable button with **table-wrap** styling. Events invoke **onEdit**, **onToggleActive**. The controls or list identity depend on **person.id**, **busy**. The displayed or conditional data depend on **filteredPeople**, **person.email**, **person.isActive**. It transforms each item into a new value or rendered row.
- **1021** · Renders **Modal**, **UserForm**. Events invoke **onCreateUser**. The displayed or conditional data depend on **userModal**, **onCloseModal**, **busy**, **onCreateUser**.
- **1022–1025** · Renders **Modal**, **UserForm**. The displayed or conditional data depend on **editingPerson**, **onCloseEdit**, **busy**.

#### ProjectForm · 1027–1042

Tracks fields initialized from an optional project. submit converts manager/status to numbers and supplies a payload to the parent.

- **1027** · Declares **ProjectForm**. React calls this component with its inputs and renders the JSX it returns.
- **1028** · Keeps the controlled fields for this form in **form**. The **setForm** setter schedules a render.
- **1029** · Provides the **name** field or option for the surrounding object.
- **1030** · Provides the **description** field or option for the surrounding object.
- **1031** · Provides the **startDate** field or option for the surrounding object. It takes a portion of the list or string.
- **1032** · Provides the **endDate** field or option for the surrounding object. It takes a portion of the list or string.
- **1033** · Provides the **managerId** field or option for the surrounding object. It function toString() { [native code] }.
- **1034–1035** · Provides the **status** field or option for the surrounding object.
- **1036** · Declares **submit**. Runs the current form’s validation and delegates the submission.
- **1037–1039** · Keeps the browser from navigating or reloading on form submit so React can perform the request.
- **1040–1041** · Renders a form that gathers and submits input, a label associated with a control, an input control, **textarea**, a layout wrapper, a choice list, an option in the choice list, **FormActions** with **form-stack** styling. Events invoke **submit**. The controls or list identity depend on **form.name**, **form.description**, **form.startDate**, **form.endDate**, **form.managerId**, **manager.id**, **form.status**. The displayed or conditional data depend on **submit**, **managers**, **manager.fullName**, **project**, **busy**. It transforms each item into a new value or rendered row.

#### TaskForm · 1043–1069

Tracks title, description, assignee, priority and dates. Starts with a local date, converts assignee and priority into numbers and sends the selected dates. TasksController selects a valid team when no TeamId is supplied.

- **1043** · Declares **TaskForm**. React calls this component with its inputs and renders the JSX it returns.
- **1044** · Computes **today** for today.
- **1045** · Keeps the controlled fields for this form in **form**. The **setForm** setter schedules a render.
- **1046** · Declares **submit**. Runs the current form’s validation and delegates the submission.
- **1047–1048** · Keeps the browser from navigating or reloading on form submit so React can perform the request.
- **1049** · Provides the **title** field or option for the surrounding object.
- **1050** · Provides the **description** field or option for the surrounding object.
- **1051** · Provides the **assignedToId** field or option for the surrounding object.
- **1052** · Provides the **startDate** field or option for the surrounding object.
- **1053** · Provides the **dueDate** field or option for the surrounding object.
- **1054–1056** · Provides the **priority** field or option for the surrounding object.
- **1057** · Renders a form that gathers and submits input with **form-stack** styling. Events invoke **submit**. The displayed or conditional data depend on **submit**.
- **1058** · Renders a label associated with a control, an input control. The controls or list identity depend on **form.title**.
- **1059** · Renders a label associated with a control, **textarea**. The controls or list identity depend on **form.description**.
- **1060** · Renders a label associated with a control, a choice list, an option in the choice list. The controls or list identity depend on **form.assignedToId**, **session.id**, **person.userId**. The displayed or conditional data depend on **session.fullName**, **employees**, **person.fullName**. It transforms each item into a new value or rendered row.
- **1061** · Renders a label associated with a control, a choice list, an option in the choice list. The controls or list identity depend on **form.priority**.
- **1062** · Renders a layout wrapper with **form-row** styling.
- **1063** · Renders a label associated with a control, an input control. The controls or list identity depend on **form.startDate**.
- **1064–1065** · Renders a label associated with a control, an input control. The controls or list identity depend on **form.dueDate**.
- **1066–1068** · Renders **FormActions**. The displayed or conditional data depend on **busy**.

#### UserForm · 1070–1090

Tracks identity and role data. Sends email/password for create and optional newPassword for editing, via a parent callback.

- **1070** · Declares **UserForm**. React calls this component with its inputs and renders the JSX it returns.
- **1071** · Keeps the controlled fields for this form in **form**. The **setForm** setter schedules a render.
- **1072** · Provides the **fullName** field or option for the surrounding object.
- **1073** · Provides the **email** field or option for the surrounding object.
- **1074** · Provides the **password** field or option for the surrounding object.
- **1075** · Provides the **role** field or option for the surrounding object.
- **1076** · Provides the **designation** field or option for the surrounding object.
- **1077–1078** · Provides the **isActive** field or option for the surrounding object.
- **1079** · Declares **submit**. Runs the current form’s validation and delegates the submission.
- **1080** · Keeps the browser from navigating or reloading on form submit so React can perform the request.
- **1081** · Computes **role** for role.
- **1082–1087** · Checks the condition before carrying out this action.
- **1088–1089** · Renders a form that gathers and submits input, a label associated with a control, an input control, a layout wrapper, a choice list, an option in the choice list, **FormActions** with **form-stack** styling. Events invoke **submit**. The controls or list identity depend on **form.fullName**, **form.email**, **form.role**, **form.designation**, **form.isActive**, **form.password**. The displayed or conditional data depend on **submit**, **person**, **busy**.

#### MemberForm · 1091–1112

Tracks selected available employee IDs and invokes the bulk-add callback with the final array.

- **1091** · Declares **MemberForm**. React calls this component with its inputs and renders the JSX it returns.
- **1092** · Keeps user ids in **userIds**. The **setUserIds** setter schedules a render. The list starts empty.
- **1093** · Declares **toggleUser**. This reusable helper runs when its owning component or callback calls it.
- **1094** · Updates user ids using **setUserIds**. It tests whether the value is contained.
- **1095–1097** · Continues the **MemberForm** operation. It keeps the items that satisfy a condition.
- **1098** · Declares **submit**. Runs the current form’s validation and delegates the submission.
- **1099–1100** · Renders a form that gathers and submits input with **form-stack** styling. Events invoke **submit**. The displayed or conditional data depend on **submit**.
- **1101** · Renders descriptive text with **muted-copy** styling.
- **1102** · Renders a layout wrapper with **employee-picker** styling.
- **1103** · Renders a label associated with a control with **employee-option** styling. The controls or list identity depend on **person.id**. The displayed or conditional data depend on **people**. It transforms each item into a new value or rendered row.
- **1104** · Renders an input control. Events invoke **toggleUser**. The controls or list identity depend on **userIds.includes**. It tests whether the value is contained.
- **1105–1107** · Renders short inline content, an emphasized value, supporting metadata. The displayed or conditional data depend on **person.fullName**, **person.email**.
- **1108** · Renders **FormActions**. The displayed or conditional data depend on **busy**.
- **1109–1111** · Renders descriptive text with **muted-copy** styling.

#### FormActions · 1113–1116

Receives busy and optional disabled/label props. Returns the reusable submit-button footer.

- **1113** · Declares **FormActions**. React calls this component with its inputs and renders the JSX it returns.
- **1114–1115** · Renders a layout wrapper, an actionable button with **form-actions** styling. The controls or list identity depend on **busy**.

#### Modal · 1117–1133

Receives title, close callback and JSX children. Renders the dialog and exposes the close action.

- **1117** · Declares **Modal**. React calls this component with its inputs and renders the JSX it returns.
- **1118** · Creates an ID that links the dialog to its title for accessibility.
- **1119** · Reads the nearest ActionFeedback provider to obtain dialog feedback behavior.
- **1120–1123** · Declares **close**. This reusable helper runs when its owning component or callback calls it.
- **1124** · Renders a layout wrapper with **modal-backdrop** styling.
- **1125** · Renders a grouped section of this screen with **modal-card** styling. The displayed or conditional data depend on **titleId**.
- **1126** · Renders a layout wrapper, a section heading, an actionable button with **modal-heading** styling. Events invoke **close**. The displayed or conditional data depend on **titleId**, **title**, **close**.
- **1127** · Renders descriptive text with **alert** styling. The displayed or conditional data depend on **feedback**, **feedback.error**.
- **1128–1132** · Renders a layout wrapper, short inline content, an actionable button with **alert** styling. Events invoke **feedback**. The displayed or conditional data depend on **feedback**, **feedback.notice**, **feedback.clearNotice**.

#### StatusPill · 1134–1138

Receives a displayed status value and returns a styled span whose class derives from the status text.

- **1134** · Declares **StatusPill**. React calls this component with its inputs and renders the JSX it returns.
- **1135** · Computes **className** for class name. It normalizes text for a lowercase comparison.
- **1136–1137** · Renders short inline content. The displayed or conditional data depend on **className**, **value**.

#### EmptyState · 1139–1143

Receives title and explanation. Returns fallback UI for empty lists.

- **1139** · Declares **EmptyState**. React calls this component with its inputs and renders the JSX it returns.
- **1140–1141** · Renders a layout wrapper, short inline content, an emphasized value, descriptive text with **empty-state** styling. The displayed or conditional data depend on **title**, **detail**.
- **1143** · Makes this component or configuration the default import for this file.

<a id="frontend-api-client"></a>

### frontend/src/api.js

[Open original source](../frontend/src/api.js)

Centralize HTTP requests, JSON body creation and authenticated downloads.

This is the browser’s boundary with ASP.NET Core. The same wrapper handles JSON requests and multipart uploads. A separate function handles a binary download. The C# controllers know nothing about the rendering details and the browser knows nothing about the SQL connection.

#### api · 1–31

Receives a relative endpoint path and optional fetch config with token. Adds headers as appropriate, awaits HTTP, converts non-success payloads to Error and resolves parsed JSON or an empty result for no content.

- **1** · Reads the Vite API URL override when provided, falling back to the same-origin /api proxy path.
- **3** · Declares **api**. This reusable helper runs when its owning component or callback calls it.
- **4** · Creates a mutable set of HTTP headers based on the supplied request options.
- **5** · Adds the Authorization header so ASP.NET can validate the Bearer token.
- **7** · Recognizes multipart input. The browser will supply the matching boundary automatically.
- **8–9** · The browser provides the multipart content type and its matching boundary for FormData.
- **10–13** · Labels the request body with its media type.
- **14** · Runs the request or operation inside a block that can catch failures.
- **15** · Sends the request to the configured API URL with the selected options and headers, then waits for the response.
- **16** · Catches the failed operation so the screen can display feedback or clean up.
- **17** · Checks the condition before carrying out this action.
- **18–19** · Raises an error so the promise rejects and the calling handler can report the failure.
- **20–21** · Raises an error so the promise rejects and the calling handler can report the failure.
- **22** · Checks that the HTTP response status is in the success range. The failure branch reads the body and raises an error.
- **23** · Computes **message** for message. It reads the response as text.
- **24–25** · Raises an error so the promise rejects and the calling handler can report the failure.
- **26** · Recognizes HTTP 204 as a successful response with no body and returns null.
- **28** · Computes **contentType** for content type.
- **29–30** · Returns parsed JSON when the content type is JSON, otherwise reads the response as text.

#### jsonBody · 32–35

Receives any JSON-serializable value and returns JSON.stringify(value) for fetch body.

- **32** · Declares **jsonBody**. This reusable helper runs when its owning component or callback calls it.
- **33–34** · Converts the argument to JSON text and returns it for use as an HTTP request body.

#### downloadFile · 36–51

Receives path, token and filename. Fetches with bearer auth, rejects on failure, then uses a temporary anchor and object URL to trigger a browser download.

- **36** · Declares **downloadFile**. This reusable helper runs when its owning component or callback calls it.
- **37** · Computes **headers** for headers.
- **38** · Sends the request to the configured API URL with the selected options and headers, then waits for the response.
- **39** · Checks that the HTTP response status is in the success range. The failure branch reads the body and raises an error.
- **40** · Computes **message** for message. It reads the response as text.
- **41–42** · Raises an error so the promise rejects and the calling handler can report the failure.
- **43** · Computes **url** for url. It creates a browser URL for the returned bytes, then reads the response as binary data.
- **44–46** · Computes **link** for link.
- **47–49** · It places the element in the document.
- **50–51** · It releases the temporary browser URL.

### frontend/src/index.css

[Open original source](../frontend/src/index.css)

Establish global typography, reset and shared CSS variables.

This stylesheet applies defaults to the whole site. CSS variables store reusable values, global selectors standardize sizing, and focus-visible styles show which control currently has keyboard focus.

#### Implementation · 1–41

- **1** · Imports the DM Sans and Manrope web fonts. The site has fallback font stacks if the fonts do not load.
- **3** · Targets **:root**.
- **4** · Sets font stack to **'DM Sans', 'Segoe UI', sans-serif**.
- **5** · Sets text color to **#242a37**.
- **6** · Sets background fill to **#f7f8fb**.
- **7** · Sets font synthesis to **none**.
- **8** · Sets text rendering to **optimizeLegibility**.
- **9** · Sets  webkit font smoothing to **antialiased**.
- **10** · Sets  moz osx font smoothing to **grayscale**.
- **11** · Sets font optical sizing to **auto**.
- **12** · Sets text weight to **400**.
- **14** · Sets the shared style variable **--ink** to **#242a37**.
- **15** · Sets the shared style variable **--muted** to **#8b92a2**.
- **16** · Sets the shared style variable **--line** to **#eceef3**.
- **17** · Sets the shared style variable **--purple** to **#6d63d9**.
- **18** · Sets the shared style variable **--purple-dark** to **#5b50c8**.
- **19** · Sets the shared style variable **--green** to **#2f9d79**.
- **20** · Sets the shared style variable **--surface** to **#fff**.
- **21–22** · Sets the shared style variable **--shadow** to **0 8px 26px rgba(34, 41, 58, 0.045)**.
- **24** · Targets *****. Sets whether padding and border count toward size to **border-box**.
- **26** · Targets **body**.
- **27** · Sets minimum width to **320px**.
- **28** · Sets minimum height to **100vh**.
- **29–30** · Sets outer spacing to **0**.
- **32** · Targets **button, input, select, textarea**. Sets font to **inherit**.
- **33** · Targets **button**. Sets pointer appearance to **pointer**.
- **34** · Targets **button:disabled**. Sets pointer appearance to **not-allowed**, sets transparency to **.62**.
- **35** · Targets **button:focus-visible, a:focus-visible, input:focus-visible, select:focus-visible, textarea:focus-visible**. The style identifies a keyboard-focused control.
- **36** · Sets focus outline to **3px solid rgba(109, 99, 217, .25)**.
- **37–38** · Sets outline offset to **2px**.
- **40** · Targets **h1, h2, h3, p**. Sets margin top to **0**.
- **41** · Targets **h1, h2, h3**. Sets font stack to **Manrope, 'DM Sans', sans-serif**.

### frontend/src/App.css

[Open original source](../frontend/src/App.css)

Style the workspace, cards, task rows, forms and modals.

Selectors connect a style rule to matching elements or classes in App.jsx. Flexbox arranges items along an axis, Grid distributes cards into tracks, and media queries override rules at the selected viewport sizes.

#### Shell and controls · 1–107

Fixed sidebar, sticky topbar, main content offsets and shared button treatments.

- **1** · Targets **.app-shell**. Sets layout mode to **flex**, sets minimum height to **100vh**.
- **3** · Targets **.sidebar**.
- **4** · Sets positioning method to **fixed**.
- **5** · Sets edge offsets to **0 auto 0 0**.
- **6** · Sets stacking order to **4**.
- **7** · Sets layout mode to **flex**.
- **8** · Sets width to **248px**.
- **9** · Sets direction of the flex layout to **column**.
- **10** · Sets inner spacing to **28px 17px 18px**.
- **11** · Sets border right to **1px solid var(--line)**.
- **12–13** · Sets background fill to **#fff**.
- **15** · Targets **.brand, .login-brand**.
- **16** · Sets layout mode to **inline-flex**.
- **17** · Sets cross-axis alignment to **center**.
- **18** · Sets space between items to **10px**.
- **19** · Sets text color to **var(--ink)**.
- **20** · Sets font to **800 21px Manrope, sans-serif**.
- **21** · Sets spacing between characters to **-1px**.
- **22–23** · Sets text decoration to **none**.
- **25** · Targets **.brand**. Sets inner spacing to **0 8px**.
- **26** · Targets **.brand-light**. Sets text color to **#777d8e**, sets text weight to **500**.
- **27** · Targets **.brand-mark**.
- **28** · Sets layout mode to **grid**.
- **29** · Sets width to **34px**.
- **30** · Sets height to **34px**.
- **31** · Sets alignment on both axes to **center**.
- **32** · Sets corner rounding to **11px**.
- **33** · Sets background fill to **linear-gradient(145deg, #8279ed, #6056cb)**.
- **34** · Sets shadow to **0 5px 12px rgba(109, 99, 217, .23)**.
- **35** · Sets text color to **#fff**.
- **36–37** · Sets font to **800 18px Manrope, sans-serif**.
- **39** · Targets **.workspace-label, .eyebrow**.
- **40** · Sets text color to **#a0a5b2**.
- **41** · Sets text size to **10px**.
- **42** · Sets text weight to **700**.
- **43–44** · Sets spacing between characters to **1.15px**.
- **46** · Targets **.workspace-label**. Sets outer spacing to **49px 11px 12px**.
- **47** · Targets **.side-nav**. Sets layout mode to **grid**, sets space between items to **5px**.
- **48** · Targets **.nav-item**.
- **49** · Sets layout mode to **flex**.
- **50** · Sets minimum height to **43px**.
- **51** · Sets cross-axis alignment to **center**.
- **52** · Sets space between items to **12px**.
- **53** · Sets inner spacing to **0 12px**.
- **54** · Sets border appearance to **0**.
- **55** · Sets corner rounding to **8px**.
- **56** · Sets background fill to **transparent**.
- **57** · Sets text color to **#747b8b**.
- **58** · Sets text alignment to **left**.
- **59** · Sets text size to **13px**.
- **60** · Sets text weight to **500**.
- **61–62** · Sets animated changes to **background .16s, color .16s**.
- **63** · Targets **.nav-item:hover**. The style applies when the pointer is over the matching element. Sets background fill to **#f7f7fc**, sets text color to **var(--ink)**.
- **64** · Targets **.nav-item.active**. Sets background fill to **#f0efff**, sets text color to **#5d53ca**, sets text weight to **700**.
- **65** · Targets **.nav-icon**. Sets layout mode to **inline-grid**, sets width to **19px**, sets alignment on both axes to **center**, sets text size to **17px**.
- **66** · Targets **.nav-count**. Sets layout mode to **grid**, sets width to **20px**, sets height to **20px**, sets margin left to **auto**, sets alignment on both axes to **center**, sets corner rounding to **50%**, sets background fill to **#e7e4ff**, sets text color to **#5d53ca**, sets text size to **10px**, sets text weight to **700**.
- **68** · Targets **.sidebar-bottom**. Sets layout mode to **flex**, sets cross-axis alignment to **center**, sets space between items to **6px**, sets margin top to **auto**, sets padding top to **12px**, sets border top to **1px solid var(--line)**.
- **69** · Targets **.profile-button**. Sets layout mode to **flex**, sets width to **100%**, sets cross-axis alignment to **center**, sets space between items to **10px**, sets inner spacing to **0 6px**, sets border appearance to **0**, sets background fill to **transparent**, sets text alignment to **left**.
- **70** · Targets **.avatar**. Sets layout mode to **grid**, sets width to **34px**, sets height to **34px**, sets flex item sizing to **0 0 auto**, sets alignment on both axes to **center**, sets corner rounding to **50%**, sets background fill to **#eeeaff**, sets text color to **#655bd1**, sets text size to **11px**, sets text weight to **700**.
- **71** · Targets **.profile-text**. Sets layout mode to **grid**, sets minimum width to **0**, sets space between items to **3px**.
- **72** · Targets **.profile-text strong**. Sets handling of content that extends beyond the box to **hidden**, sets text color to **#424858**, sets text size to **11px**, sets what is shown for overflowing text to **ellipsis**, sets whitespace and wrapping behavior to **nowrap**.
- **73** · Targets **.profile-text small**. Sets text color to **#969baa**, sets text size to **10px**.
- **74** · Targets **.signout-icon**. Sets margin left to **auto**, sets inner spacing to **4px 6px**, sets border appearance to **0**, sets corner rounding to **6px**, sets background fill to **transparent**, sets text color to **#6f7787**, sets text size to **18px**.
- **75** · Targets **.signout-icon:hover**. The style applies when the pointer is over the matching element. Sets background fill to **#f0efff**, sets text color to **#5d53ca**.
- **76** · Targets **.account-menu**. Sets positioning method to **relative**.
- **77** · Targets **.sidebar-account-menu**. Sets flex item sizing to **1**, sets minimum width to **0**.
- **78** · Targets **.account-options**. Sets positioning method to **absolute**, sets top offset to **calc(100% + 8px)**, sets right offset to **0**, sets stacking order to **5**, sets layout mode to **grid**, sets minimum width to **134px**, sets inner spacing to **5px**, sets border appearance to **1px solid var(--line)**, sets corner rounding to **8px**, sets background fill to **#fff**, sets shadow to **0 8px 20px #272d3a18**.
- **79** · Targets **.sidebar-account-menu .account-options**. Sets edge offsets to **auto auto calc(100% + 8px) 0**.
- **80** · Targets **.account-options button**. Sets inner spacing to **8px 10px**, sets border appearance to **0**, sets corner rounding to **5px**, sets background fill to **transparent**, sets text color to **#424858**, sets text alignment to **left**, sets whitespace and wrapping behavior to **nowrap**.
- **81** · Targets **.account-options button:hover, .account-options button:focus-visible**. The style applies when the pointer is over the matching element. Sets background fill to **#f0efff**, sets text color to **#5d53ca**.
- **82** · Targets **.nav-item.mobile-signout**. Sets layout mode to **none**.
- **84** · Targets **.main-content**. Sets width to **calc(100% - 248px)**, sets minimum width to **0**, sets margin left to **248px**.
- **85** · Targets **.topbar**. Sets positioning method to **sticky**, sets top offset to **0**, sets stacking order to **3**, sets layout mode to **flex**, sets height to **68px**, sets cross-axis alignment to **center**, sets distribution along the main axis to **space-between**, sets inner spacing to **0 42px**, sets border bottom to **1px solid var(--line)**, sets background fill to **rgba(255,255,255,.92)**, sets backdrop filter to **blur(12px)**.
- **86** · Targets **.breadcrumbs**. Sets layout mode to **flex**, sets cross-axis alignment to **center**, sets space between items to **10px**, sets text color to **#9ba1ae**, sets text size to **12px**.
- **87** · Targets **.breadcrumbs strong**. Sets text color to **#555b6a**, sets text weight to **600**.
- **88** · Targets **.crumb-slash**. Sets text color to **#c6c9d1**.
- **89** · Targets **.topbar-actions**. Sets layout mode to **flex**, sets cross-axis alignment to **center**, sets space between items to **20px**.
- **90** · Targets **.today-label**. Sets text color to **#858b99**, sets text size to **11px**.
- **91** · Targets **.avatar-small**. Sets width to **30px**, sets height to **30px**, sets text size to **10px**.
- **92** · Targets **.page-content**. Sets maximum width to **1360px**, sets outer spacing to **0 auto**, sets inner spacing to **42px**.
- **93** · Targets **.page-heading**. Sets margin bottom to **27px**.
- **94** · Targets **.page-heading h1**. Sets outer spacing to **8px 0 7px**, sets text color to **#272d3a**, sets text size to **clamp(26px, 3vw, 34px)**, sets text weight to **700**, sets spacing between characters to **-1.15px**.
- **95** · Targets **.page-heading p**. Sets outer spacing to **0**, sets text color to **#9399a8**, sets text size to **13px**.
- **96** · Targets **.heading-row**. Sets layout mode to **flex**, sets cross-axis alignment to **end**, sets distribution along the main axis to **space-between**, sets space between items to **18px**.
- **98** · Targets **.button**. Sets layout mode to **inline-flex**, sets minimum height to **40px**, sets cross-axis alignment to **center**, sets distribution along the main axis to **center**, sets space between items to **9px**, sets inner spacing to **0 16px**, sets border appearance to **1px solid transparent**, sets corner rounding to **8px**, sets text size to **12px**, sets text weight to **600**, sets animated changes to **background .15s, box-shadow .15s, transform .15s**.
- **99** · Targets **.button:hover:not(:disabled)**. The style applies when the pointer is over the matching element. Sets movement, scale or rotation to **translateY(-1px)**.
- **100** · Targets **.button-primary**. Sets background fill to **var(--purple)**, sets shadow to **0 4px 10px rgba(109, 99, 217, .17)**, sets text color to **#fff**.
- **101** · Targets **.button-primary:hover:not(:disabled)**. The style applies when the pointer is over the matching element. Sets background fill to **var(--purple-dark)**.
- **102** · Targets **.button-secondary**. Sets border color to **#e8e9ef**, sets background fill to **#fff**, sets text color to **#626878**.
- **103** · Targets **.button-secondary:hover:not(:disabled)**. The style applies when the pointer is over the matching element. Sets background fill to **#fafaff**.
- **104** · Targets **.button-small**. Sets minimum height to **34px**, sets inner spacing to **0 12px**, sets text size to **11px**.
- **105** · Targets **.text-button**. Sets inner spacing to **4px 0**, sets border appearance to **0**, sets background fill to **transparent**, sets text color to **#665bd1**, sets text size to **11px**, sets text weight to **700**.
- **106** · Targets **.text-button:hover**. The style applies when the pointer is over the matching element. Sets text color to **#4f45bd**.

#### Dashboard grid and projects · 108–164

Grid controls card columns, Flexbox aligns project rows and status pills color-code state.

- **108** · Targets **.stat-grid, .detail-stat-grid**. Sets layout mode to **grid**, sets grid column layout to **repeat(4, minmax(0, 1fr))**, sets space between items to **15px**, sets margin bottom to **22px**.
- **109** · Targets **.stat-card**. Sets layout mode to **flex**, sets minimum height to **150px**, sets direction of the flex layout to **column**, sets cross-axis alignment to **flex-start**, sets inner spacing to **17px 18px**, sets border appearance to **1px solid #eff0f4**, sets corner rounding to **12px**, sets background fill to **#fff**, sets shadow to **var(--shadow)**.
- **110** · Targets **.stat-icon**. Sets layout mode to **grid**, sets width to **31px**, sets height to **31px**, sets margin bottom to **12px**, sets alignment on both axes to **center**, sets corner rounding to **9px**, sets text size to **16px**.
- **111** · Targets **.stat-icon.blue**. Sets background fill to **#e9f2ff**, sets text color to **#4784cf**.
- **112** · Targets **.stat-icon.violet**. Sets background fill to **#f0edff**, sets text color to **#7866d6**.
- **113** · Targets **.stat-icon.green**. Sets background fill to **#e7f7f1**, sets text color to **#32a17b**.
- **114** · Targets **.stat-icon.orange**. Sets background fill to **#fff3e5**, sets text color to **#dc9847**.
- **115** · Targets **.stat-label**. Sets text color to **#8d93a2**, sets text size to **11px**.
- **116** · Targets **.stat-value**. Sets margin top to **4px**, sets text color to **#343a48**, sets font to **700 25px Manrope, sans-serif**, sets spacing between characters to **-.8px**.
- **117** · Targets **.stat-detail**. Sets margin top to **5px**, sets text color to **#a1a6b2**, sets text size to **10px**.
- **119** · Targets **.content-grid**. Sets layout mode to **grid**, sets grid column layout to **minmax(0, 1.65fr) minmax(260px, .9fr)**, sets space between items to **17px**.
- **120** · Targets **.panel**. Sets minimum width to **0**, sets border appearance to **1px solid #eff0f4**, sets corner rounding to **12px**, sets background fill to **#fff**, sets shadow to **var(--shadow)**.
- **121** · Targets **.project-panel, .focus-panel, .task-panel, .activity-panel, .project-members-panel**. Sets inner spacing to **20px**.
- **122** · Targets **.panel-heading**. Sets layout mode to **flex**, sets cross-axis alignment to **flex-start**, sets distribution along the main axis to **space-between**, sets space between items to **12px**, sets margin bottom to **19px**.
- **123** · Targets **.panel-heading h2, .table-heading h2**. Sets outer spacing to **0 0 4px**, sets text color to **#353b49**, sets text size to **15px**, sets text weight to **700**, sets spacing between characters to **-.2px**.
- **124** · Targets **.panel-heading p, .table-heading p**. Sets outer spacing to **0**, sets text color to **#a1a6b2**, sets text size to **10px**.
- **125** · Targets **.snapshot-icon**. Sets text color to **#7268db**, sets text size to **18px**.
- **126** · Targets **.project-list**. Sets layout mode to **grid**.
- **127** · Targets **.project-row**. Sets layout mode to **flex**, sets width to **100%**, sets cross-axis alignment to **center**, sets space between items to **12px**, sets inner spacing to **13px 0**, sets border appearance to **0**, sets border top to **1px solid #f1f2f5**, sets background fill to **transparent**, sets text alignment to **left**.
- **128** · Targets **.project-row:hover .row-project-name strong**. The style applies when the pointer is over the matching element. Sets text color to **#6459d1**.
- **129** · Targets **.project-symbol**. Sets layout mode to **grid**, sets width to **35px**, sets height to **35px**, sets flex item sizing to **0 0 auto**, sets alignment on both axes to **center**, sets corner rounding to **10px**, sets background fill to **#f2f0ff**, sets text color to **#786ddf**, sets text size to **15px**.
- **130** · Targets **.row-project-name**. Sets layout mode to **grid**, sets minimum width to **105px**, sets flex item sizing to **1**, sets space between items to **4px**.
- **131** · Targets **.row-project-name strong**. Sets handling of content that extends beyond the box to **hidden**, sets text color to **#454b59**, sets text size to **11px**, sets text weight to **600**, sets what is shown for overflowing text to **ellipsis**, sets whitespace and wrapping behavior to **nowrap**.
- **132** · Targets **.row-project-name small**. Sets text color to **#a0a5b0**, sets text size to **9px**.
- **133** · Targets **.row-progress**. Sets layout mode to **flex**, sets width to **95px**, sets cross-axis alignment to **center**, sets space between items to **7px**.
- **134** · Targets **.row-progress small**. Sets minimum width to **24px**, sets text color to **#878d9b**, sets text size to **9px**.
- **135** · Targets **.progress-track**. Sets layout mode to **block**, sets height to **5px**, sets handling of content that extends beyond the box to **hidden**, sets flex item sizing to **1**, sets corner rounding to **5px**, sets background fill to **#f0f1f5**.
- **136** · Targets **.progress-track > span**. Sets layout mode to **block**, sets height to **100%**, sets corner rounding to **inherit**, sets background fill to **linear-gradient(90deg, #7d73e5, #9d95f2)**, sets animated changes to **width .25s**.
- **137** · Targets **.status-pill**. Sets layout mode to **inline-flex**, sets cross-axis alignment to **center**, sets inner spacing to **5px 8px**, sets corner rounding to **20px**, sets background fill to **#f0f1f4**, sets text color to **#7e8492**, sets text size to **9px**, sets text weight to **600**, sets whitespace and wrapping behavior to **nowrap**.
- **138** · Targets **.status-pill.active, .status-pill.approved**. Sets background fill to **#e7f6ef**, sets text color to **#39966b**.
- **139** · Targets **.status-pill.completed**. Sets background fill to **#eaf1ff**, sets text color to **#5980c8**.
- **140** · Targets **.status-pill.on-hold**. Sets background fill to **#fff3e3**, sets text color to **#c1873d**.
- **141** · Targets **.status-pill.pending**. Sets background fill to **#fff3e3**, sets text color to **#c1873d**.
- **142** · Targets **.status-pill.rejected**. Sets background fill to **#fdecec**, sets text color to **#c96969**.
- **143** · Targets **.row-chevron**. Sets text color to **#b6bac4**, sets text size to **19px**.
- **144** · Targets **.snapshot-progress**. Sets layout mode to **flex**, sets cross-axis alignment to **baseline**, sets space between items to **9px**, sets outer spacing to **26px 0 16px**.
- **145** · Targets **.snapshot-value**. Sets text color to **#383e4c**, sets font to **700 38px Manrope, sans-serif**, sets spacing between characters to **-1.7px**.
- **146** · Targets **.snapshot-value small**. Sets text color to **#7167d9**, sets text size to **18px**.
- **147** · Targets **.snapshot-progress > span**. Sets text color to **#999eaa**, sets text size to **10px**.
- **148** · Targets **.focus-panel .progress-track**. Sets height to **7px**.
- **149** · Targets **.snapshot-meta**. Sets layout mode to **flex**, sets distribution along the main axis to **space-between**, sets margin top to **9px**, sets text color to **#9ca1ad**, sets text size to **9px**.
- **150** · Targets **.focus-note**. Sets layout mode to **flex**, sets space between items to **10px**, sets margin top to **28px**, sets inner spacing to **12px**, sets corner rounding to **9px**, sets background fill to **#f8f7ff**, sets text color to **#756bd7**.
- **151** · Targets **.focus-note > span**. Sets text size to **14px**.
- **152** · Targets **.focus-note p**. Sets outer spacing to **0**, sets text color to **#858a9a**, sets text size to **10px**, sets line spacing to **1.55**.
- **154** · Targets **.toolbar**. Sets layout mode to **flex**, sets cross-axis alignment to **center**, sets distribution along the main axis to **space-between**, sets outer spacing to **26px 0 15px**.
- **155** · Targets **.search-box**. Sets layout mode to **flex**, sets width to **min(340px, 100%)**, sets height to **38px**, sets cross-axis alignment to **center**, sets space between items to **8px**, sets inner spacing to **0 11px**, sets border appearance to **1px solid #e8eaf0**, sets corner rounding to **8px**, sets background fill to **#fff**, sets text color to **#999eab**.
- **156** · Targets **.search-box > span**. Sets text size to **20px**, sets movement, scale or rotation to **rotate(-20deg)**.
- **157** · Targets **.search-box input**. Sets width to **100%**, sets border appearance to **0**, sets focus outline to **0**, sets text color to **#424858**, sets text size to **11px**.
- **158** · Targets **.search-box input::placeholder**. The pseudo-element or placeholder is also styled. Sets text color to **#b1b5bf**.
- **159** · Targets **.result-count**. Sets text color to **#a1a6b2**, sets text size to **10px**.
- **160** · Targets **.projects-grid**. Sets layout mode to **grid**, sets grid column layout to **repeat(3, minmax(0, 1fr))**, sets space between items to **15px**.
- **161** · Targets **.project-card**. Sets positioning method to **relative**, sets minimum width to **0**, sets inner spacing to **18px**, sets border appearance to **1px solid #eff0f4**, sets corner rounding to **12px**, sets background fill to **#fff**, sets shadow to **var(--shadow)**, sets text alignment to **left**, sets animated changes to **transform .18s, box-shadow .18s**.
- **162** · Targets **.project-card:hover**. The style applies when the pointer is over the matching element. Sets movement, scale or rotation to **translateY(-2px)**, sets shadow to **0 11px 28px rgba(34, 41, 58, .08)**.
- **163** · Targets **.project-card-top**. Sets layout mode to **flex**, sets cross-axis alignment to **center**, sets space between items to **8px**.
- **164** · Targets **.project-card-top .card-arrow**. Sets margin left to **auto**, sets text color to **#b5bac5**, sets text size to **16px**.

#### Work and data panels · 165–236

Task states, activity rows, tables and card sections organize scoped data and actions.

- **165** · Targets **.project-card h3**. Sets handling of content that extends beyond the box to **hidden**, sets outer spacing to **16px 0 5px**, sets text color to **#363c49**, sets text size to **14px**, sets what is shown for overflowing text to **ellipsis**, sets whitespace and wrapping behavior to **nowrap**.
- **166** · Targets **.project-card-manager**. Sets handling of content that extends beyond the box to **hidden**, sets outer spacing to **0**, sets text color to **#9ba1ae**, sets text size to **10px**, sets what is shown for overflowing text to **ellipsis**, sets whitespace and wrapping behavior to **nowrap**.
- **167** · Targets **.project-card-meta**. Sets layout mode to **flex**, sets distribution along the main axis to **space-between**, sets space between items to **7px**, sets outer spacing to **19px 0**, sets text color to **#8e94a2**, sets text size to **9px**.
- **168** · Targets **.project-progress-label**. Sets layout mode to **flex**, sets distribution along the main axis to **space-between**, sets margin bottom to **7px**, sets text color to **#9298a5**, sets text size to **9px**.
- **169** · Targets **.project-progress-label strong**. Sets text color to **#5d6473**, sets text size to **10px**.
- **171** · Targets **.back-link**. Sets outer spacing to **0 0 18px**, sets inner spacing to **0**, sets border appearance to **0**, sets background fill to **transparent**, sets text color to **#7c8290**, sets text size to **11px**.
- **172** · Targets **.back-link:hover**. The style applies when the pointer is over the matching element. Sets text color to **#5d53ca**.
- **173** · Targets **.project-detail-heading**. Sets layout mode to **flex**, sets cross-axis alignment to **center**, sets distribution along the main axis to **space-between**, sets space between items to **20px**.
- **174** · Targets **.project-heading-actions**. Sets layout mode to **flex**, sets cross-axis alignment to **center**, sets space between items to **10px**.
- **175** · Targets **.detail-stat-grid**. Sets margin top to **22px**.
- **176** · Targets **.detail-grid**. Sets grid column layout to **minmax(0, 1.65fr) minmax(245px, .8fr)**.
- **177** · Targets **.task-list**. Sets border top to **1px solid #f0f1f4**.
- **178** · Targets **.task-row**. Sets layout mode to **flex**, sets minimum height to **57px**, sets cross-axis alignment to **center**, sets space between items to **10px**, sets border bottom to **1px solid #f1f2f5**.
- **179** · Targets **.task-row-button**. Sets width to **100%**, sets inner spacing to **8px 0**, sets border appearance to **0**, sets border bottom to **1px solid #f1f2f5**, sets background fill to **transparent**, sets text alignment to **left**.
- **180** · Targets **.task-row-button:hover .task-copy strong**. The style applies when the pointer is over the matching element. Sets text color to **#6459d1**.
- **181** · Targets **.task-status-dot**. Sets width to **8px**, sets height to **8px**, sets flex item sizing to **0 0 auto**, sets corner rounding to **50%**, sets background fill to **#c8cbd3**.
- **182** · Targets **.task-status-dot.status-2**. Sets background fill to **#e4a857**.
- **183** · Targets **.task-status-dot.status-3**. Sets background fill to **#42a784**.
- **184** · Targets **.task-status-dot.status-4**. Sets background fill to **#8175dc**.
- **185** · Targets **.task-copy**. Sets layout mode to **grid**, sets minimum width to **0**, sets flex item sizing to **1**, sets space between items to **3px**.
- **186** · Targets **.task-copy strong**. Sets handling of content that extends beyond the box to **hidden**, sets text color to **#4b5160**, sets text size to **11px**, sets text weight to **600**, sets what is shown for overflowing text to **ellipsis**, sets whitespace and wrapping behavior to **nowrap**.
- **187** · Targets **.task-copy small**. Sets text color to **#a0a5b1**, sets text size to **9px**.
- **188** · Targets **.task-row select**. Sets maximum width to **120px**, sets inner spacing to **6px 22px 6px 7px**, sets border appearance to **1px solid #eceef2**, sets corner rounding to **6px**, sets background fill to **#fff**, sets text color to **#777d8c**, sets text size to **9px**.
- **189** · Targets **.task-pill.status-4**. Sets background fill to **#f0edff**, sets text color to **#7065ca**.
- **190** · Targets **.task-pill.status-3**. Sets background fill to **#e7f6ef**, sets text color to **#39966b**.
- **191** · Targets **.task-due**. Sets text color to **#969baa**, sets text size to **9px**, sets whitespace and wrapping behavior to **nowrap**.
- **192** · Targets **.task-detail-title**. Sets layout mode to **flex**, sets cross-axis alignment to **flex-start**, sets distribution along the main axis to **space-between**, sets space between items to **12px**.
- **193** · Targets **.task-detail-title h3**. Sets outer spacing to **0**, sets text color to **#383e4c**, sets text size to **17px**.
- **194** · Targets **.task-detail-meta**. Sets layout mode to **grid**, sets grid column layout to **repeat(3, minmax(0, 1fr))**, sets space between items to **10px**, sets outer spacing to **17px 0**, sets inner spacing to **13px 0**, sets border top to **1px solid #f0f1f4**, sets border bottom to **1px solid #f0f1f4**.
- **195** · Targets **.task-detail-meta span**. Sets layout mode to **grid**, sets space between items to **4px**, sets text color to **#767c8a**, sets text size to **10px**.
- **196** · Targets **.task-detail-meta strong**. Sets text color to **#a0a5b1**, sets text size to **9px**, sets text weight to **500**.
- **197** · Targets **.task-action**. Sets margin bottom to **12px**.
- **198** · Targets **.review-message**. Sets outer spacing to **0 0 12px**, sets inner spacing to **10px**, sets corner rounding to **7px**, sets background fill to **#f5f3ff**, sets text color to **#7065ca**, sets text size to **10px**.
- **199** · Targets **.deliverables-section**. Sets margin top to **19px**.
- **200** · Targets **.remove-member**. Sets text color to **#b26060**.
- **201** · Targets **.checkbox-label**. Sets layout mode to **flex !important**, sets cross-axis alignment to **center**, sets space between items to **8px !important**.
- **202** · Targets **.checkbox-label input**. Sets width to **auto !important**, sets minimum height to **0 !important**.
- **203** · Targets **.team-section**. Sets margin top to **24px**.
- **204** · Targets **.admin-project-content .team-section**. Sets margin top to **0**.
- **205** · Targets **.task-filters**. Sets grid column layout to **repeat(auto-fit, minmax(124px, 1fr))**, sets margin bottom to **14px**.
- **206** · Targets **.clear-task-filters**. Sets grid column to **1 / -1**, sets justify self to **start**.
- **207** · Targets **.subheading**. Sets layout mode to **flex**, sets cross-axis alignment to **center**, sets space between items to **8px**, sets margin bottom to **12px**.
- **208** · Targets **.subheading h3**. Sets outer spacing to **0**, sets text color to **#434957**, sets text size to **12px**.
- **209** · Targets **.subheading > span**. Sets layout mode to **grid**, sets minimum width to **18px**, sets height to **18px**, sets alignment on both axes to **center**, sets corner rounding to **8px**, sets background fill to **#f0efff**, sets text color to **#6d63d9**, sets text size to **9px**.
- **210** · Targets **.member-list**. Sets layout mode to **grid**.
- **211** · Targets **.member-row**. Sets layout mode to **flex**, sets cross-axis alignment to **center**, sets space between items to **9px**, sets inner spacing to **9px 0**, sets border top to **1px solid #f1f2f5**.
- **212** · Targets **.member-row .avatar**. Sets width to **29px**, sets height to **29px**, sets text size to **9px**.
- **213** · Targets **.member-row > span:nth-child(2)**. Sets layout mode to **grid**, sets minimum width to **0**, sets flex item sizing to **1**, sets space between items to **3px**.
- **214** · Targets **.member-row strong**. Sets handling of content that extends beyond the box to **hidden**, sets text color to **#525867**, sets text size to **10px**, sets what is shown for overflowing text to **ellipsis**, sets whitespace and wrapping behavior to **nowrap**.
- **215** · Targets **.member-row small, .member-date**. Sets text color to **#a0a5b1**, sets text size to **9px**.
- **216** · Targets **.muted-copy**. Sets text color to **#a0a5b1**, sets text size to **10px**.
- **217** · Targets **.activity-list**. Sets layout mode to **grid**.
- **218** · Targets **.activity-item**. Sets layout mode to **flex**, sets space between items to **10px**, sets inner spacing to **12px 0**, sets border top to **1px solid #f1f2f5**.
- **219** · Targets **.activity-dot**. Sets width to **8px**, sets height to **8px**, sets flex item sizing to **0 0 auto**, sets margin top to **4px**, sets border appearance to **2px solid #a9a2ed**, sets corner rounding to **50%**, sets background fill to **#f1efff**.
- **220** · Targets **.activity-item p**. Sets outer spacing to **0 0 5px**, sets text color to **#5f6573**, sets text size to **10px**, sets line spacing to **1.5**.
- **221** · Targets **.activity-item small**. Sets text color to **#a2a7b2**, sets text size to **9px**.
- **223** · Targets **.table-panel**. Sets handling of content that extends beyond the box to **hidden**.
- **224** · Targets **.table-heading**. Sets inner spacing to **20px 20px 17px**.
- **225** · Targets **.table-wrap**. Sets overflow x to **auto**.
- **226** · Targets **table**. Sets width to **100%**, sets border collapse to **collapse**, sets text alignment to **left**.
- **227** · Targets **th**. Sets inner spacing to **11px 16px**, sets border top to **1px solid #f0f1f4**, sets border bottom to **1px solid #f0f1f4**, sets background fill to **#fbfbfd**, sets text color to **#9ba1ad**, sets text size to **9px**, sets text weight to **600**, sets spacing between characters to **.2px**, sets whitespace and wrapping behavior to **nowrap**.
- **228** · Targets **td**. Sets inner spacing to **13px 16px**, sets border bottom to **1px solid #f2f3f6**, sets text color to **#777d8b**, sets text size to **10px**, sets whitespace and wrapping behavior to **nowrap**.
- **229** · Targets **tbody tr:last-child td**. Sets border bottom to **0**.
- **230** · Targets **td strong**. Sets text color to **#4c5260**, sets text size to **10px**, sets text weight to **600**.
- **231** · Targets **.table-person**. Sets layout mode to **flex**, sets cross-axis alignment to **center**, sets space between items to **9px**.
- **232** · Targets **.table-person .avatar**. Sets width to **31px**, sets height to **31px**, sets text size to **9px**.
- **233** · Targets **.table-person > span:last-child**. Sets layout mode to **grid**, sets space between items to **3px**.
- **234** · Targets **.table-person small**. Sets text color to **#9da2ae**, sets text size to **9px**.
- **235** · Targets **.role-label**. Sets layout mode to **inline-flex**, sets inner spacing to **5px 8px**, sets corner rounding to **20px**, sets background fill to **#f0efff**, sets text color to **#7167d2**, sets text size to **9px**, sets text weight to **600**.
- **236** · Targets **.user-state**. Sets layout mode to **inline-flex**, sets cross-axis alignment to **center**, sets space between items to **5px**, sets text size to **9px**.

#### Forms and overlays · 237–337

Inputs share box and focus rules, and modal/backdrop styling layers the dialogs over content.

- **237** · Targets **.user-state::before**. The pseudo-element or placeholder is also styled. Sets width to **6px**, sets height to **6px**, sets corner rounding to **50%**, sets background fill to **currentColor**, sets generated content to **''**.
- **238** · Targets **.user-state.enabled**. Sets text color to **#39966b**.
- **239** · Targets **.user-state.disabled**. Sets text color to **#a1a6b0**.
- **240** · Targets **.table-actions**. Sets layout mode to **flex**, sets space between items to **9px**.
- **241** · Targets **.approve-button, .reject-button**. Sets inner spacing to **5px 8px**, sets border appearance to **0**, sets corner rounding to **5px**, sets background fill to **#e9f6ef**, sets text color to **#348b65**, sets text size to **9px**, sets text weight to **600**.
- **242** · Targets **.reject-button**. Sets background fill to **#fdf0ef**, sets text color to **#c36868**.
- **243** · Targets **.request-summary**. Sets layout mode to **flex**, sets cross-axis alignment to **center**, sets space between items to **12px**, sets margin bottom to **17px**, sets inner spacing to **15px 18px**, sets border appearance to **1px solid #f2ebdc**, sets corner rounding to **10px**, sets background fill to **#fffbf4**.
- **244** · Targets **.request-summary-icon**. Sets layout mode to **grid**, sets width to **32px**, sets height to **32px**, sets alignment on both axes to **center**, sets corner rounding to **9px**, sets background fill to **#fff1d9**, sets text color to **#cc9147**, sets text size to **16px**.
- **245** · Targets **.request-summary > div**. Sets layout mode to **grid**, sets space between items to **3px**.
- **246** · Targets **.request-summary strong**. Sets text color to **#5a5860**, sets text size to **11px**.
- **247** · Targets **.request-summary span:last-child**. Sets text color to **#9b9693**, sets text size to **9px**.
- **249** · Targets **.empty-state**. Sets layout mode to **flex**, sets minimum height to **180px**, sets direction of the flex layout to **column**, sets cross-axis alignment to **center**, sets distribution along the main axis to **center**, sets inner spacing to **25px**, sets text alignment to **center**.
- **250** · Targets **.empty-icon**. Sets layout mode to **grid**, sets width to **38px**, sets height to **38px**, sets margin bottom to **10px**, sets alignment on both axes to **center**, sets corner rounding to **12px**, sets background fill to **#f3f1ff**, sets text color to **#8278e1**, sets text size to **18px**.
- **251** · Targets **.empty-state strong**. Sets margin bottom to **5px**, sets text color to **#555b69**, sets text size to **12px**.
- **252** · Targets **.empty-state p**. Sets maximum width to **260px**, sets outer spacing to **0**, sets text color to **#9ba1ad**, sets text size to **10px**, sets line spacing to **1.5**.
- **253** · Targets **.alert**. Sets layout mode to **flex**, sets cross-axis alignment to **center**, sets distribution along the main axis to **space-between**, sets space between items to **10px**, sets margin bottom to **17px**, sets inner spacing to **10px 13px**, sets corner rounding to **8px**, sets text size to **11px**, sets line spacing to **1.4**.
- **254** · Targets **.alert-error**. Sets border appearance to **1px solid #f4d8d6**, sets background fill to **#fff6f5**, sets text color to **#aa5750**.
- **255** · Targets **.alert-success**. Sets border appearance to **1px solid #d5ecde**, sets background fill to **#f3fbf5**, sets text color to **#39805f**.
- **256** · Targets **.alert button**. Sets border appearance to **0**, sets background fill to **transparent**, sets text color to **inherit**, sets text size to **17px**.
- **257** · Targets **.loading-state**. Sets layout mode to **flex**, sets minimum height to **60vh**, sets cross-axis alignment to **center**, sets distribution along the main axis to **center**, sets space between items to **10px**, sets text color to **#9197a5**, sets text size to **12px**.
- **258** · Targets **.spinner**. Sets width to **17px**, sets height to **17px**, sets border appearance to **2px solid #e9e7fb**, sets border top color to **#776ddd**, sets corner rounding to **50%**, sets keyframe animation to **spin .7s linear infinite**.
- **259** · Defines the spinner animation so the loading indicator rotates. Sets movement, scale or rotation to **rotate(360deg)**.
- **261** · Targets **.modal-backdrop**. Sets positioning method to **fixed**, sets edge offsets to **0**, sets stacking order to **10**, sets layout mode to **grid**, sets overflow y to **auto**, sets alignment on both axes to **center**, sets inner spacing to **20px**, sets background fill to **rgba(32, 36, 49, .42)**, sets backdrop filter to **blur(3px)**.
- **262** · Targets **.page-content:has(.modal-backdrop) > :is(.page-error, .page-notice)**. Sets layout mode to **none**.
- **263** · Targets **.modal-card**. Sets width to **min(100%, 500px)**, sets maximum height to **calc(100vh - 40px)**, sets overflow y to **auto**, sets inner spacing to **23px**, sets border appearance to **1px solid #eff0f4**, sets corner rounding to **14px**, sets background fill to **#fff**, sets shadow to **0 20px 70px rgba(27, 31, 44, .2)**.
- **264** · Targets **.modal-heading**. Sets layout mode to **flex**, sets cross-axis alignment to **center**, sets distribution along the main axis to **space-between**, sets margin bottom to **20px**.
- **265** · Targets **.modal-heading h2**. Sets outer spacing to **0**, sets text color to **#373d4b**, sets text size to **18px**.
- **266** · Targets **.close-button**. Sets layout mode to **grid**, sets width to **30px**, sets height to **30px**, sets alignment on both axes to **center**, sets border appearance to **0**, sets corner rounding to **7px**, sets background fill to **#f5f5f8**, sets text color to **#7d8390**, sets text size to **19px**.
- **267** · Targets **.form-stack**. Sets layout mode to **grid**, sets space between items to **14px**.
- **268** · Targets **.form-stack label**. Sets layout mode to **grid**, sets space between items to **6px**, sets text color to **#606675**, sets text size to **10px**, sets text weight to **600**.
- **269** · Targets **.form-stack input, .form-stack select, .form-stack textarea**. Sets width to **100%**, sets minimum width to **0**, sets minimum height to **39px**, sets inner spacing to **9px 10px**, sets border appearance to **1px solid #e8eaf0**, sets corner rounding to **7px**, sets background fill to **#fff**, sets text color to **#404654**, sets text size to **11px**, sets text weight to **400**.
- **270** · Targets **.form-stack textarea**. Sets resize to **vertical**.
- **271** · Targets **.form-stack input::placeholder, .form-stack textarea::placeholder**. The pseudo-element or placeholder is also styled. Sets text color to **#b1b5c0**.
- **272** · Targets **.form-row**. Sets layout mode to **grid**, sets grid column layout to **repeat(2, minmax(0, 1fr))**, sets space between items to **12px**.
- **273** · Targets **.form-actions**. Sets layout mode to **flex**, sets distribution along the main axis to **flex-end**, sets margin top to **4px**.
- **274** · Targets **.employee-picker**. Sets layout mode to **grid**, sets maximum height to **260px**, sets space between items to **8px**, sets overflow y to **auto**.
- **275** · Targets **.employee-picker .employee-option**. Sets layout mode to **flex**, sets cross-axis alignment to **center**, sets space between items to **10px**, sets inner spacing to **10px**, sets border appearance to **1px solid #e8eaf0**, sets corner rounding to **7px**, sets pointer appearance to **pointer**.
- **276** · Targets **.employee-picker .employee-option input**. Sets width to **auto**, sets minimum height to **0**, sets flex item sizing to **0 0 auto**.
- **277** · Targets **.employee-option > span**. Sets layout mode to **grid**, sets space between items to **3px**.
- **278** · Targets **.employee-option strong**. Sets text color to **#424858**, sets text size to **11px**.
- **279** · Targets **.employee-option small**. Sets text color to **#969baa**, sets text size to **10px**, sets text weight to **400**.
- **280** · Targets **.admin-detail-stat-grid**. Sets grid column layout to **repeat(3, minmax(0, 1fr))**.
- **282** · Targets **.login-page**. Sets layout mode to **flex**, sets minimum height to **100vh**, sets direction of the flex layout to **column**, sets cross-axis alignment to **center**, sets distribution along the main axis to **center**, sets inner spacing to **35px 20px**, sets background fill to **radial-gradient(ellipse at 50% 35%, #f5f3ff 0, #f7f8fb 52%, #f5f7fb 100%)**.
- **283** · Targets **.login-brand**. Sets margin bottom to **25px**.
- **284** · Targets **.login-card**. Sets width to **min(100%, 420px)**, sets inner spacing to **35px**, sets border appearance to **1px solid #eceef4**, sets corner rounding to **15px**, sets background fill to **#fff**, sets shadow to **0 16px 50px rgba(47, 51, 72, .07)**.
- **285** · Targets **.login-card .eyebrow**. Sets text color to **#8279d8**, sets text size to **9px**.
- **286** · Targets **.login-card h1**. Sets outer spacing to **12px 0 6px**, sets text color to **#303645**, sets text size to **27px**, sets spacing between characters to **-1px**.
- **287** · Targets **.login-subtitle**. Sets margin bottom to **24px**, sets text color to **#969caa**, sets text size to **11px**.
- **288** · Targets **.login-submit**. Sets width to **100%**, sets margin top to **5px**.
- **289** · Targets **.login-submit span**. Sets margin left to **auto**, sets text size to **16px**.
- **290** · Targets **.login-footnote**. Sets outer spacing to **18px 0 0**, sets text color to **#a2a7b2**, sets text alignment to **center**, sets text size to **9px**.
- **291** · Targets **.login-copyright**. Sets outer spacing to **25px 0 0**, sets text color to **#a5aab5**, sets text size to **9px**.
- **293** · Applies the following overrides when the viewport is at most 1100px.
- **294** · Targets **.page-content**. Sets inner spacing to **32px 26px**.
- **295** · Targets **.topbar**. Sets inner spacing to **0 26px**.
- **296** · Targets **.projects-grid**. Sets grid column layout to **repeat(2, minmax(0, 1fr))**.
- **297** · Targets **.stat-grid, .detail-stat-grid**. Sets space between items to **10px**.
- **298–299** · Targets **.stat-card**. Sets inner spacing to **15px**.
- **301** · Applies the following overrides when the viewport is at most 760px.
- **302** · Targets **.sidebar**. Sets positioning method to **fixed**, sets edge offsets to **auto 0 0**, sets width to **100%**, sets height to **63px**, sets direction of the flex layout to **row**, sets cross-axis alignment to **center**, sets distribution along the main axis to **space-around**, sets inner spacing to **5px 8px**, sets border top to **1px solid var(--line)**, sets border right to **0**.
- **303** · Targets **.sidebar > .brand, .workspace-label, .sidebar-bottom**. Sets layout mode to **none**.
- **304** · Targets **.side-nav**. Sets layout mode to **flex**, sets width to **100%**, sets distribution along the main axis to **space-around**, sets space between items to **3px**.
- **305** · Targets **.nav-item.mobile-signout**. Sets layout mode to **flex**.
- **306** · Targets **.nav-item**. Sets minimum width to **64px**, sets minimum height to **48px**, sets direction of the flex layout to **column**, sets distribution along the main axis to **center**, sets space between items to **1px**, sets inner spacing to **3px 6px**, sets text size to **9px**.
- **307** · Targets **.nav-icon**. Sets height to **21px**, sets text size to **16px**.
- **308** · Targets **.nav-count**. Sets positioning method to **absolute**, sets movement, scale or rotation to **translate(17px, -12px)**, sets width to **16px**, sets height to **16px**, sets text size to **8px**.
- **309** · Targets **.main-content**. Sets width to **100%**, sets outer spacing to **0**, sets padding bottom to **63px**.
- **310** · Targets **.topbar**. Sets height to **58px**, sets inner spacing to **0 18px**.
- **311** · Targets **.page-content**. Sets inner spacing to **27px 18px**.
- **312** · Targets **.content-grid, .detail-grid**. Sets grid column layout to **1fr**.
- **313** · Targets **.focus-panel**. Sets minimum height to **0**.
- **314** · Targets **.stat-grid, .detail-stat-grid**. Sets grid column layout to **repeat(2, minmax(0, 1fr))**.
- **315** · Targets **.stat-card**. Sets minimum height to **137px**.
- **316** · Targets **.heading-row**. Sets cross-axis alignment to **flex-start**.
- **317** · Targets **.heading-row > .button**. Sets align self to **center**, sets flex item sizing to **0 0 auto**.
- **318** · Targets **.page-heading h1**. Sets text size to **27px**.
- **319** · Targets **.project-row**. Sets space between items to **8px**.
- **320** · Targets **.row-progress**. Sets width to **72px**.
- **321** · Targets **.project-row .status-pill**. Sets layout mode to **none**.
- **322–323** · Targets **.detail-stat-grid .stat-card:last-child**. Sets grid column to **span 2**.
- **325** · Applies the following overrides when the viewport is at most 480px.
- **326** · Targets **.page-content**. Sets inner spacing to **23px 13px**.
- **327** · Targets **.topbar**. Sets inner spacing to **0 13px**.
- **328** · Targets **.today-label**. Sets layout mode to **none**.
- **329** · Targets **.page-heading**. Sets margin bottom to **21px**.
- **330** · Targets **.heading-row**. Sets direction of the flex layout to **column**, sets cross-axis alignment to **stretch**.
- **331** · Targets **.heading-row > .button**. Sets align self to **flex-start**.
- **332** · Targets **.stat-grid, .detail-stat-grid**. Sets space between items to **8px**.
- **333** · Targets **.stat-card**. Sets minimum height to **132px**, sets inner spacing to **13px**.
- **334** · Targets **.projects-grid**. Sets grid column layout to **1fr**.
- **335** · Targets **.row-progress**. Sets layout mode to **none**.
- **336** · Targets **.project-panel, .focus-panel, .task-panel, .activity-panel, .project-members-panel**. Sets inner spacing to **15px**.
- **337** · Targets **.project-card-meta**. Sets text size to **9px**.

#### Responsive layout · 338–399

Media rules reduce grid columns, reflow page sections and adapt the sidebar or navigation to smaller screens.

- **338** · Targets **.project-detail-heading**. Sets cross-axis alignment to **flex-start**.
- **339** · Targets **.project-heading-actions**. Sets direction of the flex layout to **column-reverse**, sets cross-axis alignment to **flex-end**.
- **340** · Targets **.project-detail-heading > .status-pill**. Sets margin top to **12px**.
- **341** · Targets **.form-row**. Sets grid column layout to **1fr**.
- **342** · Targets **.login-card**. Sets inner spacing to **27px 22px**.
- **343** · Targets **.task-row select**. Sets maximum width to **104px**.
- **344** · Targets **.task-due**. Sets layout mode to **none**.
- **345–346** · Targets **.task-detail-meta**. Sets grid column layout to **1fr**.
- **348** · Targets **.admin-dashboard-stat-grid**. Sets grid column layout to **repeat(4, minmax(0, 1fr))**.
- **349** · Targets **.team-lead-stat-grid**. Sets grid column layout to **repeat(3, minmax(0, 1fr))**.
- **350** · Targets **.team-section .subheading > .text-button**. Sets margin left to **auto**.
- **351** · Targets **.team-card-list**. Sets layout mode to **grid**, sets space between items to **12px**.
- **352** · Targets **.team-card**. Sets inner spacing to **14px**, sets border appearance to **1px solid #eff0f4**, sets corner rounding to **9px**, sets background fill to **#fcfcfe**.
- **353** · Targets **.team-card-heading**. Sets layout mode to **flex**, sets cross-axis alignment to **flex-start**, sets distribution along the main axis to **space-between**, sets space between items to **10px**.
- **354** · Targets **.team-card-heading > div**. Sets layout mode to **grid**, sets space between items to **4px**.
- **355** · Targets **.team-card-heading strong**. Sets text color to **#454b59**, sets text size to **11px**.
- **356** · Targets **.team-card-heading small**. Sets text color to **#999eaa**, sets text size to **9px**.
- **357** · Targets **.team-member-chips**. Sets layout mode to **flex**, sets wrapping of flex items to **wrap**, sets space between items to **6px**, sets margin top to **12px**.
- **358** · Targets **.team-member-chip**. Sets inner spacing to **5px 8px**, sets corner rounding to **20px**, sets background fill to **#f0efff**, sets text color to **#7167d2**, sets text size to **9px**.
- **359** · Targets **.team-progress-counts**. Sets layout mode to **flex**, sets wrapping of flex items to **wrap**, sets space between items to **7px 12px**, sets margin top to **12px**, sets text color to **#9096a3**, sets text size to **9px**.
- **360** · Targets **.task-description**. Sets outer spacing to **0 0 15px**, sets text color to **#707684**, sets text size to **11px**, sets line spacing to **1.55**, sets whitespace and wrapping behavior to **pre-wrap**, sets overflow wrap to **anywhere**.
- **361** · Targets **.task-files**. Sets layout mode to **grid**, sets space between items to **7px**, sets outer spacing to **9px 0 13px**.
- **362** · Targets **.task-file**. Sets layout mode to **flex**, sets cross-axis alignment to **center**, sets space between items to **9px**, sets inner spacing to **9px**, sets border appearance to **1px solid #eff0f4**, sets corner rounding to **7px**.
- **363** · Targets **.task-file > span**. Sets text color to **#786ddf**, sets text size to **15px**.
- **364** · Targets **.task-file > div**. Sets layout mode to **grid**, sets minimum width to **0**, sets flex item sizing to **1**, sets space between items to **3px**.
- **365** · Targets **.task-file strong**. Sets handling of content that extends beyond the box to **hidden**, sets text color to **#515765**, sets text size to **10px**, sets what is shown for overflowing text to **ellipsis**, sets whitespace and wrapping behavior to **nowrap**.
- **366** · Targets **.task-file small**. Sets text color to **#a0a5b1**, sets text size to **9px**.
- **367** · Targets **.file-upload**. Sets layout mode to **grid**, sets space between items to **6px**, sets text color to **#777d8a**, sets text size to **10px**.
- **368** · Targets **.file-upload input**. Sets width to **100%**, sets text color to **#777d8a**, sets text size to **10px**.
- **369** · Targets **.field-label**. Sets layout mode to **block**, sets margin bottom to **7px**, sets text color to **#606675**, sets text size to **10px**, sets text weight to **600**.
- **370** · Targets **.form-error**. Sets outer spacing to **0**, sets text color to **#b26060**, sets text size to **10px**.
- **371** · Targets **.directory-heading**. Sets layout mode to **flex**, sets cross-axis alignment to **center**, sets distribution along the main axis to **space-between**, sets space between items to **14px**.
- **372** · Targets **.role-filter**. Sets layout mode to **grid**, sets space between items to **5px**, sets text color to **#8d93a2**, sets text size to **9px**.
- **373** · Targets **.role-filter select**. Sets minimum width to **150px**, sets inner spacing to **8px 9px**, sets border appearance to **1px solid #e8eaf0**, sets corner rounding to **7px**, sets background fill to **#fff**, sets text color to **#515765**, sets text size to **10px**.
- **374** · Targets **.profile-card**. Sets layout mode to **flex**, sets cross-axis alignment to **center**, sets space between items to **14px**, sets inner spacing to **20px**.
- **375** · Targets **.profile-card .avatar**. Sets width to **48px**, sets height to **48px**, sets text size to **14px**.
- **376** · Targets **.profile-card h2**. Sets outer spacing to **0 0 4px**, sets text color to **#3d4351**, sets text size to **15px**.
- **377** · Targets **.profile-card p**. Sets outer spacing to **0 0 8px**, sets text color to **#969baa**, sets text size to **10px**.
- **378** · Targets **.profile-details**. Sets layout mode to **flex**, sets wrapping of flex items to **wrap**, sets space between items to **8px 18px**, sets outer spacing to **0**, sets text size to **11px**.
- **379** · Targets **.profile-details dt**. Sets text color to **#626979**.
- **380** · Targets **.profile-details dd**. Sets outer spacing to **0**, sets text color to **#3d4351**.
- **381** · Targets **.account-avatar**. Sets border appearance to **0**, sets pointer appearance to **pointer**.
- **382** · Targets **.password-panel**. Sets maximum width to **460px**, sets margin top to **18px**, sets inner spacing to **20px**.
- **383** · Targets **.password-panel h2**. Sets outer spacing to **0 0 16px**, sets text size to **16px**.
- **385** · Applies the following overrides when the viewport is at most 1100px.
- **386–387** · Targets **.admin-dashboard-stat-grid**. Sets grid column layout to **repeat(3, minmax(0, 1fr))**.
- **389** · Applies the following overrides when the viewport is at most 760px.
- **390** · Targets **.team-lead-stat-grid, .admin-dashboard-stat-grid**. Sets grid column layout to **repeat(2, minmax(0, 1fr))**.
- **391** · Targets **.team-lead-sidebar .side-nav**. Sets distribution along the main axis to **space-between**, sets space between items to **0**.
- **392** · Targets **.team-lead-sidebar .nav-item**. Sets minimum width to **0**, sets flex item sizing to **1 1 0**, sets padding right to **1px**, sets padding left to **1px**, sets text size to **8px**.
- **393–394** · Targets **.team-lead-sidebar .nav-icon**. Sets text size to **14px**.
- **396** · Applies the following overrides when the viewport is at most 480px.
- **397** · Targets **.directory-heading**. Sets cross-axis alignment to **stretch**, sets direction of the flex layout to **column**.
- **398–399** · Targets **.role-filter select**. Sets width to **100%**.


<a id="part-2"></a>

## Backend startup, authentication and data model

<a id="backend-startup"></a>

### backend.Api/Program.cs

[Open original source](../backend.Api/Program.cs)

Compose the host, register the scoped database and token generator, migrate the database, bootstrap an administrator, and install the HTTP pipeline.

ASP.NET runs this file at startup. The first part prepares dependencies, the middle part configures how a user identity is verified, and the last part prepares SQL Server and starts serving HTTP. In Spring Boot terms, this combines application startup, bean registration and security filter configuration.

#### Host and services · 1–27

Create builder; validate or create development JWT key; register scoped token, controller and SQL services.

- **1** · Imports **backend.Api.Data** so this file can use the application DbContext.
- **2** · Imports **backend.Api.Models** so this file can use database entity types and workflow enums.
- **3** · Imports **backend.Api.Services** so this file can use the token service.
- **4** · Imports **Microsoft.AspNetCore.Authentication.JwtBearer** so this file can use the Bearer handler and events.
- **5** · Imports **Microsoft.EntityFrameworkCore** so this file can use EF configuration and asynchronous database methods.
- **6** · Imports **Microsoft.IdentityModel.Tokens** so this file can use signing and validation types.
- **7** · Imports **System.Security.Claims** so this file can use the authenticated identity and claims.
- **8** · Imports **System.Security.Cryptography** so this file can use cryptographic random generation.
- **9** · Imports **System.Text** so this file can use UTF-8 text encoding.
- **11** · Creates the application builder, which reads startup arguments, settings and environment variables.
- **13** · Reads the configured token signing key from the JWT settings.
- **14** · Checks for missing or whitespace-only text and branches according to the configured Development environment before applying the following branch.
- **15** · Generates a random development key if no key was configured. Tokens signed with it will no longer validate when the host restarts with a different key.
- **16** · Checks the key is present and uses at least 32 UTF-8 bytes.
- **17** · Raises an exception so startup or this operation stops when a required condition is unmet.
- **18** · Stores the resolved signing key back in runtime configuration so the issuer and validator agree.
- **20** · Registers this dependency with scoped lifetime so it can be resolved inside a request.
- **21** · Registers controller discovery, model binding and JSON formatting.
- **22** · Registers the services that generate the API contract.
- **23** · Continues the **Host and services** operation.
- **24** · Configures EF Core to translate queries and writes for SQL Server.
- **25–26** · Reads the named SQL Server connection setting for the EF provider.

#### Bearer and CORS · 28–69

Configure signature, lifetime, issuer and audience and recheck the active database account. Set allowed browser origins.

- **28** · Starts the authentication registration on the service collection.
- **29** · Selects and configures the JWT Bearer authentication handler.
- **30–31** · Selects and configures the JWT Bearer authentication handler.
- **32–33** · Sets **options.TokenValidationParameters** to the calculated value.
- **34** · Requires the token issuer claim to match the configured issuer.
- **35** · Sets **ValidIssuer** to the calculated value.
- **36** · Requires the token audience to match the configured recipient.
- **37** · Sets **ValidAudience** to the calculated value.
- **38** · Enables verification of the signing key used to authenticate the token.
- **39** · Builds the symmetric verification key from the same secret bytes used for signing.
- **40** · Rejects a token outside its allowed lifetime.
- **41** · Tells ASP.NET which claim to treat as the caller’s role for role attributes.
- **42–43** · Tells ASP.NET which claim to use as the identity’s display name.
- **44–45** · Sets **options.Events** to the calculated value.
- **46–47** · Registers a callback that runs after token validation so application account status can still be checked.
- **48** · Stores **Principal** from **context** in **principal**.
- **49** · Stores the result in **userIdValue**. It reads the specified claim.
- **50** · Stores the result in **role**. It reads the specified claim. The fields involved include **Role**.
- **51–55** · Requires a usable integer account ID and a role claim before querying SQL Server.
- **57** · Stores the result in **db**.
- **58** · Waits for the operation and stores its result as **accountRole**. It uses a read query without change tracking.
- **59** · Limits the account lookup to this ID and an active account. The role projection supplies the value compared to the claim.
- **60** · Continues the **Bearer and CORS** operation. It shapes the selected data, then converts the value to display or claim text. The fields involved include **Role**.
- **61** · Continues the **Bearer and CORS** operation. It takes the first matching result or the default value.
- **62–66** · Invalidates the identity if the account is now inactive, absent or has a different role.
- **67** · Registers the authorization system that protects controller actions.
- **69** · Stores the result in **allowedOrigins**. It opens a configuration subsection.

#### Database startup and middleware · 70–118

Open a scope, migrate, bootstrap the initial Admin when needed, then map the environment-aware HTTP pipeline.

- **70** · Registers the named cross-origin policy for the browser frontend.
- **71–72** · Continues the **Database startup and middleware** operation.
- **74** · Builds the web application using the registrations above.
- **76–77** · Creates a temporary lifetime scope so startup can resolve the same scoped DbContext type used during requests.
- **78** · Stores the result in **db**.
- **79** · Applies all pending EF migrations before the application accepts requests.
- **81–82** · Checks whether the Users table already contains an Admin-role account. Startup seeds only when this query finds none.
- **83** · Stores the result in **adminEmail**.
- **84** · Stores the result in **adminPassword**.
- **85–86** · Checks for missing or whitespace-only text before applying the following branch.
- **87–90** · Raises an exception so startup or this operation stops when a required condition is unmet.
- **92–93** · Stages an insert in **Users**. EF sends it to SQL at SaveChangesAsync.
- **94** · Sets **FullName** to the supplied text. It represents display name of the person.
- **95** · Sets **Email** to the calculated value. It represents account email address and login identity.
- **96** · Sets **PasswordHash** to the calculated value. It represents BCrypt value used for password verification. It computes a BCrypt hash.
- **97** · Sets **Role** to **Admin** from **UserRole**. It represents the account role, which determines what this identity may do.
- **98–99** · Sets **Designation** to the supplied text. It represents optional job title or designation.
- **100–102** · Persists the initial admin row with its hashed password.
- **104–105** · Branches according to the configured Development environment before applying the following branch.
- **106–107** · Maps the generated OpenAPI description when the surrounding Development condition holds.
- **109–110** · Branches according to the configured Development environment before applying the following branch.
- **111–112** · Redirects eligible HTTP requests to HTTPS in the surrounding environment branch.
- **113** · Applies the configured browser cross-origin access policy.
- **114** · Authenticates the request and populates the user principal before endpoint authorization.
- **115** · Enforces the endpoint’s access rules using the authenticated principal.
- **116** · Maps controller routes into the HTTP application.
- **118** · Starts the server and keeps the application running.

<a id="auth-controller"></a>

### backend.Api/Controllers/AuthController.cs

[Open original source](../backend.Api/Controllers/AuthController.cs)

Handle login, profile and authenticated password changes.

Login checks the stored account and password hash, then JwtService signs a token. Profile reads the account from the claims. ChangePassword validates the new password and uses the current hash in the SQL update condition so it cannot silently overwrite a concurrent password change.

**Where the feature is called**

- **Login** POST /api/auth/login. Roles Public. Input LoginDto. Result 200 LoginResult, 401. Storage Users read. React caller LoginScreen submit.
- **Profile** GET /api/auth/profile. Requires authentication. Uses route parameters when present. Result 200 UserDto, 404. Storage Users read. React caller ProfilePage.
- **ChangePassword** PUT /api/auth/password. Requires authentication. Input ChangePasswordDto. Result 204, 400, 409. Storage Users conditional update. React caller ProfilePage changePassword.

#### Dependencies and class state · 1–14

- **1** · Imports **Microsoft.AspNetCore.Mvc** so this file can use controller classes, binding attributes and HTTP result types.
- **2** · Imports **Microsoft.AspNetCore.Authorization** so this file can use role and authentication attributes.
- **3** · Imports **System.Text** so this file can use UTF-8 text encoding.
- **4** · Imports **Microsoft.EntityFrameworkCore** so this file can use EF configuration and asynchronous database methods.
- **5** · Imports **backend.Api.Data** so this file can use the application DbContext.
- **6** · Imports **backend.Api.DTOs** so this file can use HTTP input and output types.
- **7** · Imports **backend.Api.Services** so this file can use the token service.
- **8** · Imports **backend.Api.Helpers** so this file can use extension methods for identity, visibility and staffing.
- **10** · Places these declarations in the **backend.Api.Controllers** namespace. Think of a namespace like a Java package for grouping types.
- **12** · Enables ASP.NET API binding and automatic responses for invalid model input. Sets the controller route to **api/[controller]**.
- **13–14** · Declares **AuthController**. Its primary constructor receives **db** of type **AppDbContext**, **jwt** of type **JwtService**. It extends **ControllerBase**.

#### Login · 15–24

String email/password DTO → Users query → BCrypt.Verify → LoginResult. The route is public. A missing user, deactivation or wrong password results in 401.

- **15** · Uses the route suffix or absolute override **login**. Handles HTTP POST.
- **16–17** · Declares **Login** with **dto** (LoginDto). It asynchronously produces an HTTP result.
- **18** · Waits for the operation and stores its result as **user**. It takes the first matching result or the default value. The fields involved include **Email**, **IsActive**.
- **19** · Checks whether the required lookup or input produced no value before using it.
- **20** · Ends the request with HTTP 401 and explains “Invalid email or password”.
- **22–23** · Returns HTTP 200 with the result data. It converts the value to display or claim text. The fields involved include **Id**, **FullName**, **Email**, **Role**.

#### Profile · 25–34

CancellationToken follows request cancellation. Query active account ID claim, project to UserDto and return 200 or 404.

- **25** · Uses the route suffix or absolute override **profile**. Handles HTTP GET. Requires a valid authenticated identity.
- **26–27** · Declares **Profile** with **cancellationToken** (request cancellation signal). It asynchronously produces an HTTP result.
- **28** · Stores the result in **id**. It extracts the caller’s account ID. The fields involved include **UserId**.
- **29** · Waits for the operation and stores its result as **profile**. It keeps rows matching the condition. The fields involved include **Id**, **IsActive**.
- **30** · Continues the **Profile** operation. It shapes the selected data. The fields involved include **Id**, **FullName**, **Email**, **Role**, **Designation**, **IsActive**.
- **31** · Continues the **Profile** operation. It takes the single matching result or the default value and fails if several match.
- **32–33** · Chooses between two outcomes according to the condition. It ends the request with HTTP 404 when the resource is missing, unavailable or outside the applicable scope in the first branch and returns HTTP 200 with the result data in the other branch.

#### ChangePassword · 35–57

Validate new password, verify current hash, reject reuse, compute replacement hash and perform a conditional SQL update. One updated row gives 204. Concurrent change gives 409.

- **35** · Uses the route suffix or absolute override **password**. Handles HTTP PUT. Requires a valid authenticated identity.
- **36–37** · Declares **ChangePassword** with **dto** (ChangePasswordDto), **cancellationToken** (request cancellation signal). It asynchronously produces an HTTP result.
- **38–39** · Checks for missing or whitespace-only text before applying the following branch. The fields involved include **NewPassword**.
- **40** · Ends the request with HTTP 400 and explains “Use at least 8 characters and at most 72 UTF-8 bytes”.
- **42** · Stores the result in **id**. It extracts the caller’s account ID. The fields involved include **UserId**.
- **43** · Starts a database expression for **account**. It keeps rows matching the condition. The fields involved include **Id**, **IsActive**.
- **44** · Waits for the operation and stores its result as **hash**. It shapes the selected data, then takes the single matching result or the default value and fails if several match. The fields involved include **PasswordHash**.
- **45–46** · Checks whether the required lookup or input produced no value before using it.
- **47** · Ends the request with HTTP 400 and explains “Current password is incorrect”.
- **48** · Runs the following branch only if this check succeeds. The fields involved include **CurrentPassword**, **NewPassword**.
- **49** · Ends the request with HTTP 400 and explains “Choose a different password”.
- **51** · Stores the result in **newHash**. It computes a BCrypt hash. The fields involved include **NewPassword**.
- **52** · Waits for the operation and stores its result as **updated**.
- **53** · Continues the **ChangePassword** operation. It keeps rows matching the condition, then applies the specified SQL collation for comparison. The fields involved include **PasswordHash**.
- **54** · Continues the **ChangePassword** operation. It runs a direct SQL update, then specifies the property changed by that update. The fields involved include **PasswordHash**.
- **55–57** · Chooses between two outcomes according to the condition. It ends the request with HTTP 204 and sends an empty body in the first branch and ends the request with HTTP 409 and explains “The account changed. Sign in again and retry.” in the other branch.

### backend.Api/Services/JwtService.cs

[Open original source](../backend.Api/Services/JwtService.cs)

Create a signed JWT after credential verification.

IConfiguration provides signing inputs. Claims describe identity and role. JwtSecurityTokenHandler writes the compact token. HMAC uses the same key for signing and validation.

#### Dependencies and class state · 1–10

- **1** · Imports **System.IdentityModel.Tokens.Jwt** so this file can use JWT creation and serialization.
- **2** · Imports **System.Security.Claims** so this file can use the authenticated identity and claims.
- **3** · Imports **System.Text** so this file can use UTF-8 text encoding.
- **4** · Imports **Microsoft.IdentityModel.Tokens** so this file can use signing and validation types.
- **5** · Imports **backend.Api.Models** so this file can use database entity types and workflow enums.
- **7** · Places these declarations in the **backend.Api.Services** namespace. Think of a namespace like a Java package for grouping types.
- **9–10** · Declares **JwtService**. Its primary constructor receives **cfg** of type **IConfiguration**.

#### Create · 11–30

Create a signed role-bearing JWT from the supplied User and configuration. Validate minimum key length, build claims and signing credentials, use an eight-hour lifetime, then serialize the JWT.

- **11–12** · Declares **Create** with **u** (User). Its result type is text.
- **13** · Reads the same configured JWT key used by the validation handler.
- **14** · Checks for missing or whitespace-only text before applying the following branch. It counts UTF-8 bytes.
- **15** · Raises an exception so startup or this operation stops when a required condition is unmet.
- **17–18** · Starts building the claims that will be written into the token payload.
- **19** · Adds the account ID that resource queries later use to identify the requester.
- **20** · Adds the user’s name claim.
- **21** · Adds the email claim.
- **22–23** · Adds the role’s name as the role claim used by authorization.
- **24** · Creates **key** to hold key.
- **25** · Creates **token** to hold token.
- **26** · Sets the token to expire eight hours after the current UTC time.
- **27** · Uses a symmetric signing key and HMAC SHA-256 to protect the token’s integrity.
- **28–30** · Serializes the header, claims and signature into a token string for the login response.

### backend.Api/Helpers/UserExtensions.cs

[Open original source](../backend.Api/Helpers/UserExtensions.cs)

Extend ClaimsPrincipal and IQueryable with account ID extraction and reusable visibility scope.

The project overload applies status/owner/assignment predicates. OneActiveProject keeps completed assignments and the most recently started active assignment. The file overload additionally scopes lead and employee access. Controllers apply project visibility before the file helper.

#### Dependencies and class state · 1–7

- **1** · Imports **System.Security.Claims** so this file can use the authenticated identity and claims.
- **2** · Imports **backend.Api.Models** so this file can use database entity types and workflow enums.
- **4** · Places these declarations in the **backend.Api.Helpers** namespace. Think of a namespace like a Java package for grouping types.
- **6–7** · Declares **UserExtensions**.

#### UserId · 8–11

Read the name identifier claim from ClaimsPrincipal and parse it as an integer.

- **8** · Declares **UserId** with **u** (ClaimsPrincipal). Its result type is integer. The expression supplies its result.
- **9** · Extracts the signed account ID claim and parses it as an integer. This assumes a validated identity passed the account claim checks.
- **11** · A developer comment records the intent of the following code. It has no runtime effect.

#### VisibleTo · 12–25

Compose an IQueryable predicate from the signed identity. The Project overload checks role/ownership/membership and the File overload checks team or task access scope.

- **12–13** · Declares **VisibleTo** with **q** (IQueryable<Project>), **u** (ClaimsPrincipal). Its result type is IQueryable<Project>.
- **14** · Stores the result in **id**. It extracts the caller’s account ID. The fields involved include **UserId**.
- **15** · Branches according to the caller’s role before applying the following branch. It checks the signed-in identity’s role.
- **16** · For non-Admin callers, starts with Active and Completed projects.
- **17** · Branches according to the caller’s role before applying the following branch. It checks the signed-in identity’s role, then keeps rows matching the condition. The fields involved include **ManagerId**.
- **18** · Branches according to the caller’s role before applying the following branch. It checks the signed-in identity’s role.
- **19** · Returns the computed value to its caller. It keeps rows matching the condition, then looks for at least one match. The fields involved include **Teams**, **TeamLeadId**.
- **20** · Branches according to the caller’s role before applying the following branch. It checks the signed-in identity’s role.
- **21** · Returns the computed value to its caller. It keeps rows matching the condition, then looks for at least one match. The fields involved include **Members**, **UserId**.
- **22** · Continues the **VisibleTo** operation. It looks for at least one match. The fields involved include **Teams**, **Members**, **UserId**.
- **23–24** · The empty-result filter means an unknown role receives no projects.

#### OneActiveProject · 26–35

Build a one-row active ID subquery ordered by start date then ID and combine with all completed assignments.

- **26–27** · Declares **OneActiveProject** with **assignments** (IQueryable<Project>). Its result type is IQueryable<Project>.
- **28** · A developer comment records the intent of the following code. It has no runtime effect.
- **29** · Finds the newest active assignment by descending start date with descending ID as a stable tie-breaker.
- **30** · Continues the **OneActiveProject** operation. It orders values descending, then adds a descending tie-breaker. The fields involved include **StartDate**, **Id**.
- **31** · Continues the **OneActiveProject** operation. It shapes the selected data, then limits the results to the first requested number. The fields involved include **Id**.
- **32–34** · Returns completed assignments together with the single active project selected by that subquery.

#### VisibleTo · 36–47

Compose an IQueryable predicate from the signed identity. The Project overload checks role/ownership/membership and the File overload checks team or task access scope.

- **36–37** · Declares **VisibleTo** with **files** (IQueryable<ProjectFile>), **user** (ClaimsPrincipal). Its result type is IQueryable<ProjectFile>.
- **38** · Stores the result in **id**. It extracts the caller’s account ID. The fields involved include **UserId**.
- **39** · Branches according to the caller’s role before applying the following branch. It checks the signed-in identity’s role. The fields involved include **TeamLead**.
- **40** · A Team Lead can see a team file if the lead manages the team, or a task file if its task is in a team the lead manages.
- **41** · Continues the **VisibleTo** operation. The fields involved include **Task**, **TeamLeadId**.
- **42** · Branches according to the caller’s role before applying the following branch. It checks the signed-in identity’s role. The fields involved include **Employee**.
- **43** · An Employee can see project-wide files and files for tasks assigned to that employee. Team resources are excluded by the team-ID check.
- **44** · Continues the **VisibleTo** operation. The fields involved include **Task**.
- **45–47** · Returns **files** to its caller.

### backend.Api/Helpers/ProjectStaffing.cs

[Open original source](../backend.Api/Helpers/ProjectStaffing.cs)

Serialize staffing changes and expose other-active-project checks.

A normal transaction protects its own writes. The named SQL Server application lock also serializes the business check across participating staffing requests. A second request waits until the first transaction has finished before it can check whether the same member is free. Other active projects are determined from both the project roster and the team roster for Employees, and from lead assignments for Team Leads.

#### Dependencies and class state · 1–11

- **1** · Imports **backend.Api.Data** so this file can use the application DbContext.
- **2** · Imports **backend.Api.Models** so this file can use database entity types and workflow enums.
- **3** · Imports **Microsoft.EntityFrameworkCore** so this file can use EF configuration and asynchronous database methods.
- **4** · Imports **Microsoft.EntityFrameworkCore.Storage** so this file can use the EF database transaction interface.
- **6** · Places these declarations in the **backend.Api.Helpers** namespace. Think of a namespace like a Java package for grouping types.
- **8–9** · Declares **ProjectStaffing**.
- **10** · A developer comment records the intent of the following code. It has no runtime effect.
- **11** · A developer comment records the intent of the following code. It has no runtime effect.

#### BeginUpdateAsync · 12–32

Open an EF database transaction, acquire transaction-owned SQL application lock and return it. Dispose and rethrow if acquiring the lock fails.

- **12–13** · Declares **BeginUpdateAsync** with **db** (AppDbContext). Its result type is Task<IDbContextTransaction>.
- **14** · Starts an EF database transaction and keeps its handle for the calling controller.
- **15–16** · Starts the protected block whose failures go to the matching catch.
- **17** · Sends the following SQL Server-specific statements to acquire a named staffing lock within this transaction.
- **18** · Declares an integer to hold the lock request result.
- **19** · Calls the SQL Server application-lock procedure and captures the returned status.
- **20** · Uses the same resource name across staffing operations and obtains exclusive access while working on that resource.
- **21** · Makes the transaction own the lock and waits at most 10 seconds to acquire it.
- **22–23** · Turns a failure to acquire the lock into an exception. The following catch disposes the transaction and propagates the error.
- **24–25** · Returns the acquired transaction to the controller. The lock remains in place until commit or disposal.
- **26–27** · Begins failure handling if an operation in the try block raises an exception.
- **28** · The awaited operation disposes the async resource.
- **29–31** · Rethrows the original exception after cleanup.

#### EmployeesInOtherActiveProjects · 33–38

Return employee IDs from a UNION of project membership and team membership in different active projects.

- **33** · Declares **EmployeesInOtherActiveProjects** with **db** (AppDbContext), **projectId** (integer). Its result type is IQueryable<int>. The expression supplies its result.
- **34** · Continues the **EmployeesInOtherActiveProjects** operation. It keeps rows matching the condition. The fields involved include **ProjectId**.
- **35** · Continues the **EmployeesInOtherActiveProjects** operation. It shapes the selected data. The fields involved include **Project**, **UserId**.
- **36** · Continues the **EmployeesInOtherActiveProjects** operation. It combines results with duplicates removed, then keeps rows matching the condition. The fields involved include **Team**.
- **37** · Continues the **EmployeesInOtherActiveProjects** operation. It shapes the selected data. The fields involved include **Team**, **Status**, **UserId**.

#### EmployeesHaveOtherActiveProject · 39–41

Run AnyAsync against the other-project employee IDs for the input IDs.

- **39** · Declares **EmployeesHaveOtherActiveProject** with **db** (AppDbContext), **projectId** (integer), **ids** (array of integer). Its result type is Task<bool>. The expression supplies its result.
- **40** · Continues the **EmployeesHaveOtherActiveProject** operation. It asks SQL whether any row matches, then tests membership in the given value or collection.

#### LeadsInOtherActiveProjects · 42–45

Return TeamLead IDs for teams under different active projects.

- **42** · Declares **LeadsInOtherActiveProjects** with **db** (AppDbContext), **projectId** (integer). Its result type is IQueryable<int>. The expression supplies its result.
- **43** · Continues the **LeadsInOtherActiveProjects** operation. It keeps rows matching the condition. The fields involved include **Teams**, **ProjectId**.
- **44** · Continues the **LeadsInOtherActiveProjects** operation. It shapes the selected data. The fields involved include **Project**, **TeamLeadId**.

#### LeadsHaveOtherActiveProject · 46–48

Run AnyAsync against other-project lead IDs for the supplied input.

- **46** · Declares **LeadsHaveOtherActiveProject** with **db** (AppDbContext), **projectId** (integer), **ids** (array of integer). Its result type is Task<bool>. The expression supplies its result.
- **47–48** · Continues the **LeadsHaveOtherActiveProject** operation. It asks SQL whether any row matches, then tests membership in the given value or collection.

<a id="database-context"></a>

### backend.Api/Data/AppDbContext.cs

[Open original source](../backend.Api/Data/AppDbContext.cs)

Map EF Core entity sets to SQL Server tables and declare relationships, uniqueness and delete behavior.

Compare DbContext to JPA EntityManager and DbSet to a typed entity query entry point. Set<T>() resolves the entity set. Delete behavior avoids SQL Server multiple cascade paths. The task priority DefaultValue and Sentinel both name Normal.

#### Dependencies and class state · 1–18

- **1** · Imports **Microsoft.EntityFrameworkCore** so this file can use EF configuration and asynchronous database methods.
- **2** · Imports **backend.Api.Models** so this file can use database entity types and workflow enums.
- **4** · Places these declarations in the **backend.Api.Data** namespace. Think of a namespace like a Java package for grouping types.
- **6–7** · Declares **AppDbContext**. Its primary constructor receives DbContextOptions<AppDbContext> options) : DbContext(options.
- **8** · **Users** gives controllers access to the mapped **User** rows. EF can compose a query or track an insert, update or removal through this set.
- **9** · **Projects** gives controllers access to the mapped **Project** rows. EF can compose a query or track an insert, update or removal through this set.
- **10** · **ProjectMembers** gives controllers access to the mapped **ProjectMember** rows. EF can compose a query or track an insert, update or removal through this set.
- **11** · **Teams** gives controllers access to the mapped **Team** rows. EF can compose a query or track an insert, update or removal through this set.
- **12** · **TeamMembers** gives controllers access to the mapped **TeamMember** rows. EF can compose a query or track an insert, update or removal through this set.
- **13** · **ProjectTasks** gives controllers access to the mapped **ProjectTask** rows. EF can compose a query or track an insert, update or removal through this set.
- **14** · **TaskComments** gives controllers access to the mapped **TaskComment** rows. EF can compose a query or track an insert, update or removal through this set.
- **15** · **History** gives controllers access to the mapped **ProjectHistory** rows. EF can compose a query or track an insert, update or removal through this set.
- **16** · **Files** gives controllers access to the mapped **ProjectFile** rows. EF can compose a query or track an insert, update or removal through this set.
- **17** · **Requests** gives controllers access to the mapped **TeamRequest** rows. EF can compose a query or track an insert, update or removal through this set.

#### OnModelCreating · 19–80

Accept EF ModelBuilder, declares unique email and TeamMembers composite key, adjusts delete behavior and sets explicit optional relations and task priority default.

- **19–22** · Declares **OnModelCreating** with **b** (ModelBuilder). It returns no value.
- **24** · A developer comment records the intent of the following code. It has no runtime effect.
- **25** · Runs the following body for each **fk** in the collection. It flattens related collections into one sequence.
- **26** · Assigns each discovered relationship a deletion rule based on the first FK property.
- **27** · Project-owned rows are eligible for cascade deletion.
- **28–80** · Other links restrict deleting referenced rows by default.

### backend.Api/Models/Entities.cs

[Open original source](../backend.Api/Models/Entities.cs)

Define persistent rows and integer enum contracts for role, project state, request state, task state and priority.

public properties carry scalar fields and navigations. int? and DateOnly? can represent missing values. null! suppresses a compiler warning for required navigation assigned by EF. Initialized ICollection objects let callers add relations before saving. UTC timestamps are CLR initializers.

#### Namespace and dependencies · 1–2

- **1** · Places these declarations in the **backend.Api.Models** namespace. Think of a namespace like a Java package for grouping types.

#### UserRole · 3

- **3** · Defines **UserRole** as named numeric values. **Admin** is 1, **Manager** is 2, **Employee** is 3, **TeamLead** is 4. Numeric values matter for stored rows and API payloads.

#### ProjectStatus · 4

- **4** · Defines **ProjectStatus** as named numeric values. **Active** is 1, **Completed** is 2, **OnHold** is 3. Numeric values matter for stored rows and API payloads.

#### RequestStatus · 5–6

- **5** · Defines **RequestStatus** as named numeric values. **Pending** is 1, **Approved** is 2, **Rejected** is 3. Numeric values matter for stored rows and API payloads.
- **6** · A developer comment records the intent of the following code. It has no runtime effect.

#### WorkStatus · 7

- **7** · Defines **WorkStatus** as named numeric values. **Todo** is 1, **InProgress** is 2, **Completed** is 3, **InReview** is 4. Numeric values matter for stored rows and API payloads.

#### TaskPriority · 8–9

- **8** · Defines **TaskPriority** as named numeric values. **Low** is 1, **Normal** is 2, **High** is 3. Numeric values matter for stored rows and API payloads.

#### User · 10–21

- **10–11** · Declares **User**.
- **12** · Defines **Id** as unique row or result identifier (integer). C# creates its getter and setter.
- **13** · Defines **FullName** as display name of the person (text). C# creates its getter and setter. A newly constructed object starts with empty text.
- **14** · Defines **Email** as account email address and login identity (text). C# creates its getter and setter. A newly constructed object starts with empty text.
- **15** · Defines **PasswordHash** as BCrypt value used for password verification (text). C# creates its getter and setter. A newly constructed object starts with empty text.
- **16** · Defines **Role** as the account role, which determines what this identity may do (UserRole). C# creates its getter and setter.
- **17** · Defines **Designation** as optional job title or designation (optional text). C# creates its getter and setter.
- **18** · Defines **IsActive** as whether the account is enabled (true/false value). C# creates its getter and setter. A newly constructed object starts with true.
- **19–20** · Defines **CreatedAt** as time when the record was created (date and time). C# creates its getter and setter. A newly constructed object starts with the current UTC time.

#### Project · 22–36

- **22–23** · Declares **Project**.
- **24** · Defines **Id** as unique row or result identifier (integer). C# creates its getter and setter.
- **25** · Defines **Name** as display name for this project or team (text). C# creates its getter and setter. A newly constructed object starts with empty text.
- **26** · Defines **Description** as longer optional details (optional text). C# creates its getter and setter.
- **27** · Defines **StartDate** as scheduled date on which work begins (date and time). C# creates its getter and setter.
- **28** · Defines **EndDate** as optional target end date of the project (optional date and time). C# creates its getter and setter.
- **29** · Defines **Status** as current workflow state (ProjectStatus). C# creates its getter and setter. A newly constructed object starts with **Active** from **ProjectStatus**.
- **30** · Defines **ManagerId** as identifier of the user who manages the project (integer). C# creates its getter and setter.
- **31** · Defines **Manager** as navigation to the manager account (User). C# creates its getter and setter. A newly constructed object starts with a placeholder for the navigation EF will populate.
- **32** · Defines **Members** as collection of the roster records or names (collection of ProjectMember). C# creates its getter and setter. A newly constructed object starts with an empty list.
- **33** · Defines **Teams** as collection of teams belonging to the project (collection of Team). C# creates its getter and setter. A newly constructed object starts with an empty list.
- **34–35** · Defines **Tasks** as collection of tasks belonging to the project or team (collection of ProjectTask). C# creates its getter and setter. A newly constructed object starts with an empty list.

#### ProjectMember · 37–46

- **37–38** · Declares **ProjectMember**.
- **39** · Defines **Id** as unique row or result identifier (integer). C# creates its getter and setter.
- **40** · Defines **ProjectId** as identifier of the owning project (integer). C# creates its getter and setter.
- **41** · Defines **Project** as navigation to the owning project (Project). C# creates its getter and setter. A newly constructed object starts with a placeholder for the navigation EF will populate.
- **42** · Defines **UserId** as identifier of a person in a roster (integer). C# creates its getter and setter.
- **43** · Defines **User** as navigation to the linked account (User). C# creates its getter and setter. A newly constructed object starts with a placeholder for the navigation EF will populate.
- **44–45** · Defines **JoinedAt** as time the membership was added (date and time). C# creates its getter and setter. A newly constructed object starts with the current UTC time.

#### Team · 47–59

- **47–48** · Declares **Team**.
- **49** · Defines **Id** as unique row or result identifier (integer). C# creates its getter and setter.
- **50** · Defines **ProjectId** as identifier of the owning project (integer). C# creates its getter and setter.
- **51** · Defines **Project** as navigation to the owning project (Project). C# creates its getter and setter. A newly constructed object starts with a placeholder for the navigation EF will populate.
- **52** · Defines **Name** as display name for this project or team (text). C# creates its getter and setter. A newly constructed object starts with empty text.
- **53** · Defines **TeamLeadId** as identifier of the team’s lead account (integer). C# creates its getter and setter.
- **54** · Defines **TeamLead** as navigation to the lead account (User). C# creates its getter and setter. A newly constructed object starts with a placeholder for the navigation EF will populate.
- **55** · Defines **Members** as collection of the roster records or names (collection of TeamMember). C# creates its getter and setter. A newly constructed object starts with an empty list.
- **56** · Defines **Tasks** as collection of tasks belonging to the project or team (collection of ProjectTask). C# creates its getter and setter. A newly constructed object starts with an empty list.
- **57–58** · Defines **Resources** as files associated with the team (collection of ProjectFile). C# creates its getter and setter. A newly constructed object starts with an empty list.

#### TeamMember · 60–68

- **60–61** · Declares **TeamMember**.
- **62** · Defines **TeamId** as identifier of the related team (integer). C# creates its getter and setter.
- **63** · Defines **Team** as navigation to the related team (Team). C# creates its getter and setter. A newly constructed object starts with a placeholder for the navigation EF will populate.
- **64** · Defines **UserId** as identifier of a person in a roster (integer). C# creates its getter and setter.
- **65** · Defines **User** as navigation to the linked account (User). C# creates its getter and setter. A newly constructed object starts with a placeholder for the navigation EF will populate.
- **66–67** · Defines **JoinedAt** as time the membership was added (date and time). C# creates its getter and setter. A newly constructed object starts with the current UTC time.

#### ProjectTask · 69–91

- **69–70** · Declares **ProjectTask**.
- **71** · Defines **Id** as unique row or result identifier (integer). C# creates its getter and setter.
- **72** · Defines **ProjectId** as identifier of the owning project (integer). C# creates its getter and setter.
- **73** · Defines **Project** as navigation to the owning project (Project). C# creates its getter and setter. A newly constructed object starts with a placeholder for the navigation EF will populate.
- **74** · Defines **Title** as short name of the task (text). C# creates its getter and setter. A newly constructed object starts with empty text.
- **75** · Defines **Description** as longer optional details (optional text). C# creates its getter and setter.
- **76** · Defines **TeamId** as identifier of the related team (optional integer). C# creates its getter and setter.
- **77** · Defines **Team** as navigation to the related team (optional Team). C# creates its getter and setter.
- **78** · Defines **AssignedToId** as identifier of the task assignee (optional integer). C# creates its getter and setter.
- **79** · Defines **AssignedTo** as navigation to the assignee account (optional User). C# creates its getter and setter.
- **80** · Defines **AssignedById** as identifier of the person assigning the task (optional integer). C# creates its getter and setter.
- **81** · Defines **AssignedBy** as navigation to the assigner account (optional User). C# creates its getter and setter.
- **82** · Defines **Status** as current workflow state (WorkStatus). C# creates its getter and setter. A newly constructed object starts with **Todo** from **WorkStatus**.
- **83** · Defines **StartDate** as scheduled date on which work begins (optional calendar date). C# creates its getter and setter.
- **84** · Defines **DueDate** as task deadline (optional date and time). C# creates its getter and setter.
- **85** · Defines **Priority** as relative urgency of the task (TaskPriority). C# creates its getter and setter. A newly constructed object starts with **Normal** from **TaskPriority**.
- **86** · Defines **ReviewedById** as identifier of the reviewing account (optional integer). C# creates its getter and setter.
- **87** · Defines **ReviewedBy** as navigation to the reviewer (optional User). C# creates its getter and setter.
- **88** · Defines **ReviewedAt** as time when the review decision was made (optional date and time). C# creates its getter and setter.
- **89–90** · Defines **Comments** as collection of discussion records attached to a task (collection of TaskComment). C# creates its getter and setter. A newly constructed object starts with an empty list.

#### TaskComment · 92–102

- **92–93** · Declares **TaskComment**.
- **94** · Defines **Id** as unique row or result identifier (integer). C# creates its getter and setter.
- **95** · Defines **TaskId** as identifier of the linked task (integer). C# creates its getter and setter.
- **96** · Defines **Task** as navigation to the linked task (ProjectTask). C# creates its getter and setter. A newly constructed object starts with a placeholder for the navigation EF will populate.
- **97** · Defines **AuthorId** as identifier of the comment author (integer). C# creates its getter and setter.
- **98** · Defines **Author** as navigation to the user writing a comment (User). C# creates its getter and setter. A newly constructed object starts with a placeholder for the navigation EF will populate.
- **99** · Defines **Content** as text content of a task comment (text). C# creates its getter and setter. A newly constructed object starts with empty text.
- **100–101** · Defines **CreatedAt** as time when the record was created (date and time). C# creates its getter and setter. A newly constructed object starts with the current UTC time.

#### ProjectHistory · 103–115

- **103–104** · Declares **ProjectHistory**.
- **105** · Defines **Id** as unique row or result identifier (integer). C# creates its getter and setter.
- **106** · Defines **ProjectId** as identifier of the owning project (integer). C# creates its getter and setter.
- **107** · Defines **Project** as navigation to the owning project (Project). C# creates its getter and setter. A newly constructed object starts with a placeholder for the navigation EF will populate.
- **108** · Defines **TeamId** as identifier of the related team (optional integer). C# creates its getter and setter.
- **109** · Defines **Team** as navigation to the related team (optional Team). C# creates its getter and setter.
- **110** · Defines **Action** as human-readable description of an activity event (text). C# creates its getter and setter. A newly constructed object starts with empty text.
- **111** · Defines **PerformedById** as identifier of the account that performed the action (integer). C# creates its getter and setter.
- **112** · Defines **PerformedBy** as actor behind a recorded activity (User). C# creates its getter and setter. A newly constructed object starts with a placeholder for the navigation EF will populate.
- **113–114** · Defines **CreatedAt** as time when the record was created (date and time). C# creates its getter and setter. A newly constructed object starts with the current UTC time.

#### ProjectFile · 116–133

- **116–117** · Declares **ProjectFile**.
- **118** · Defines **Id** as unique row or result identifier (integer). C# creates its getter and setter.
- **119** · Defines **ProjectId** as identifier of the owning project (integer). C# creates its getter and setter.
- **120** · Defines **Project** as navigation to the owning project (Project). C# creates its getter and setter. A newly constructed object starts with a placeholder for the navigation EF will populate.
- **121** · Defines **TeamId** as identifier of the related team (optional integer). C# creates its getter and setter.
- **122** · Defines **Team** as navigation to the related team (optional Team). C# creates its getter and setter.
- **123** · Defines **TaskId** as identifier of the linked task (optional integer). C# creates its getter and setter.
- **124** · Defines **Task** as navigation to the linked task (optional ProjectTask). C# creates its getter and setter.
- **125** · Defines **FileName** as user-facing file name (text). C# creates its getter and setter. A newly constructed object starts with empty text.
- **126** · Defines **StoredName** as server-generated name used to locate the stored bytes (text). C# creates its getter and setter. A newly constructed object starts with empty text.
- **127** · Defines **ContentType** as media type returned with a download (text). C# creates its getter and setter. A newly constructed object starts with empty text.
- **128** · Defines **Size** as number of bytes in the file (large integer). C# creates its getter and setter.
- **129** · Defines **UploadedById** as identifier of the uploader (integer). C# creates its getter and setter.
- **130** · Defines **UploadedBy** as uploader account or displayed name (User). C# creates its getter and setter. A newly constructed object starts with a placeholder for the navigation EF will populate.
- **131–132** · Defines **UploadedAt** as UTC time of the upload (date and time). C# creates its getter and setter. A newly constructed object starts with the current UTC time.

#### TeamRequest · 134–147

- **134–135** · Declares **TeamRequest**.
- **136** · Defines **Id** as unique row or result identifier (integer). C# creates its getter and setter.
- **137** · Defines **ProjectId** as identifier of the owning project (integer). C# creates its getter and setter.
- **138** · Defines **Project** as navigation to the owning project (Project). C# creates its getter and setter. A newly constructed object starts with a placeholder for the navigation EF will populate.
- **139** · Defines **EmployeeId** as identifier of the requested employee (integer). C# creates its getter and setter.
- **140** · Defines **Employee** as navigation to the employee account (User). C# creates its getter and setter. A newly constructed object starts with a placeholder for the navigation EF will populate.
- **141** · Defines **RequestedById** as identifier of the manager who submitted the request (integer). C# creates its getter and setter.
- **142** · Defines **RequestedBy** as manager account or display name of the requester (User). C# creates its getter and setter. A newly constructed object starts with a placeholder for the navigation EF will populate.
- **143** · Defines **Note** as optional explanation for a staffing request (optional text). C# creates its getter and setter.
- **144** · Defines **Status** as current workflow state (RequestStatus). C# creates its getter and setter. A newly constructed object starts with **Pending** from **RequestStatus**.
- **145** · Defines **CreatedAt** as time when the record was created (date and time). C# creates its getter and setter. A newly constructed object starts with the current UTC time.
- **146–147** · Defines **ReviewedAt** as time when the review decision was made (optional date and time). C# creates its getter and setter.

### backend.Api/DTOs/Dtos.cs

[Open original source](../backend.Api/DTOs/Dtos.cs)

Define records that represent HTTP inputs and response projections.

Password payloads are inbound records, while UserDto returns profile fields. HTTP login returns a string role and user records return the numeric enum. TaskCreateDto can express unspecified TeamId, priority defaults to Normal, and StartDate is date-only.

#### Namespace and dependencies · 1–4

- **1** · Imports **backend.Api.Models** so this file can use database entity types and workflow enums.
- **3** · Places these declarations in the **backend.Api.DTOs** namespace. Think of a namespace like a Java package for grouping types.

#### LoginDto · 5

A positional record creates named contract properties. Enum fields carry numeric statuses, optional fields accept null, and collections represent arrays of related values.

- **5** · Defines the **LoginDto** HTTP record. **Email** describes account email address and login identity (text). **Password** describes incoming password text before verification or hashing (text).

#### LoginResult · 6

A positional record creates named contract properties. Enum fields carry numeric statuses, optional fields accept null, and collections represent arrays of related values.

- **6** · Defines the **LoginResult** HTTP record. **Token** describes signed identity token returned after login (text). **Id** describes unique row or result identifier (integer). **FullName** describes display name of the person (text). **Email** describes account email address and login identity (text). **Role** describes the account role, which determines what this identity may do (text).

#### ChangePasswordDto · 7–8

A positional record creates named contract properties. Enum fields carry numeric statuses, optional fields accept null, and collections represent arrays of related values.

- **7** · Defines the **ChangePasswordDto** HTTP record. **CurrentPassword** describes password supplied to prove the user knows the existing credential (text). **NewPassword** describes new credential to verify against policy and hash if accepted (text).

#### UserDto · 9

A positional record creates named contract properties. Enum fields carry numeric statuses, optional fields accept null, and collections represent arrays of related values.

- **9** · Defines the **UserDto** HTTP record. **Id** describes unique row or result identifier (integer). **FullName** describes display name of the person (text). **Email** describes account email address and login identity (text). **Role** describes the account role, which determines what this identity may do (UserRole). **Designation** describes optional job title or designation (optional text). **IsActive** describes whether the account is enabled (true/false value).

#### UserCreateDto · 10

A positional record creates named contract properties. Enum fields carry numeric statuses, optional fields accept null, and collections represent arrays of related values.

- **10** · Defines the **UserCreateDto** HTTP record. **FullName** describes display name of the person (text). **Email** describes account email address and login identity (text). **Password** describes incoming password text before verification or hashing (text). **Role** describes the account role, which determines what this identity may do (UserRole). **Designation** describes optional job title or designation (optional text).

#### UserUpdateDto · 11–12

A positional record creates named contract properties. Enum fields carry numeric statuses, optional fields accept null, and collections represent arrays of related values.

- **11** · Defines the **UserUpdateDto** HTTP record. **FullName** describes display name of the person (text). **Role** describes the account role, which determines what this identity may do (UserRole). **Designation** describes optional job title or designation (optional text). **IsActive** describes whether the account is enabled (true/false value). **NewPassword** describes new credential to verify against policy and hash if accepted (optional text).

#### ProjectSaveDto · 13

A positional record creates named contract properties. Enum fields carry numeric statuses, optional fields accept null, and collections represent arrays of related values.

- **13** · Defines the **ProjectSaveDto** HTTP record. **Name** describes display name for this project or team (text). **Description** describes longer optional details (optional text). **StartDate** describes scheduled date on which work begins (date and time). **EndDate** describes optional target end date of the project (optional date and time). **Status** describes current workflow state (ProjectStatus). **ManagerId** describes identifier of the user who manages the project (integer).

#### ProjectListDto · 14–15

A positional record creates named contract properties. Enum fields carry numeric statuses, optional fields accept null, and collections represent arrays of related values.

- **14** · Defines the **ProjectListDto** HTTP record. **Id** describes unique row or result identifier (integer). **Name** describes display name for this project or team (text). **Status** describes current workflow state (ProjectStatus). **StartDate** describes scheduled date on which work begins (date and time). **EndDate** describes optional target end date of the project (optional date and time).
- **15** · Adds fields to the current record. **ManagerName** describes name displayed for the project manager (text). **MemberCount** describes number of membership rows or members in the caller’s scope (integer). **Progress** describes completion percentage in the caller’s scope (integer).

#### MemberDto · 16

A positional record creates named contract properties. Enum fields carry numeric statuses, optional fields accept null, and collections represent arrays of related values.

- **16** · Defines the **MemberDto** HTTP record. **UserId** describes identifier of a person in a roster (integer). **FullName** describes display name of the person (text). **Email** describes account email address and login identity (text). **Designation** describes optional job title or designation (optional text). **JoinedAt** describes time the membership was added (date and time).

#### ProjectDetailDto · 17–18

A positional record creates named contract properties. Enum fields carry numeric statuses, optional fields accept null, and collections represent arrays of related values.

- **17** · Defines the **ProjectDetailDto** HTTP record. **Id** describes unique row or result identifier (integer). **Name** describes display name for this project or team (text). **Description** describes longer optional details (optional text). **StartDate** describes scheduled date on which work begins (date and time). **EndDate** describes optional target end date of the project (optional date and time).
- **18** · Adds fields to the current record. **Status** describes current workflow state (ProjectStatus). **ManagerId** describes identifier of the user who manages the project (integer). **ManagerName** describes name displayed for the project manager (text). **Members** describes collection of the roster records or names (collection of MemberDto).

#### HistoryDto · 19–20

A positional record creates named contract properties. Enum fields carry numeric statuses, optional fields accept null, and collections represent arrays of related values.

- **19** · Defines the **HistoryDto** HTTP record. **Id** describes unique row or result identifier (integer). **Action** describes human-readable description of an activity event (text). **PerformedBy** describes actor behind a recorded activity (text). **CreatedAt** describes time when the record was created (date and time).

#### AddMemberDto · 21

A positional record creates named contract properties. Enum fields carry numeric statuses, optional fields accept null, and collections represent arrays of related values.

- **21** · Defines the **AddMemberDto** HTTP record. **UserId** describes identifier of a person in a roster (integer).

#### AddMembersDto · 22

A positional record creates named contract properties. Enum fields carry numeric statuses, optional fields accept null, and collections represent arrays of related values.

- **22** · Defines the **AddMembersDto** HTTP record. **UserIds** describes array of selected account identifiers (array of integer).

#### TaskCreateDto · 23–25

A positional record creates named contract properties. Enum fields carry numeric statuses, optional fields accept null, and collections represent arrays of related values.

- **23** · Defines the **TaskCreateDto** HTTP record. **Title** describes short name of the task (text). **AssignedToId** describes identifier of the task assignee (optional integer). **DueDate** describes task deadline (optional date and time) and defaults to no value.
- **24** · Adds fields to the current record. **Priority** describes relative urgency of the task (TaskPriority) and defaults to **Normal** from **TaskPriority**. **TeamId** describes identifier of the related team (optional integer) and defaults to no value.
- **25** · Adds fields to the current record. **Description** describes longer optional details (optional text) and defaults to no value. **StartDate** describes scheduled date on which work begins (optional calendar date) and defaults to no value.

#### TaskStatusDto · 26

A positional record creates named contract properties. Enum fields carry numeric statuses, optional fields accept null, and collections represent arrays of related values.

- **26** · Defines the **TaskStatusDto** HTTP record. **Status** describes current workflow state (WorkStatus).

#### TaskReviewDto · 27

A positional record creates named contract properties. Enum fields carry numeric statuses, optional fields accept null, and collections represent arrays of related values.

- **27** · Defines the **TaskReviewDto** HTTP record. **Approve** describes boolean indicating approval or return/rejection (true/false value).

#### TaskDto · 28–32

A positional record creates named contract properties. Enum fields carry numeric statuses, optional fields accept null, and collections represent arrays of related values.

- **28** · Defines the **TaskDto** HTTP record. **Id** describes unique row or result identifier (integer). **Title** describes short name of the task (text). **AssignedToId** describes identifier of the task assignee (optional integer). **AssignedToName** describes display name returned for the assignee (optional text). **Status** describes current workflow state (WorkStatus).
- **29** · Adds fields to the current record. **DueDate** describes task deadline (optional date and time). **Priority** describes relative urgency of the task (TaskPriority). **ReviewedAt** describes time when the review decision was made (optional date and time).
- **30** · Adds fields to the current record. **TeamId** describes identifier of the related team (optional integer) and defaults to no value. **TeamName** describes team name (optional text) and defaults to no value. **Description** describes longer optional details (optional text) and defaults to no value.
- **31** · Adds fields to the current record. **StartDate** describes scheduled date on which work begins (optional calendar date) and defaults to no value.

#### RequestCreateDto · 33

A positional record creates named contract properties. Enum fields carry numeric statuses, optional fields accept null, and collections represent arrays of related values.

- **33** · Defines the **RequestCreateDto** HTTP record. **ProjectId** describes identifier of the owning project (integer). **EmployeeId** describes identifier of the requested employee (integer). **Note** describes optional explanation for a staffing request (optional text).

#### RequestReviewDto · 34

A positional record creates named contract properties. Enum fields carry numeric statuses, optional fields accept null, and collections represent arrays of related values.

- **34** · Defines the **RequestReviewDto** HTTP record. **Approve** describes boolean indicating approval or return/rejection (true/false value).

#### RequestDto · 35–37

A positional record creates named contract properties. Enum fields carry numeric statuses, optional fields accept null, and collections represent arrays of related values.

- **35** · Defines the **RequestDto** HTTP record. **Id** describes unique row or result identifier (integer). **ProjectId** describes identifier of the owning project (integer). **ProjectName** describes display name of the linked project (text). **EmployeeId** describes identifier of the requested employee (integer). **EmployeeName** describes display name of the requested employee (text).
- **36** · Adds fields to the current record. **RequestedBy** describes manager account or display name of the requester (text). **Note** describes optional explanation for a staffing request (optional text). **Status** describes current workflow state (RequestStatus). **CreatedAt** describes time when the record was created (date and time).

#### FileDto · 38–39

A positional record creates named contract properties. Enum fields carry numeric statuses, optional fields accept null, and collections represent arrays of related values.

- **38** · Defines the **FileDto** HTTP record. **Id** describes unique row or result identifier (integer). **FileName** describes user-facing file name (text). **Size** describes number of bytes in the file (large integer). **UploadedBy** describes uploader account or displayed name (text). **UploadedAt** describes UTC time of the upload (date and time).
- **39** · Adds fields to the current record. **TaskId** describes identifier of the linked task (optional integer) and defaults to no value.

#### ChartItem · 40

A positional record creates named contract properties. Enum fields carry numeric statuses, optional fields accept null, and collections represent arrays of related values.

- **40** · Defines the **ChartItem** HTTP record. **Label** describes text label displayed for a status or statistic (text). **Value** describes numeric count for the label (integer).

#### TeamCreateDto · 41

A positional record creates named contract properties. Enum fields carry numeric statuses, optional fields accept null, and collections represent arrays of related values.

- **41** · Defines the **TeamCreateDto** HTTP record. **Name** describes display name for this project or team (text). **TeamLeadId** describes identifier of the team’s lead account (integer). **EmployeeIds** describes array of employee identifiers chosen for the team (array of integer).

#### TeamUpdateDto · 42

A positional record creates named contract properties. Enum fields carry numeric statuses, optional fields accept null, and collections represent arrays of related values.

- **42** · Defines the **TeamUpdateDto** HTTP record. **Name** describes display name for this project or team (text). **TeamLeadId** describes identifier of the team’s lead account (integer). **EmployeeIds** describes array of employee identifiers chosen for the team (array of integer).

#### TeamMemberSummaryDto · 43

A positional record creates named contract properties. Enum fields carry numeric statuses, optional fields accept null, and collections represent arrays of related values.

- **43** · Defines the **TeamMemberSummaryDto** HTTP record. **UserId** describes identifier of a person in a roster (integer). **FullName** describes display name of the person (text). **Email** describes account email address and login identity (text). **Designation** describes optional job title or designation (optional text). **IsActive** describes whether the account is enabled (true/false value).

#### TeamDto · 44–47

A positional record creates named contract properties. Enum fields carry numeric statuses, optional fields accept null, and collections represent arrays of related values.

- **44** · Defines the **TeamDto** HTTP record. **Id** describes unique row or result identifier (integer). **ProjectId** describes identifier of the owning project (integer). **Name** describes display name for this project or team (text). **TeamLeadId** describes identifier of the team’s lead account (integer). **TeamLeadName** describes display name of the lead account (text).
- **45** · Adds fields to the current record. **ProjectName** describes display name of the linked project (text). **Members** describes collection of the roster records or names (collection of TeamMemberSummaryDto). **TotalTasks** describes total tasks (integer). **PendingTasks** describes pending tasks (integer).
- **46** · Adds fields to the current record. **InProgressTasks** describes in progress tasks (integer). **ReviewTasks** describes review tasks (integer). **CompletedTasks** describes completed tasks (integer). **OverdueTasks** describes overdue tasks (integer).
- **47** · Adds fields to the current record. **Resources** describes files associated with the team (collection of FileDto).

### backend.Api/DTOs/RegisterDto.cs

[Open original source](../backend.Api/DTOs/RegisterDto.cs)

Define an unused registration payload record.

It holds full name, email, password and designation. UsersController actually uses UserCreateDto, which includes a role. No registration action references RegisterDto.

#### Namespace and dependencies · 1–2

- **1** · Places these declarations in the **backend.Api.DTOs** namespace. Think of a namespace like a Java package for grouping types.

#### RegisterDto · 3–8

A positional record creates named contract properties. Enum fields carry numeric statuses, optional fields accept null, and collections represent arrays of related values.

- **3** · Starts the **RegisterDto** positional record. The constructor parameters become named properties.
- **4** · Adds fields to the current record. **FullName** describes display name of the person (text).
- **5** · Adds fields to the current record. **Email** describes account email address and login identity (text).
- **6** · Adds fields to the current record. **Password** describes incoming password text before verification or hashing (text).
- **7–8** · Adds fields to the current record. **Designation** describes optional job title or designation (text).


<a id="part-3"></a>

## Feature controllers

### backend.Api/Controllers/UsersController.cs

[Open original source](../backend.Api/Controllers/UsersController.cs)

Admin account maintenance and filtered employee, manager and lead lookups.

Create validates role, normalized email and password policy, then hashes. Update protects existing teams and open work before changing roles. Delete sets IsActive false. Lookups emit UserDto projections.

**Where the feature is called**

- **GetAll** GET /api/users. Roles Admin. Uses route parameters when present. Result 200 UserDto[]. Storage Users read. React caller App workspace / TeamPage.
- **Employees** GET /api/users/employees. Roles Admin, Manager. Uses route parameters when present. Result 200 UserDto[]. Storage Active Employees read. This action has no direct React caller.
- **Managers** GET /api/users/managers. Roles Admin. Uses route parameters when present. Result 200 UserDto[]. Storage Active Managers read. React caller App workspace / ProjectForm.
- **TeamLeads** GET /api/users/team-leads. Roles Admin, Manager. Uses route parameters when present. Result 200 UserDto[]. Storage Active Team Leads read. This action has no direct React caller.
- **Create** POST /api/users. Roles Admin. Input UserCreateDto. Result 200 UserDto, 400, 409. Storage Users insert. React caller TeamPage / UserForm.
- **Update** PUT /api/users/{id}. Roles Admin. Input UserUpdateDto. Result 204, 400, 404, 409. Storage Users update; Teams, TeamMembers, ProjectTasks checks. React caller TeamPage / UserForm and activation toggle.
- **Delete** DELETE /api/users/{id}. Roles Admin. Uses route parameters when present. Result 204, 404, 409. Storage Set Users.IsActive false; led Teams check. This action has no direct React caller.

#### Dependencies and class state · 1–14

- **1** · Imports **Microsoft.AspNetCore.Authorization** so this file can use role and authentication attributes.
- **2** · Imports **Microsoft.AspNetCore.Mvc** so this file can use controller classes, binding attributes and HTTP result types.
- **3** · Imports **Microsoft.EntityFrameworkCore** so this file can use EF configuration and asynchronous database methods.
- **4** · Imports **System.ComponentModel.DataAnnotations** so this file can use its declared types by their shorter names.
- **5** · Imports **System.Text** so this file can use UTF-8 text encoding.
- **6** · Imports **backend.Api.Data** so this file can use the application DbContext.
- **7** · Imports **backend.Api.DTOs** so this file can use HTTP input and output types.
- **8** · Imports **backend.Api.Models** so this file can use database entity types and workflow enums.
- **10** · Places these declarations in the **backend.Api.Controllers** namespace. Think of a namespace like a Java package for grouping types.
- **12** · Enables ASP.NET API binding and automatic responses for invalid model input. Sets the controller route to **api/[controller]**. Requires a valid authenticated identity.
- **13–14** · Declares **UsersController**. Its primary constructor receives **db** of type **AppDbContext**. It extends **ControllerBase**.

#### GetAll · 15–21

Order all accounts by name, project public fields and return an array.

- **15** · Handles HTTP GET. Requires an authenticated identity with one of these roles — Admin.
- **16** · Declares **GetAll**. It asynchronously produces an HTTP result. The expression supplies its result.
- **17** · Continues the **GetAll** operation. It orders values ascending. The fields involved include **FullName**.
- **18** · Continues the **GetAll** operation. It shapes the selected data. The fields involved include **Id**, **FullName**, **Email**, **Role**, **Designation**, **IsActive**.
- **19** · Continues the **GetAll** operation. It executes the query and gathers the results in a list.
- **21** · A developer comment records the intent of the following code. It has no runtime effect.

#### Employees · 22–27

Read active Employee rows ordered by name.

- **22** · Uses the route suffix or absolute override **employees**. Handles HTTP GET. Requires an authenticated identity with one of these roles — Admin, Manager.
- **23** · Declares **Employees**. It asynchronously produces an HTTP result. The expression supplies its result.
- **24** · Continues the **Employees** operation. It keeps rows matching the condition. The fields involved include **Role**, **Employee**, **IsActive**.
- **25** · Continues the **Employees** operation. It shapes the selected data. The fields involved include **Id**, **FullName**, **Email**, **Role**, **Designation**, **IsActive**.
- **26** · Continues the **Employees** operation. It executes the query and gathers the results in a list.

#### Managers · 28–33

Read active Manager rows ordered by name.

- **28** · Uses the route suffix or absolute override **managers**. Handles HTTP GET. Requires an authenticated identity with one of these roles — Admin.
- **29** · Declares **Managers**. It asynchronously produces an HTTP result. The expression supplies its result.
- **30** · Continues the **Managers** operation. It keeps rows matching the condition. The fields involved include **Role**, **Manager**, **IsActive**.
- **31** · Continues the **Managers** operation. It shapes the selected data. The fields involved include **Id**, **FullName**, **Email**, **Role**, **Designation**, **IsActive**.
- **32** · Continues the **Managers** operation. It executes the query and gathers the results in a list.

#### TeamLeads · 34–40

Read active TeamLead rows ordered by name.

- **34** · Uses the route suffix or absolute override **team-leads**. Handles HTTP GET. Requires an authenticated identity with one of these roles — Admin, Manager.
- **35** · Declares **TeamLeads**. It asynchronously produces an HTTP result. The expression supplies its result.
- **36** · Continues the **TeamLeads** operation. It keeps rows matching the condition. The fields involved include **Role**, **TeamLead**, **IsActive**.
- **37** · Continues the **TeamLeads** operation. It orders values ascending. The fields involved include **FullName**.
- **38** · Continues the **TeamLeads** operation. It shapes the selected data. The fields involved include **Id**, **FullName**, **Email**, **Role**, **Designation**, **IsActive**.
- **39** · Continues the **TeamLeads** operation. It executes the query and gathers the results in a list.

#### Create · 41–69

Validate name, password size, permitted role and email. Check duplicate email, hash secret, insert account and return UserDto.

- **41** · Handles HTTP POST. Requires an authenticated identity with one of these roles — Admin.
- **42–43** · Declares **Create** with **dto** (UserCreateDto). It asynchronously produces an HTTP result.
- **44** · Checks for missing or whitespace-only text before applying the following branch. The fields involved include **FullName**, **Email**.
- **45** · Ends the request with HTTP 400 and explains “Full name and email are required”.
- **46** · Checks for missing or whitespace-only text before applying the following branch. It counts UTF-8 bytes. The fields involved include **Password**.
- **47** · Ends the request with HTTP 400 and explains “Use at least 8 characters and at most 72 UTF-8 bytes for the password”.
- **48** · Runs the following branch only if this check succeeds. The fields involved include **Role**, **Manager**, **Employee**, **TeamLead**.
- **49** · Ends the request with HTTP 400 and explains “New team members must be Employees, Managers, or Team Leads”.
- **51** · Stores the result in **email**. It removes leading and trailing whitespace. The fields involved include **Email**.
- **52** · Runs the following branch only if this check succeeds.
- **53** · Ends the request with HTTP 400 and explains “Enter a valid email address”.
- **54** · Runs the following branch only if this check succeeds. It asks SQL whether any row matches. The fields involved include **Email**.
- **55** · Ends the request with HTTP 409 and explains “Email already exists”.
- **57–58** · Creates **user** to hold user.
- **59** · Sets **FullName** to the calculated value. It represents display name of the person. It removes leading and trailing whitespace. The fields involved include **FullName**.
- **60** · Sets **Email** to the calculated value. It represents account email address and login identity.
- **61** · Sets **Role** to **Role** from **dto**. It represents the account role, which determines what this identity may do. The fields involved include **Role**.
- **62** · Sets **Designation** to an absent value for blank text, or trims the text before storing it.
- **63–64** · Sets **PasswordHash** to the calculated value. It represents BCrypt value used for password verification. It computes a BCrypt hash. The fields involved include **Password**.
- **65** · Stages an insert in **Users**. EF sends it to SQL at SaveChangesAsync.
- **66** · The awaited operation writes tracked changes to the database.
- **67–68** · Returns HTTP 200 with the result data. The fields involved include **Id**, **FullName**, **Email**, **Role**, **Designation**, **IsActive**.

#### Update · 70–99

Load account, validate name/role/password and block role or activation changes that conflict with leadership/team/task responsibilities. Apply fields and optional hash, then save.

- **70** · Uses the route suffix or absolute override **{id}**. Handles HTTP PUT. Requires an authenticated identity with one of these roles — Admin.
- **71–72** · Declares **Update** with **id** (integer), **dto** (UserUpdateDto). It asynchronously produces an HTTP result.
- **73** · Waits for the operation and stores its result as **user**. It looks up a row by primary key.
- **74** · Checks the condition. If it applies, ends the request with HTTP 404 when the resource is missing, unavailable or outside the applicable scope.
- **75** · Checks the condition. If it applies, ends the request with HTTP 400 and explains “Full name is required”. The fields involved include **FullName**.
- **76** · Checks the condition. If it applies, ends the request with HTTP 400 and explains “Invalid user role”. It checks membership in the declared enum. The fields involved include **Role**.
- **77** · Checks for missing or whitespace-only text before applying the following branch. The fields involved include **NewPassword**.
- **78** · Continues the **Update** operation. It counts UTF-8 bytes. The fields involved include **NewPassword**.
- **79** · Ends the request with HTTP 400 and explains “Use at least 8 characters and at most 72 UTF-8 bytes for the password”.
- **80** · Runs the following branch only if this check succeeds. The fields involved include **Role**, **TeamLead**, **IsActive**.
- **81** · The awaited operation asks SQL whether any row matches. The fields involved include **Teams**, **TeamLeadId**.
- **82** · Ends the request with HTTP 409 and explains “Reassign this Team Lead's teams before changing their role or deactivating the account”.
- **83** · Runs the following branch only if this check succeeds. The fields involved include **Role**, **Employee**.
- **84** · The awaited operation asks SQL whether any row matches. The fields involved include **UserId**.
- **85** · Ends the request with HTTP 409 and explains “Remove this employee from teams before changing their role”.
- **86** · Runs the following branch only if this check succeeds. The fields involved include **Role**.
- **87–88** · The awaited operation asks SQL whether any row matches. The fields involved include **AssignedToId**.
- **89** · Ends the request with HTTP 409 and explains “Finish this account's open tasks before changing its role”.
- **90** · Sets **user.FullName** to the calculated value. It represents display name of the person. It removes leading and trailing whitespace. The fields involved include **FullName**, **Role**.
- **91** · Sets **Designation** to an absent value for blank text, or trims the text before storing it.
- **92** · Sets **user.IsActive** to **IsActive** from **dto**. It represents whether the account is enabled. The fields involved include **IsActive**.
- **93** · Checks for missing or whitespace-only text before applying the following branch. The fields involved include **NewPassword**.
- **94** · Sets **user.PasswordHash** to the calculated value. It represents BCrypt value used for password verification. It computes a BCrypt hash. The fields involved include **PasswordHash**, **NewPassword**.
- **95** · The awaited operation writes tracked changes to the database.
- **96–97** · Ends the request with HTTP 204 and sends an empty body.
- **99** · A developer comment records the intent of the following code. It has no runtime effect.

#### Delete · 100–111

Load account, check Team Lead responsibilities, then set IsActive false and persist.

- **100** · Uses the route suffix or absolute override **{id}**. Handles HTTP DELETE. Requires an authenticated identity with one of these roles — Admin.
- **101–102** · Declares **Delete** with **id** (integer). It asynchronously produces an HTTP result.
- **103** · Waits for the operation and stores its result as **user**. It looks up a row by primary key.
- **104** · Checks the condition. If it applies, ends the request with HTTP 404 when the resource is missing, unavailable or outside the applicable scope.
- **105** · Runs the following branch only if this check succeeds. It asks SQL whether any row matches. The fields involved include **Teams**, **TeamLeadId**.
- **106** · Ends the request with HTTP 409 and explains “Reassign this Team Lead's teams before deactivating the account”.
- **107** · Sets **user.IsActive** to false. It represents whether the account is enabled. The fields involved include **IsActive**.
- **108** · The awaited operation writes tracked changes to the database.
- **109–111** · Ends the request with HTTP 204 and sends an empty body.

<a id="projects-controller"></a>

### backend.Api/Controllers/ProjectsController.cs

[Open original source](../backend.Api/Controllers/ProjectsController.cs)

Manage project lifecycle, staffing and scoped history, and produce role-sensitive progress.

The project is the outer resource boundary. Project reads use VisibleTo first, then shape results for the role. Project writes have their own Admin or Manager rules. List progress averages 100 for Completed and 0 for all other visible tasks, and a project with no visible tasks yields zero. Setting the project status itself is a separate Admin operation.

**Where the feature is called**

- **GetAll** GET /api/projects. Requires authentication. Input ?status (optional). Result 200 ProjectListDto[]. Storage Projects, Users, memberships, ProjectTasks read. React caller App workspace / ProjectsPage.
- **Get** GET /api/projects/{id}. Requires authentication. Uses route parameters when present. Result 200 ProjectDetailDto, 404. Storage Projects, Users, memberships read. React caller App / ProjectView.
- **History** GET /api/projects/{id}/history. Roles Admin, Manager, Team Lead, Employee. Uses route parameters when present. Result 200 HistoryDto[], 404. Storage Projects and History read, scoped to relevant teams for lead. React caller App history / ProjectView.
- **Create** POST /api/projects. Roles Admin. Input ProjectSaveDto. Result 200 {id}, 400. Storage Manager check; insert Projects and History. React caller ProjectsPage / ProjectForm.
- **Update** PUT /api/projects/{id}. Roles Admin. Input ProjectSaveDto. Result 204, 400, 404, 409. Storage Projects update; check staffing; History insert. React caller ProjectView / ProjectForm.
- **Delete** DELETE /api/projects/{id}. Roles Admin. Uses route parameters when present. Result 204, 404. Storage Projects delete, subject to DB relations. This action has no direct React caller.
- **AddMember** POST /api/projects/{id}/members. Roles Admin, Manager. Input AddMemberDto. Result 200 empty, 404, 409. Storage ProjectMembers/History insert, Users and staffing check. This action has no direct React caller.
- **AddMembers** POST /api/projects/{id}/members/bulk. Roles Manager. Input AddMembersDto. Result 200 {addedCount}, 400, 404, 409. Storage ProjectMembers/History insert, check roster. React caller ProjectView / MemberForm.
- **RemoveMember** DELETE /api/projects/{id}/members/{userId}. Roles Admin, Manager. Uses route parameters when present. Result 204, 404, 409. Storage Remove TeamMembers and ProjectMembers; history insert and task check. React caller ProjectView.

#### Dependencies and class state · 1–13

- **1** · Imports **Microsoft.AspNetCore.Authorization** so this file can use role and authentication attributes.
- **2** · Imports **Microsoft.AspNetCore.Mvc** so this file can use controller classes, binding attributes and HTTP result types.
- **3** · Imports **Microsoft.EntityFrameworkCore** so this file can use EF configuration and asynchronous database methods.
- **4** · Imports **backend.Api.Data** so this file can use the application DbContext.
- **5** · Imports **backend.Api.DTOs** so this file can use HTTP input and output types.
- **6** · Imports **backend.Api.Helpers** so this file can use extension methods for identity, visibility and staffing.
- **7** · Imports **backend.Api.Models** so this file can use database entity types and workflow enums.
- **9** · Places these declarations in the **backend.Api.Controllers** namespace. Think of a namespace like a Java package for grouping types.
- **11** · Enables ASP.NET API binding and automatic responses for invalid model input. Sets the controller route to **api/[controller]**. Requires a valid authenticated identity.
- **12–13** · Declares **ProjectsController**. Its primary constructor receives **db** of type **AppDbContext**. It extends **ControllerBase**.

#### Log · 14–16

Stage a History row with project ID, action string and caller ID. The caller controls saving.

- **14** · Declares **Log** with **projectId** (integer), **action** (text). It returns no value. The expression supplies its result.
- **15** · Stages an insert in **History**. EF sends it to SQL at SaveChangesAsync.

#### GetAll · 17–38

Optionally filter ProjectStatus. Order by start date, project summary DTO and count roster or distinct led employees. Average completed task flags in the role-specific scope.

- **17** · Handles HTTP GET.
- **18–19** · Declares **GetAll** with **status** (optional ProjectStatus). It asynchronously produces an HTTP result.
- **20** · Starts a database expression for **q**. It applies the caller’s project or file visibility rules.
- **21** · Checks whether the optional value is present before applying the following branch. It keeps rows matching the condition. The fields involved include **Status**.
- **22** · Stores the result in **userId**. It extracts the caller’s account ID. The fields involved include **UserId**.
- **23** · Stores the result in **isTeamLead**. It checks the signed-in identity’s role. The fields involved include **TeamLead**.
- **24** · Stores the result in **isEmployee**. It checks the signed-in identity’s role. The fields involved include **Employee**.
- **26–28** · Creates **list** to hold list. It orders values descending, then shapes the selected data. The fields involved include **StartDate**.
- **29** · Continues the **GetAll** operation. It keeps rows matching the condition. The fields involved include **Teams**, **TeamLeadId**.
- **30–31** · Continues the **GetAll** operation. It flattens related collections into one sequence, then shapes the selected data, then removes duplicate values, then counts the relevant items. The fields involved include **Members**, **UserId**.
- **32** · Continues the **GetAll** operation. It keeps rows matching the condition. The fields involved include **Tasks**, **Team**.
- **33** · Continues the **GetAll** operation. The fields involved include **AssignedToId**.
- **34–35** · Continues the **GetAll** operation. It averages the selected values. The fields involved include **Status**.
- **36–37** · Returns HTTP 200 with the result data.

#### Get · 39–53

Project one visible project and associated members into DTOs. Limit lead roster to members of led teams. Return 404 if absent.

- **39** · Uses the route suffix or absolute override **{id}**. Handles HTTP GET.
- **40–41** · Declares **Get** with **id** (integer). It asynchronously produces an HTTP result.
- **42** · Stores the result in **userId**. It extracts the caller’s account ID. The fields involved include **UserId**.
- **43** · Stores the result in **isTeamLead**. It checks the signed-in identity’s role. The fields involved include **TeamLead**.
- **44–45** · Creates **p** to hold p. It applies the caller’s project or file visibility rules, then keeps rows matching the condition, then shapes the selected data. The fields involved include **Id**.
- **46** · Continues the **Get** operation. It keeps rows matching the condition, then looks for at least one match. The fields involved include **Members**, **Teams**, **TeamLeadId**.
- **47** · Continues the **Get** operation. It looks for at least one match. The fields involved include **Members**, **UserId**.
- **48–50** · Continues the **Get** operation. It shapes the selected data. The fields involved include **UserId**, **User**.
- **51–52** · Chooses between two outcomes according to the condition. It ends the request with HTTP 404 when the resource is missing, unavailable or outside the applicable scope in the first branch and returns HTTP 200 with the result data in the other branch.

#### History · 54–73

Validate project visibility. Lead query scopes team and legacy entries, orders by time and ID, takes eight, then emits HistoryDto rows.

- **54** · Uses the route suffix or absolute override **{id}/history**. Handles HTTP GET. Requires an authenticated identity with one of these roles — Admin, Manager, Team Lead, Employee.
- **55–56** · Declares **History** with **id** (integer). It asynchronously produces an HTTP result.
- **57** · Checks the condition. If it applies, ends the request with HTTP 404 when the resource is missing, unavailable or outside the applicable scope. It applies the caller’s project or file visibility rules, then asks SQL whether any row matches. The fields involved include **Id**.
- **58** · Starts a database expression for **history**. It keeps rows matching the condition. The fields involved include **ProjectId**.
- **59** · Stores the result in **isTeamLead**. It checks the signed-in identity’s role. The fields involved include **TeamLead**.
- **60–61** · Runs the following branch only if this check succeeds.
- **62** · Stores the result in **leadId**. It extracts the caller’s account ID. The fields involved include **UserId**.
- **63** · Sets **history** to the calculated value. It keeps rows matching the condition. The fields involved include **Team**.
- **64–66** · Continues the **History** operation. It checks the start of the action text. The fields involved include **PerformedById**, **Action**.
- **68** · Sets **history** to the calculated value. It orders values descending, then adds a descending tie-breaker. The fields involved include **CreatedAt**, **Id**.
- **69** · Runs the following branch only if this check succeeds. It limits the results to the first requested number.
- **70–72** · Returns HTTP 200 with the result data. It shapes the selected data.

#### Create · 74–96

Validate Manager role and active account. Save project to get its ID. Stage project creation in history, save again and return ID.

- **74** · Handles HTTP POST. Requires an authenticated identity with one of these roles — Admin.
- **75–76** · Declares **Create** with **dto** (ProjectSaveDto). It asynchronously produces an HTTP result.
- **77** · Runs the following branch only if this check succeeds. It asks SQL whether any row matches. The fields involved include **Id**, **ManagerId**.
- **78** · Continues the **Create** operation. The fields involved include **Role**, **Manager**, **IsActive**.
- **79** · Ends the request with HTTP 400 and explains “Selected user is not an active manager”.
- **81–82** · Creates **p** to hold p.
- **83** · Sets **Name** to **Name** from **dto**. It represents display name for this project or team. The fields involved include **Name**.
- **84** · Sets **Description** to **Description** from **dto**. It represents longer optional details. The fields involved include **Description**.
- **85** · Sets **StartDate** to **StartDate** from **dto**. It represents scheduled date on which work begins. The fields involved include **StartDate**.
- **86** · Sets **EndDate** to **EndDate** from **dto**. It represents optional target end date of the project. The fields involved include **EndDate**.
- **87** · Sets **Status** to **Status** from **dto**. It represents current workflow state. The fields involved include **Status**.
- **88–89** · Sets **ManagerId** to **ManagerId** from **dto**. It represents identifier of the user who manages the project. The fields involved include **ManagerId**.
- **90** · Stages an insert in **Projects**. EF sends it to SQL at SaveChangesAsync.
- **91–92** · The awaited operation writes tracked changes to the database.
- **93** · The awaited operation writes tracked changes to the database.
- **94–95** · Returns HTTP 200 with the result data. The fields involved include **Id**.

#### Update · 97–126

Validate status and active Manager. Acquire staffing transaction, find project, verify both employee and lead conflicts on reactivation, apply edits, log/save/commit.

- **97** · Uses the route suffix or absolute override **{id}**. Handles HTTP PUT. Requires an authenticated identity with one of these roles — Admin.
- **98–99** · Declares **Update** with **id** (integer), **dto** (ProjectSaveDto). It asynchronously produces an HTTP result.
- **100** · Checks the condition. If it applies, ends the request with HTTP 400 and explains “Invalid project status”. It checks membership in the declared enum. The fields involved include **Status**.
- **101** · Waits for the operation and stores its result as **transaction**. It opens the staffing transaction and acquires its SQL Server lock. Async disposal releases the resource on exit, including an early return.
- **102** · Waits for the operation and stores its result as **p**. It looks up a row by primary key.
- **103** · Checks the condition. If it applies, ends the request with HTTP 404 when the resource is missing, unavailable or outside the applicable scope.
- **104** · Runs the following branch only if this check succeeds. It asks SQL whether any row matches. The fields involved include **Id**, **ManagerId**.
- **105** · Continues the **Update** operation. The fields involved include **Role**, **Manager**, **IsActive**.
- **106** · Ends the request with HTTP 400 and explains “Selected user is not an active manager”.
- **107–108** · Runs the following branch only if this check succeeds. The fields involved include **Status**.
- **109** · Waits for the operation and stores its result as **employees**. It keeps rows matching the condition. The fields involved include **ProjectId**.
- **110** · Continues the **Update** operation. It shapes the selected data. The fields involved include **UserId**.
- **111** · Continues the **Update** operation. It combines results with duplicates removed, then keeps rows matching the condition, then shapes the selected data. The fields involved include **Team**, **UserId**.
- **112** · Continues the **Update** operation. It executes the query and gathers the results in an array.
- **113** · Waits for the operation and stores its result as **leads**. It keeps rows matching the condition. The fields involved include **Teams**, **ProjectId**.
- **114** · Continues the **Update** operation. It shapes the selected data, then removes duplicate values, then executes the query and gathers the results in an array. The fields involved include **TeamLeadId**.
- **115** · Runs the following branch only if this check succeeds. It checks whether selected employees already belong to another active project.
- **116** · The awaited operation checks whether selected leads already lead a team on another active project.
- **117–118** · Ends the request with HTTP 409 and explains “An employee or Team Lead already belongs to another active project”.
- **119** · Runs the following branch only if this check succeeds. The fields involved include **Status**.
- **120** · Sets **p.Name** to the calculated value. It represents display name for this project or team. The fields involved include **Name**, **Description**, **StartDate**.
- **121** · Sets **p.EndDate** to the calculated value. It represents optional target end date of the project. The fields involved include **EndDate**, **Status**, **ManagerId**.
- **122** · The awaited operation writes tracked changes to the database.
- **123** · The awaited operation commits the transaction.
- **124–125** · Ends the request with HTTP 204 and sends an empty body.

#### Delete · 127–137

Find project by ID. Mark it deleted and save. SQL relationships affect how dependent rows are treated.

- **127** · Uses the route suffix or absolute override **{id}**. Handles HTTP DELETE. Requires an authenticated identity with one of these roles — Admin.
- **128–129** · Declares **Delete** with **id** (integer). It asynchronously produces an HTTP result.
- **130** · Waits for the operation and stores its result as **p**. It looks up a row by primary key.
- **131–132** · Checks the condition. If it applies, ends the request with HTTP 404 when the resource is missing, unavailable or outside the applicable scope.
- **133** · The awaited operation writes tracked changes to the database.
- **134–135** · Ends the request with HTTP 204 and sends an empty body.
- **137** · A developer comment records the intent of the following code. It has no runtime effect.

#### AddMember · 138–157

Lock, check visible active project, duplicate member, active Employee and other active project. Stage link and history, save and commit.

- **138** · Uses the route suffix or absolute override **{id}/members**. Handles HTTP POST. Requires an authenticated identity with one of these roles — Admin, Manager.
- **139–140** · Declares **AddMember** with **id** (integer), **dto** (AddMemberDto). It asynchronously produces an HTTP result.
- **141** · Waits for the operation and stores its result as **transaction**. It opens the staffing transaction and acquires its SQL Server lock. Async disposal releases the resource on exit, including an early return.
- **142** · Verifies that the requested project is visible to the caller and active. If no row meets the rule, the next line rejects the request.
- **143** · Ends the request with HTTP 404 when the resource is missing, unavailable or outside the applicable scope.
- **144** · Runs the following branch only if this check succeeds. It asks SQL whether any row matches. The fields involved include **ProjectId**, **UserId**.
- **145** · Ends the request with HTTP 409 and explains “Already a member”.
- **146** · Waits for the operation and stores its result as **emp**. It takes the first matching result or the default value.
- **147** · Continues the **AddMember** operation. The fields involved include **Id**, **UserId**, **Role**, **Employee**, **IsActive**.
- **148** · Checks the condition. If it applies, ends the request with HTTP 404 and explains “Active employee not found”.
- **149** · Runs the following branch only if this check succeeds. It checks whether selected employees already belong to another active project. The fields involved include **Id**.
- **150** · Ends the request with HTTP 409 and explains “This employee already belongs to another active project”.
- **151–152** · Stages an insert in **ProjectMembers**. EF sends it to SQL at SaveChangesAsync.
- **153** · The awaited operation writes tracked changes to the database.
- **154** · The awaited operation commits the transaction.
- **155–156** · Returns HTTP 200 with an empty body.

#### AddMembers · 158–194

Distinct input IDs, reject empty input, then validate all selections. Skip existing project links, reject an all-existing request or other project conflicts, add links and history, return addedCount.

- **158** · Uses the route suffix or absolute override **{id}/members/bulk**. Handles HTTP POST. Requires an authenticated identity with one of these roles — Manager.
- **159–160** · Declares **AddMembers** with **id** (integer), **dto** (AddMembersDto). It asynchronously produces an HTTP result.
- **161** · Checks whether the required lookup or input produced no value before using it.
- **162** · Ends the request with HTTP 400 and explains “Select at least one employee”.
- **163** · Waits for the operation and stores its result as **transaction**. It opens the staffing transaction and acquires its SQL Server lock. Async disposal releases the resource on exit, including an early return.
- **164** · Verifies that the requested project is visible to the caller and active. If no row meets the rule, the next line rejects the request.
- **165** · Ends the request with HTTP 404 when the resource is missing, unavailable or outside the applicable scope.
- **167** · Stores the result in **userIds**. It removes duplicate values, then creates an array. The fields involved include **UserIds**.
- **168** · Waits for the operation and stores its result as **employees**.
- **169** · Continues the **AddMembers** operation. It keeps rows matching the condition, then tests membership in the given value or collection. The fields involved include **Id**, **Role**, **Employee**, **IsActive**.
- **170** · Continues the **AddMembers** operation. It executes the query and gathers the results in a list.
- **171** · Runs the following branch only if this check succeeds.
- **172** · Ends the request with HTTP 400 and explains “All selected users must be active employees”.
- **174** · Waits for the operation and stores its result as **existingIds**.
- **175** · Continues the **AddMembers** operation. It keeps rows matching the condition, then tests membership in the given value or collection. The fields involved include **ProjectId**, **UserId**.
- **176** · Continues the **AddMembers** operation. It shapes the selected data. The fields involved include **UserId**.
- **177** · Continues the **AddMembers** operation. It executes the query and gathers the results in a list.
- **178** · Stores the result in **existing**. It creates a set for efficient membership checks.
- **179** · Stores the result in **newMembers**. It keeps rows matching the condition, then tests membership in the given value or collection, then creates a list. The fields involved include **Id**.
- **180** · Runs the following branch only if this check succeeds.
- **181** · Ends the request with HTTP 409 and explains “All selected employees are already in this project”.
- **182** · Runs the following branch only if this check succeeds. It checks whether selected employees already belong to another active project, then shapes the selected data, then creates an array. The fields involved include **Id**.
- **183** · Ends the request with HTTP 409 and explains “A selected employee already belongs to another active project”.
- **185–186** · Continues the **AddMembers** operation. It stages multiple inserts, then shapes the selected data.
- **187–188** · Runs the following body for each **employee** in the collection.
- **190** · The awaited operation writes tracked changes to the database.
- **191** · The awaited operation commits the transaction.
- **192–193** · Returns HTTP 200 with the result data.

#### RemoveMember · 195–216

Lock, locate the membership, block open tasks, remove matching team memberships and project link, save history and commit.

- **195** · Uses the route suffix or absolute override **{id}/members/{userId}**. Handles HTTP DELETE. Requires an authenticated identity with one of these roles — Admin, Manager.
- **196–197** · Declares **RemoveMember** with **id** (integer), **userId** (integer). It asynchronously produces an HTTP result.
- **198** · Waits for the operation and stores its result as **transaction**. It opens the staffing transaction and acquires its SQL Server lock. Async disposal releases the resource on exit, including an early return.
- **199** · Verifies that the requested project is visible to the caller and active. If no row meets the rule, the next line rejects the request.
- **200** · Ends the request with HTTP 404 when the resource is missing, unavailable or outside the applicable scope.
- **201** · Waits for the operation and stores its result as **m**. It loads the related entity into the result. The fields involved include **User**.
- **202** · Continues the **RemoveMember** operation. It takes the first matching result or the default value. The fields involved include **ProjectId**, **UserId**.
- **203** · Checks the condition. If it applies, ends the request with HTTP 404 when the resource is missing, unavailable or outside the applicable scope.
- **204** · Runs the following branch only if this check succeeds. It asks SQL whether any row matches. The fields involved include **ProjectId**.
- **205** · Continues the **RemoveMember** operation. The fields involved include **AssignedToId**, **Status**.
- **206** · Ends the request with HTTP 409 and explains “Reassign the employee's active tasks before removing them”.
- **207** · Waits for the operation and stores its result as **teamMembers**. It keeps rows matching the condition.
- **208–211** · Continues the **RemoveMember** operation. It executes the query and gathers the results in a list. The fields involved include **Team**, **UserId**.
- **212** · The awaited operation writes tracked changes to the database.
- **213** · The awaited operation commits the transaction.
- **214–216** · Ends the request with HTTP 204 and sends an empty body.

<a id="teams-controller"></a>

### backend.Api/Controllers/TeamsController.cs

[Open original source](../backend.Api/Controllers/TeamsController.cs)

Manage internal teams, eligible people, resources and presentation DTOs.

Two HTTP variants accept either JSON or multipart form data and funnel into shared methods. The underlying team consists of a name, a project, a lead and roster links. When the roster changes, set operations determine who was added or removed, and unfinished tasks can block removal. Optional resource files are written to disk and represented by database rows.

**Where the feature is called**

- **GetAll** GET /api/projects/{projectId}/teams. Requires authentication. Uses route parameters when present. Result 200 TeamDto[], 404. Storage Teams, membership, tasks and resources read. React caller App / ProjectView apart from Admin.
- **Mine** GET /api/teams/mine. Requires authentication. Uses route parameters when present. Result 200 TeamDto[], 403 on unrecognized role. Storage Visible teams and nested data read. This action has no direct React caller.
- **AvailablePeople** GET /api/projects/{projectId}/teams/available-people. Roles Manager. Uses route parameters when present. Result 200 UserDto[], 404. Storage Users, project/team membership and lead scope read. React caller ProjectView / TeamForm.
- **Create** POST /api/projects/{projectId}/teams. Roles Manager. Input TeamCreateDto JSON. Result 201 {id}, 400, 404, 409. Storage Teams, memberships and History insert. React caller TeamForm submits multipart instead.
- **CreateWithResources** POST /api/projects/{projectId}/teams. Roles Manager. Input Multipart name, teamLeadId, employeeIds, resources. Result 201 {id}, 400, 404, 409. Storage Same as JSON plus Files and Uploads. React caller ProjectView / TeamForm.
- **Update** PUT /api/projects/{projectId}/teams/{teamId}. Roles Manager. Input TeamUpdateDto JSON. Result 204, 400, 404, 409. Storage Teams and memberships update, History insert. React caller TeamForm submits multipart instead.
- **UpdateWithResources** PUT /api/projects/{projectId}/teams/{teamId}. Roles Manager. Input Multipart name, teamLeadId, employeeIds, resources. Result 204, 400, 404, 409. Storage Same as JSON plus optional Files and Uploads. React caller ProjectView / TeamForm.

#### Dependencies and class state · 1–14

- **1** · Imports **Microsoft.AspNetCore.Authorization** so this file can use role and authentication attributes.
- **2** · Imports **Microsoft.AspNetCore.Mvc** so this file can use controller classes, binding attributes and HTTP result types.
- **3** · Imports **Microsoft.EntityFrameworkCore** so this file can use EF configuration and asynchronous database methods.
- **4** · Imports **Microsoft.EntityFrameworkCore.Storage** so this file can use the EF database transaction interface.
- **5** · Imports **backend.Api.Data** so this file can use the application DbContext.
- **6** · Imports **backend.Api.DTOs** so this file can use HTTP input and output types.
- **7** · Imports **backend.Api.Helpers** so this file can use extension methods for identity, visibility and staffing.
- **8** · Imports **backend.Api.Models** so this file can use database entity types and workflow enums.
- **10** · Places these declarations in the **backend.Api.Controllers** namespace. Think of a namespace like a Java package for grouping types.
- **12** · Enables ASP.NET API binding and automatic responses for invalid model input. Sets the controller route to **api/projects/{projectId}/teams**. Requires a valid authenticated identity.
- **13–14** · Declares **TeamsController**. Its primary constructor receives **db** of type **AppDbContext**, **env** of type **IWebHostEnvironment**. It extends **ControllerBase**.

#### GetAll · 15–30

Check visible project. Limit TeamLead and Employee to their teams. Project using ToTeamDtos and sort by team name.

- **15** · Handles HTTP GET.
- **16–17** · Declares **GetAll** with **projectId** (integer). It asynchronously produces an HTTP result.
- **18** · Verifies that the requested project is visible to the caller. If no row meets the rule, the next line rejects the request.
- **19** · Ends the request with HTTP 404 when the resource is missing, unavailable or outside the applicable scope.
- **21** · Starts a database expression for **teams**. It keeps rows matching the condition. The fields involved include **Teams**, **ProjectId**.
- **22** · Branches according to the caller’s role before applying the following branch. It checks the signed-in identity’s role. The fields involved include **TeamLead**.
- **23** · Sets **teams** to the calculated value. It keeps rows matching the condition, then extracts the caller’s account ID. The fields involved include **TeamLeadId**, **UserId**.
- **24** · Branches according to the caller’s role before applying the following branch. It checks the signed-in identity’s role. The fields involved include **Employee**.
- **25** · Sets **teams** to the calculated value. It keeps rows matching the condition, then looks for at least one match, then extracts the caller’s account ID. The fields involved include **Members**, **UserId**.
- **27** · Waits for the operation and stores its result as **result**. It executes the query and gathers the results in a list.
- **28–29** · Returns HTTP 200 with the result data. It orders values ascending. The fields involved include **Name**.

#### Mine · 31–48

Start with visible project IDs, apply role scope and return teams ordered by project and name.

- **31** · Uses the route suffix or absolute override **~/api/teams/mine**. Handles HTTP GET.
- **32–33** · Declares **Mine**. It asynchronously produces an HTTP result.
- **34** · Starts a database expression for **projectIds**. It applies the caller’s project or file visibility rules, then shapes the selected data. The fields involved include **Id**.
- **35** · Starts a database expression for **teams**. It keeps rows matching the condition, then tests membership in the given value or collection. The fields involved include **Teams**, **ProjectId**.
- **36** · Branches according to the caller’s role before applying the following branch. It checks the signed-in identity’s role. The fields involved include **Manager**.
- **37** · Sets **teams** to the calculated value. It keeps rows matching the condition, then extracts the caller’s account ID. The fields involved include **Project**, **UserId**.
- **38** · Branches according to the caller’s role before applying the following branch. It checks the signed-in identity’s role. The fields involved include **TeamLead**.
- **39** · Sets **teams** to the calculated value. It keeps rows matching the condition, then extracts the caller’s account ID. The fields involved include **TeamLeadId**, **UserId**.
- **40** · Branches according to the caller’s role before applying the following branch. It checks the signed-in identity’s role. The fields involved include **Employee**.
- **41** · Sets **teams** to the calculated value. It keeps rows matching the condition, then looks for at least one match, then extracts the caller’s account ID. The fields involved include **Members**, **UserId**.
- **42** · Branches according to the caller’s role before applying the following branch. It checks the signed-in identity’s role.
- **43** · Ends the request with HTTP 403 because the authenticated caller lacks permission.
- **45** · Waits for the operation and stores its result as **result**. It executes the query and gathers the results in a list.
- **46–47** · Returns HTTP 200 with the result data. It orders values ascending, then adds an ascending tie-breaker. The fields involved include **ProjectName**, **Name**.

#### AvailablePeople · 49–65

Check project visibility and exclude employees/leads assigned to another active project. Return eligible active users as UserDto.

- **49** · Uses the route suffix or absolute override **available-people**. Handles HTTP GET. Requires an authenticated identity with one of these roles — Manager.
- **50–51** · Declares **AvailablePeople** with **projectId** (integer). It asynchronously produces an HTTP result.
- **52** · Verifies that the requested project is visible to the caller. If no row meets the rule, the next line rejects the request.
- **53** · Ends the request with HTTP 404 when the resource is missing, unavailable or outside the applicable scope.
- **55** · Starts a database expression for **busyEmployees**.
- **56** · Starts a database expression for **busyLeads**.
- **57** · Waits for the operation and stores its result as **people**. It keeps rows matching the condition. The fields involved include **IsActive**.
- **58** · Continues the **AvailablePeople** operation. It tests membership in the given value or collection. The fields involved include **Role**, **Employee**, **Id**.
- **59** · Continues the **AvailablePeople** operation. It tests membership in the given value or collection. The fields involved include **Role**, **TeamLead**, **Id**.
- **60** · Continues the **AvailablePeople** operation. It orders values ascending. The fields involved include **FullName**.
- **61** · Continues the **AvailablePeople** operation. It shapes the selected data. The fields involved include **Id**, **FullName**, **Email**, **Role**, **Designation**, **IsActive**.
- **62** · Continues the **AvailablePeople** operation. It executes the query and gathers the results in a list.
- **63–64** · Returns HTTP 200 with the result data.

#### Create · 66–69

Dispatch JSON body DTO to CreateTeam with an empty resource list.

- **66** · Handles HTTP POST. Requires an authenticated identity with one of these roles — Manager. Selects this handler for application/json input.
- **67–68** · Declares **Create** with **projectId** (integer), **dto** (TeamCreateDto). It asynchronously produces an HTTP result. The expression supplies its result.

#### CreateWithResources · 70–74

Bind roster scalars and uploaded files from multipart, build a DTO and forward to CreateTeam.

- **70** · Handles HTTP POST. Requires an authenticated identity with one of these roles — Manager. Selects this handler for multipart/form-data input. Sets the request size limit to 25,000,000 bytes.
- **71** · Declares **CreateWithResources** with **projectId** (integer), **name** (text). It asynchronously produces an HTTP result.
- **72–73** · Continues the **CreateWithResources** operation.

#### CreateTeam · 75–117

Check sizes and acquire staffing lock. Validate project, lead, duplicate team name, active distinct employees and conflicts. Add project links, team roster and history, then SaveTeam.

- **75–76** · Declares **CreateTeam** with **projectId** (integer), **dto** (TeamCreateDto), **resources** (collection of IFormFile). It asynchronously produces an HTTP result.
- **77** · Runs the following branch only if this check succeeds. It checks size limits and nonempty uploads.
- **78** · Ends the request with HTTP 400 and explains “Choose nonempty resources of up to 20 MB each and up to 24 MB total”.
- **79** · Waits for the operation and stores its result as **transaction**. It opens the staffing transaction and acquires its SQL Server lock. Async disposal releases the resource on exit, including an early return.
- **80–81** · Verifies that the requested project is visible to the caller. If no row meets the rule, the next line rejects the request.
- **82** · Ends the request with HTTP 404 when the resource is missing, unavailable or outside the applicable scope.
- **83** · Checks for missing or whitespace-only text before applying the following branch. It removes leading and trailing whitespace. The fields involved include **Name**.
- **84** · Ends the request with HTTP 400 and explains “Team name must be between 1 and 120 characters”.
- **85** · Runs the following branch only if this check succeeds. The fields involved include **TeamLeadId**.
- **86** · Ends the request with HTTP 400 and explains “Select an active Team Lead”.
- **87** · Runs the following branch only if this check succeeds. It asks SQL whether any row matches. The fields involved include **Teams**.
- **88** · Continues the **CreateTeam** operation. It removes leading and trailing whitespace. The fields involved include **ProjectId**, **Name**.
- **89** · Ends the request with HTTP 409 and explains “A team with this name already exists in the project”.
- **91** · Stores the result in **employeeIds**. It removes duplicate values, then creates an array. The fields involved include **EmployeeIds**.
- **92** · Runs the following branch only if this check succeeds.
- **93** · Ends the request with HTTP 400 and explains “All team members must be active employees”.
- **94** · Runs the following branch only if this check succeeds. It checks whether selected leads already lead a team on another active project. The fields involved include **TeamLeadId**.
- **95** · The awaited operation checks whether selected employees already belong to another active project.
- **96** · Ends the request with HTTP 409 and explains “The Team Lead or a selected employee already belongs to another active project”.
- **97** · The awaited operation stages missing project-membership links.
- **99–100** · Creates **team** to hold team.
- **101** · Sets **ProjectId** to the calculated value. It represents identifier of the owning project.
- **102** · Sets **Name** to the calculated value. It represents display name for this project or team. It removes leading and trailing whitespace. The fields involved include **Name**.
- **103** · Sets **TeamLeadId** to **TeamLeadId** from **dto**. It represents identifier of the team’s lead account. The fields involved include **TeamLeadId**.
- **104–105** · Sets **Members** to the calculated value. It represents collection of the roster records or names. It shapes the selected data, then creates a list.
- **106** · Stages an insert in **Teams**. EF sends it to SQL at SaveChangesAsync.
- **107–108** · Stages an insert in **History**. EF sends it to SQL at SaveChangesAsync.
- **109** · Sets **ProjectId** to the calculated value. It represents identifier of the owning project.
- **110** · Sets **Team** to the calculated value. It represents navigation to the related team.
- **111** · Sets **PerformedById** to the calculated value. It represents identifier of the account that performed the action. It extracts the caller’s account ID. The fields involved include **UserId**.
- **112–113** · Sets **Action** to the calculated value. It represents human-readable description of an activity event. The fields involved include **Name**.
- **114** · Waits for the asynchronous operation before continuing.
- **115–116** · Returns HTTP 201 with the created identifier and builds a Location URL from the named action. The fields involved include **Id**.

#### Update · 118–121

Dispatch JSON update DTO to shared UpdateTeam with no new files.

- **118** · Uses the route suffix or absolute override **{teamId}**. Handles HTTP PUT. Requires an authenticated identity with one of these roles — Manager. Selects this handler for application/json input.
- **119–120** · Declares **Update** with **projectId** (integer), **teamId** (integer), **dto** (TeamUpdateDto). It asynchronously produces an HTTP result. The expression supplies its result.

#### UpdateWithResources · 122–126

Build a TeamUpdateDto from multipart roster values and pass resources to UpdateTeam.

- **122** · Uses the route suffix or absolute override **{teamId}**. Handles HTTP PUT. Requires an authenticated identity with one of these roles — Manager. Selects this handler for multipart/form-data input. Sets the request size limit to 25,000,000 bytes.
- **123** · Declares **UpdateWithResources** with **projectId** (integer), **teamId** (integer), **name** (text). It asynchronously produces an HTTP result.
- **124–125** · Continues the **UpdateWithResources** operation.

#### UpdateTeam · 127–185

Lock and load the team with roster. Validate name/lead and calculate added and removed IDs with sets. Guard open work before removing employees or changing lead. Update fields, stage roster/project links and history, then SaveTeam.

- **127–128** · Declares **UpdateTeam** with **projectId** (integer), **teamId** (integer), **dto** (TeamUpdateDto), **resources** (collection of IFormFile). It asynchronously produces an HTTP result.
- **129** · Runs the following branch only if this check succeeds. It checks size limits and nonempty uploads.
- **130** · Ends the request with HTTP 400 and explains “Choose nonempty resources of up to 20 MB each and up to 24 MB total”.
- **131** · Waits for the operation and stores its result as **transaction**. It opens the staffing transaction and acquires its SQL Server lock. Async disposal releases the resource on exit, including an early return.
- **132–133** · Verifies that the requested project is visible to the caller. If no row meets the rule, the next line rejects the request.
- **134** · Ends the request with HTTP 404 when the resource is missing, unavailable or outside the applicable scope.
- **135** · Waits for the operation and stores its result as **team**. It loads the related entity into the result. The fields involved include **Teams**, **Members**.
- **136** · Continues the **UpdateTeam** operation. It takes the first matching result or the default value. The fields involved include **Id**, **ProjectId**.
- **137** · Checks the condition. If it applies, ends the request with HTTP 404 when the resource is missing, unavailable or outside the applicable scope.
- **138** · Checks for missing or whitespace-only text before applying the following branch. It removes leading and trailing whitespace. The fields involved include **Name**.
- **139** · Ends the request with HTTP 400 and explains “Team name must be between 1 and 120 characters”.
- **140** · Runs the following branch only if this check succeeds. The fields involved include **TeamLeadId**.
- **141** · Ends the request with HTTP 400 and explains “Select an active Team Lead”.
- **142** · Runs the following branch only if this check succeeds. It asks SQL whether any row matches. The fields involved include **Teams**, **ProjectId**.
- **143** · Continues the **UpdateTeam** operation. It removes leading and trailing whitespace. The fields involved include **Id**, **Name**.
- **144** · Ends the request with HTTP 409 and explains “A team with this name already exists in the project”.
- **146** · Stores the result in **employeeIds**. It removes duplicate values, then creates an array. The fields involved include **EmployeeIds**.
- **147** · Stores the result in **existingIds**. It shapes the selected data, then creates a set for efficient membership checks. The fields involved include **Members**, **UserId**.
- **148** · Stores the result in **addedIds**. It keeps rows matching the condition, then tests membership in the given value or collection, then creates an array.
- **149** · Runs the following branch only if this check succeeds.
- **150** · Ends the request with HTTP 400 and explains “New team members must be active employees”.
- **151** · Runs the following branch only if this check succeeds. The fields involved include **TeamLeadId**.
- **152** · The awaited operation checks whether selected leads already lead a team on another active project. The fields involved include **TeamLeadId**.
- **153** · The awaited operation checks whether selected employees already belong to another active project.
- **154** · Ends the request with HTTP 409 and explains “The Team Lead or a selected employee already belongs to another active project”.
- **156** · Stores the result in **requested**. It creates a set for efficient membership checks.
- **157** · Stores the result in **removedIds**. It keeps rows matching the condition, then tests membership in the given value or collection. The fields involved include **Members**, **UserId**.
- **158** · Continues the **UpdateTeam** operation. It shapes the selected data, then creates an array. The fields involved include **UserId**.
- **159** · Runs the following branch only if this check succeeds. It asks SQL whether any row matches.
- **160–161** · Continues the **UpdateTeam** operation. It tests membership in the given value or collection. The fields involved include **TeamId**, **AssignedToId**.
- **162** · Ends the request with HTTP 409 and explains “Finish the removed employees' open team tasks before saving this team”.
- **163** · Runs the following branch only if this check succeeds. It asks SQL whether any row matches. The fields involved include **TeamLeadId**.
- **164–165** · Continues the **UpdateTeam** operation. The fields involved include **TeamId**, **AssignedToId**, **TeamLeadId**.
- **166** · Ends the request with HTTP 409 and explains “Finish the current Team Lead's open team tasks before changing the lead”.
- **168** · The awaited operation stages missing project-membership links.
- **169** · Continues the **UpdateTeam** operation. It stages multiple deletions, then keeps rows matching the condition, then tests membership in the given value or collection. The fields involved include **Members**, **UserId**.
- **170–171** · Runs the following body for each **employeeId** in the collection.
- **173** · Sets **team.Name** to the calculated value. It represents display name for this project or team. It removes leading and trailing whitespace. The fields involved include **Name**.
- **174** · Sets **team.TeamLeadId** to **TeamLeadId** from **dto**. It represents identifier of the team’s lead account. The fields involved include **TeamLeadId**.
- **175–176** · Stages an insert in **History**. EF sends it to SQL at SaveChangesAsync.
- **177** · Sets **ProjectId** to the calculated value. It represents identifier of the owning project.
- **178** · Sets **TeamId** to **Id** from **team**. It represents identifier of the related team. The fields involved include **Id**.
- **179** · Sets **PerformedById** to the calculated value. It represents identifier of the account that performed the action. It extracts the caller’s account ID. The fields involved include **UserId**.
- **180–181** · Sets **Action** to the calculated value. It represents human-readable description of an activity event. The fields involved include **Name**.
- **182** · Waits for the asynchronous operation before continuing.
- **183–184** · Ends the request with HTTP 204 and sends an empty body.

#### HasInvalidResources · 186–189

Given upload files, return true if an item is empty, over 20 MB, or total size is over 24 MB.

- **186** · Declares **HasInvalidResources** with **resources** (collection of IFormFile). Its result type is true/false value. The expression supplies its result.
- **187** · Continues the **HasInvalidResources** operation. It looks for at least one match.
- **188** · Continues the **HasInvalidResources** operation. It adds the selected values.

#### SaveTeam · 190–227

Write resources with generated names, attach metadata, save SQL changes and commit the passed transaction. On failure delete newly written paths, then rethrow.

- **190–191** · Declares **SaveTeam** with **team** (Team), **resources** (collection of IFormFile), **transaction** (IDbContextTransaction). The caller waits for it to finish.
- **192** · Creates **storedPaths** to hold stored paths.
- **193–194** · Starts the protected block whose failures go to the matching catch.
- **195–196** · Runs the following branch only if this check succeeds.
- **197–198** · Stores the result in **folder**.
- **199–200** · Runs the following body for each **file** in the collection.
- **201** · Stores the result in **storedName**. It converts the value to display or claim text.
- **202** · Stores the result in **path**.
- **203–204** · Creates **stream** to hold stream. Async disposal releases the resource on exit, including an early return.
- **205–207** · The awaited operation streams bytes to the destination.
- **208** · Sets **ProjectId** to **ProjectId** from **team**. It represents identifier of the owning project. The fields involved include **ProjectId**.
- **209** · Sets **FileName** to the calculated value. It represents user-facing file name. It keeps just the display filename component. The fields involved include **FileName**.
- **210** · Sets **StoredName** to the calculated value. It represents server-generated name used to locate the stored bytes.
- **211** · Sets **ContentType** to the calculated value. It represents media type returned with a download. The fields involved include **ContentType**.
- **212** · Sets **Size** to **Length** from **file**. It represents number of bytes in the file.
- **213–216** · Sets **UploadedById** to the calculated value. It represents identifier of the uploader. It extracts the caller’s account ID. The fields involved include **UserId**.
- **217** · The awaited operation writes tracked changes to the database.
- **218–219** · The awaited operation commits the transaction.
- **220–221** · Begins failure handling if an operation in the try block raises an exception.
- **222–223** · Runs the following body for each **path** in the collection.
- **224–226** · Rethrows the original exception after cleanup.

#### IsActiveTeamLead · 228–231

Given a user ID, asynchronously check whether that active user has TeamLead role.

- **228** · Declares **IsActiveTeamLead** with **userId** (integer). Its result type is Task<bool>. The expression supplies its result.
- **229** · Continues the **IsActiveTeamLead** operation. It asks SQL whether any row matches. The fields involved include **Id**.
- **230** · Continues the **IsActiveTeamLead** operation. The fields involved include **Role**, **TeamLead**, **IsActive**.

#### AreActiveEmployees · 232–235

Count matches for employeeIds against active Employees and compare to the number of input IDs.

- **232** · Declares **AreActiveEmployees** with **employeeIds** (array of integer). Its result type is Task<bool>. The expression supplies its result.
- **233** · The awaited operation counts matching rows in SQL, then tests membership in the given value or collection. The fields involved include **Id**.
- **234** · Continues the **AreActiveEmployees** operation. The fields involved include **Role**, **Employee**, **IsActive**.

#### AddProjectMembers · 236–243

Query project links that already exist and stage only the missing employee IDs.

- **236–237** · Declares **AddProjectMembers** with **projectId** (integer), **employeeIds** (array of integer). The caller waits for it to finish.
- **238** · Waits for the operation and stores its result as **existing**. It keeps rows matching the condition. The fields involved include **ProjectId**.
- **239** · Continues the **AddProjectMembers** operation. It tests membership in the given value or collection, then shapes the selected data, then executes the query and gathers the results in a list. The fields involved include **UserId**.
- **240–242** · Continues the **AddProjectMembers** operation. It stages multiple inserts, then keeps values absent from the comparison set, then shapes the selected data.

#### ToTeamDtos · 244–269

Return an IQueryable projection with project/lead info, ordered members, status bucket counts, overdue tasks and role-filtered resources.

- **244–245** · Declares **ToTeamDtos** with **teams** (IQueryable<Team>). Its result type is IQueryable<TeamDto>.
- **246** · Stores the result in **canSeeResources**. It checks the signed-in identity’s role. The fields involved include **Employee**.
- **247–253** · Returns the computed value to its caller. It shapes the selected data.
- **254** · Continues the **ToTeamDtos** operation. It orders values ascending. The fields involved include **Members**, **User**.
- **255–257** · Continues the **ToTeamDtos** operation. It shapes the selected data. The fields involved include **UserId**, **User**.
- **258** · Continues the **ToTeamDtos** operation. It counts the relevant items. The fields involved include **Tasks**, **Status**.
- **259** · Continues the **ToTeamDtos** operation. It counts the relevant items. The fields involved include **Tasks**, **Status**.
- **260** · Continues the **ToTeamDtos** operation. It counts the relevant items. The fields involved include **Tasks**, **Status**.
- **261** · Continues the **ToTeamDtos** operation. It counts the relevant items. The fields involved include **Tasks**, **Status**.
- **262–263** · Continues the **ToTeamDtos** operation. It counts the relevant items. The fields involved include **Tasks**, **DueDate**.
- **264** · Continues the **ToTeamDtos** operation. It keeps rows matching the condition. The fields involved include **Resources**.
- **265** · Continues the **ToTeamDtos** operation. It orders values ascending. The fields involved include **FileName**.
- **266–269** · Continues the **ToTeamDtos** operation. It shapes the selected data. The fields involved include **Id**, **FileName**, **Size**.

<a id="tasks-controller"></a>

### backend.Api/Controllers/TasksController.cs

[Open original source](../backend.Api/Controllers/TasksController.cs)

Read, assign, start, submit and review project work.

Team Leads create a task with a valid team and assignee. A normal assignee starts Todo (1), moves to InProgress (2), and submits to InReview (4). Eligible reviewers return the task to InProgress or approve it as Completed (3). The historical numeric meaning of Completed explains why its value comes before InReview.

**Where the feature is called**

- **GetAll** GET /api/projects/{projectId}/tasks. Requires authentication. Uses route parameters when present. Result 200 TaskDto[], 404. Storage Projects and scoped ProjectTasks read. React caller App / ProjectView and lead workspace.
- **Create** POST /api/projects/{projectId}/tasks. Roles Team Lead. Input TaskCreateDto. Result 201 {id}, 400, 404. Storage ProjectTasks and History insert, roster checks. React caller ProjectView / TaskForm.
- **UpdateStatus** PUT /api/projects/{projectId}/tasks/{taskId}/status. Roles Manager, Team Lead, Employee. Input TaskStatusDto. Result 204, 400, 403, 404, 409. Storage ProjectTasks update and History insert. React caller TaskDetailsModal start or submit.
- **Review** PUT /api/projects/{projectId}/tasks/{taskId}/review. Roles Manager, Team Lead. Input TaskReviewDto. Result 204, 403, 404, 409. Storage ProjectTasks update and History insert. React caller TaskDetailsModal approve/return.

#### Dependencies and class state · 1–13

- **1** · Imports **Microsoft.AspNetCore.Authorization** so this file can use role and authentication attributes.
- **2** · Imports **Microsoft.AspNetCore.Mvc** so this file can use controller classes, binding attributes and HTTP result types.
- **3** · Imports **Microsoft.EntityFrameworkCore** so this file can use EF configuration and asynchronous database methods.
- **4** · Imports **backend.Api.Data** so this file can use the application DbContext.
- **5** · Imports **backend.Api.DTOs** so this file can use HTTP input and output types.
- **6** · Imports **backend.Api.Helpers** so this file can use extension methods for identity, visibility and staffing.
- **7** · Imports **backend.Api.Models** so this file can use database entity types and workflow enums.
- **9** · Places these declarations in the **backend.Api.Controllers** namespace. Think of a namespace like a Java package for grouping types.
- **11** · Enables ASP.NET API binding and automatic responses for invalid model input. Sets the controller route to **api/projects/{projectId}/tasks**. Requires a valid authenticated identity.
- **12–13** · Declares **TasksController**. Its primary constructor receives **db** of type **AppDbContext**. It extends **ControllerBase**.

#### GetAll · 14–30

Require visible project, scope Employee to assignments and Lead to led-team tasks, order by due date and project to TaskDto.

- **14** · Handles HTTP GET.
- **15–16** · Declares **GetAll** with **projectId** (integer). It asynchronously produces an HTTP result.
- **17** · Checks that this project ID is visible to the caller before allowing any task lookup.
- **19** · Starts a database expression for **tasks**. It keeps rows matching the condition. The fields involved include **ProjectId**.
- **20** · Branches according to the caller’s role before applying the following branch. It checks the signed-in identity’s role. The fields involved include **Employee**.
- **21** · For an Employee, keeps only tasks whose assignee ID equals the caller’s ID.
- **22** · Branches according to the caller’s role before applying the following branch. It checks the signed-in identity’s role. The fields involved include **TeamLead**.
- **23** · For a Team Lead, keeps only tasks linked to a team led by the caller.
- **25–29** · Returns HTTP 200 with the result data. It orders values ascending, then shapes the selected data. The fields involved include **DueDate**.

#### Create · 31–79

Lock staffing and validate title, deadline, start ordering, priority and assignee. Find led team containing the employee or select the lead themself. Insert task and history, save/commit and return the new ID.

- **31** · Handles HTTP POST. Requires an authenticated identity with one of these roles — Team Lead.
- **32–33** · Declares **Create** with **projectId** (integer), **dto** (TaskCreateDto). It asynchronously produces an HTTP result.
- **34** · Waits for the operation and stores its result as **transaction**. It opens the staffing transaction and acquires its SQL Server lock. Async disposal releases the resource on exit, including an early return.
- **35** · Verifies that the requested project is visible to the caller and active. If no row meets the rule, the next line rejects the request.
- **36** · Ends the request with HTTP 404 when the resource is missing, unavailable or outside the applicable scope.
- **37** · Checks the condition. If it applies, ends the request with HTTP 400 and explains “Task title is required”. The fields involved include **Title**.
- **38** · Checks the condition. If it applies, ends the request with HTTP 400 and explains “Task deadline is required”. The fields involved include **DueDate**.
- **39** · Rejects a start date later than the calendar date of the due date.
- **40** · Ends the request with HTTP 400 and explains “The deadline must be on or after the start date”.
- **41** · Checks the condition. If it applies, ends the request with HTTP 400 and explains “Task description must be 5000 characters or fewer”. The fields involved include **Description**.
- **42** · Checks the condition. If it applies, ends the request with HTTP 400 and explains “Invalid task priority”. It checks membership in the declared enum. The fields involved include **Priority**.
- **43** · Checks the condition. If it applies, ends the request with HTTP 400 and explains “Select a task assignee”. The fields involved include **AssignedToId**.
- **44** · Stores the result in **leadId**. It extracts the caller’s account ID. The fields involved include **UserId**.
- **45** · Stores the result in **assigneeId**. The fields involved include **AssignedToId**.
- **46** · Starts a database expression for **teams**. It keeps rows matching the condition. The fields involved include **Teams**, **ProjectId**, **TeamLeadId**.
- **47** · Checks whether the optional value is present before applying the following branch. It keeps rows matching the condition. The fields involved include **TeamId**, **Id**.
- **48** · Runs the following branch only if this check succeeds.
- **49** · For an assignee other than the lead, requires an active Employee in the chosen lead’s team roster.
- **50** · Continues the **Create** operation. The fields involved include **User**, **Employee**.
- **51** · Orders eligible teams by ID and picks the first. Casting the selected ID to an optional integer makes a missing team distinguishable from a real ID.
- **52** · Checks whether the required lookup or input produced no value before using it.
- **53** · Ends the request with HTTP 400 and explains “Select yourself or an active employee on one of your teams”.
- **55–56** · Creates **task** to hold task.
- **57** · Sets **ProjectId** to the calculated value. It represents identifier of the owning project.
- **58** · Sets **Title** to the calculated value. It represents short name of the task. It removes leading and trailing whitespace. The fields involved include **Title**.
- **59** · Sets **Description** to an absent value for blank text, or trims the text before storing it.
- **60** · Sets **AssignedToId** to **AssignedToId** from **dto**. It represents identifier of the task assignee. The fields involved include **AssignedToId**.
- **61** · Sets **AssignedById** to the calculated value. It represents identifier of the person assigning the task. It extracts the caller’s account ID. The fields involved include **UserId**.
- **62** · Sets **TeamId** to the calculated value. It represents identifier of the related team.
- **63** · Sets **StartDate** to **StartDate** from **dto**. It represents scheduled date on which work begins. The fields involved include **StartDate**.
- **64** · Sets **DueDate** to **DueDate** from **dto**. It represents task deadline. The fields involved include **DueDate**.
- **65–66** · Sets **Priority** to **Priority** from **dto**. It represents relative urgency of the task. The fields involved include **Priority**.
- **67** · Stages an insert in **ProjectTasks**. EF sends it to SQL at SaveChangesAsync.
- **68–69** · Stages an insert in **History**. EF sends it to SQL at SaveChangesAsync.
- **70** · Sets **ProjectId** to the calculated value. It represents identifier of the owning project.
- **71** · Sets **TeamId** to **TeamId** from **task**. It represents identifier of the related team. The fields involved include **TeamId**.
- **72** · Sets **PerformedById** to the calculated value. It represents identifier of the account that performed the action. It extracts the caller’s account ID. The fields involved include **UserId**.
- **73–74** · Sets **Action** to the calculated value. It represents human-readable description of an activity event. The fields involved include **Title**.
- **75** · Writes the new task and corresponding history together. EF also fills the generated task ID.
- **76** · The awaited operation commits the transaction.
- **77–78** · Returns HTTP 201 with the created identifier and builds a Location URL from the named action. The fields involved include **Id**.

#### UpdateStatus · 80–128

Find active visible project and task, validate the enum, branch by caller role/assignment and permitted transitions. Apply status, clear review metadata when the target is outside InReview, add history and save.

- **80** · Uses the route suffix or absolute override **{taskId}/status**. Handles HTTP PUT. Requires an authenticated identity with one of these roles — Manager, Team Lead, Employee.
- **81–82** · Declares **UpdateStatus** with **projectId** (integer), **taskId** (integer), **dto** (TaskStatusDto). It asynchronously produces an HTTP result.
- **83** · Verifies that the requested project is visible to the caller and active. If no row meets the rule, the next line rejects the request.
- **84** · Ends the request with HTTP 404 when the resource is missing, unavailable or outside the applicable scope.
- **85** · Checks the condition. If it applies, ends the request with HTTP 400 and explains “Invalid task status”. It checks membership in the declared enum. The fields involved include **Status**.
- **87** · Waits for the operation and stores its result as **task**. It takes the first matching result or the default value. The fields involved include **Id**, **ProjectId**.
- **88** · Checks the condition. If it applies, ends the request with HTTP 404 when the resource is missing, unavailable or outside the applicable scope.
- **90–91** · Enters the branch for an assignee with the Employee or Team Lead role. A Manager follows a separate branch.
- **92** · If the authenticated caller is not the assignee, ends the request with HTTP 403 because the authenticated caller lacks permission.
- **93** · Checks the condition. If it applies, ends the request with HTTP 409 and explains “Completed tasks cannot be reopened”. The fields involved include **Status**.
- **94** · If work is already waiting in review, rejects an attempt to move it to another state through this action.
- **95** · Ends the request with HTTP 409 and explains “The task is waiting for review”.
- **96** · If the task is Todo, requires InProgress as the next state.
- **97** · Ends the request with HTTP 400 and explains “Start a task before changing its status”.
- **98** · If submitting for review, requires the current state to be InProgress.
- **99** · Ends the request with HTTP 400 and explains “Move the task to In Progress before submitting it for review”.
- **100** · If the task is already InProgress, requires submission to review as the next state for this caller.
- **101–102** · Ends the request with HTTP 400 and explains “Submit an in-progress task for review”.
- **103–104** · In the Manager branch, rejects attempts to set InReview or Completed directly through the status endpoint.
- **105–106** · Ends the request with HTTP 400 and explains “Use the review endpoint to approve a task”.
- **107–108** · Runs the following branch only if this check succeeds. The fields involved include **Status**.
- **109–110** · Ends the request with HTTP 409 and explains “Completed tasks cannot be reopened”.
- **112** · Applies the requested status to the tracked task. EF persists it on SaveChangesAsync.
- **113–114** · Clears review fields when this status update targets a state other than InReview.
- **115** · Sets **task.ReviewedById** to no value. It represents identifier of the reviewing account. The fields involved include **ReviewedById**.
- **116–117** · Sets **task.ReviewedAt** to no value. It represents time when the review decision was made. The fields involved include **ReviewedAt**.
- **118–119** · Stages an insert in **History**. EF sends it to SQL at SaveChangesAsync.
- **120** · Sets **ProjectId** to the calculated value. It represents identifier of the owning project.
- **121** · Sets **TeamId** to **TeamId** from **task**. It represents identifier of the related team. The fields involved include **TeamId**.
- **122** · Sets **PerformedById** to the calculated value. It represents identifier of the account that performed the action. It extracts the caller’s account ID. The fields involved include **UserId**.
- **123–124** · Sets **Action** to the calculated value. It represents human-readable description of an activity event. The fields involved include **Title**, **Status**.
- **125** · The awaited operation writes tracked changes to the database.
- **126–127** · Ends the request with HTTP 204 and sends an empty body.

#### Review · 129–161

Find task under a visible active project. For Lead require an owned team and another assignee. InReview is required. Change status to Completed or InProgress, set reviewer/time, record history and save.

- **129** · Uses the route suffix or absolute override **{taskId}/review**. Handles HTTP PUT. Requires an authenticated identity with one of these roles — Manager, Team Lead.
- **130–131** · Declares **Review** with **projectId** (integer), **taskId** (integer), **dto** (TaskReviewDto). It asynchronously produces an HTTP result.
- **132** · Verifies that the requested project is visible to the caller and active. If no row meets the rule, the next line rejects the request.
- **133** · Ends the request with HTTP 404 when the resource is missing, unavailable or outside the applicable scope.
- **134** · Waits for the operation and stores its result as **task**. It takes the first matching result or the default value. The fields involved include **Id**, **ProjectId**.
- **135** · Checks the condition. If it applies, ends the request with HTTP 404 when the resource is missing, unavailable or outside the applicable scope.
- **136–137** · Branches according to the caller’s role before applying the following branch. It checks the signed-in identity’s role. The fields involved include **TeamLead**.
- **138–139** · Runs the following branch only if this check succeeds. It asks SQL whether any row matches. The fields involved include **Teams**, **Id**, **TeamId**.
- **140** · Ends the request with HTTP 403 because the authenticated caller lacks permission.
- **141–142** · Forbids a Team Lead to act as reviewer when that lead is also the task’s assignee.
- **143** · Checks the condition. If it applies, ends the request with HTTP 409 and explains “Only tasks in review can be approved or rejected”. The fields involved include **Status**.
- **145** · Approval changes the task to Completed. Returning work changes it to InProgress, allowing the assignee to revise and resubmit.
- **146** · Associates the decision with the authenticated reviewer’s user ID.
- **147** · Records the UTC time of the review decision.
- **149** · Stores the result in **reviewAction**. The fields involved include **Approve**.
- **150–151** · Stages an insert in **History**. EF sends it to SQL at SaveChangesAsync.
- **152** · Sets **ProjectId** to the calculated value. It represents identifier of the owning project.
- **153** · Sets **TeamId** to **TeamId** from **task**. It represents identifier of the related team. The fields involved include **TeamId**.
- **154** · Sets **PerformedById** to the calculated value. It represents identifier of the account that performed the action. It extracts the caller’s account ID. The fields involved include **UserId**.
- **155–156** · Sets **Action** to the calculated value. It represents human-readable description of an activity event. The fields involved include **Title**.
- **158** · The awaited operation writes tracked changes to the database.
- **159–161** · Ends the request with HTTP 204 and sends an empty body.

### backend.Api/Controllers/FilesController.cs

[Open original source](../backend.Api/Controllers/FilesController.cs)

List metadata, store uploads and return physical downloads.

Projects.VisibleTo checks project scope, then Files.VisibleTo checks attachment scope. Request limits, length checks and optional task ownership checks run before writing. SQL stores file metadata and history while generated names locate disk content.

**Where the feature is called**

- **List** GET /api/projects/{projectId}/files. Requires authentication. Input ?taskId (optional). Result 200 FileDto[], 404. Storage Projects and visible Files read. React caller TaskDetailsModal.
- **Upload** POST /api/projects/{projectId}/files. Roles Admin, Manager, Team Lead, Employee. Input Multipart file and optional taskId. Result 200 empty, 400, 403, 404. Storage Files and History insert; disk write. React caller TaskDetailsModal upload.
- **Download** GET /api/projects/{projectId}/files/{fileId}/download. Requires authentication. Uses route parameters when present. Result 200 bytes, 404. Storage Files read and disk streaming. React caller TaskDetailsModal and TeamSummaryCard.

#### Dependencies and class state · 1–15

- **1** · Imports **Microsoft.AspNetCore.Authorization** so this file can use role and authentication attributes.
- **2** · Imports **Microsoft.AspNetCore.Mvc** so this file can use controller classes, binding attributes and HTTP result types.
- **3** · Imports **Microsoft.EntityFrameworkCore** so this file can use EF configuration and asynchronous database methods.
- **4** · Imports **backend.Api.Data** so this file can use the application DbContext.
- **5** · Imports **backend.Api.DTOs** so this file can use HTTP input and output types.
- **6** · Imports **backend.Api.Helpers** so this file can use extension methods for identity, visibility and staffing.
- **7** · Imports **backend.Api.Models** so this file can use database entity types and workflow enums.
- **9** · Places these declarations in the **backend.Api.Controllers** namespace. Think of a namespace like a Java package for grouping types.
- **11** · Enables ASP.NET API binding and automatic responses for invalid model input. Sets the controller route to **api/projects/{projectId}/files**. Requires a valid authenticated identity.
- **12–13** · Declares **FilesController**. Its primary constructor receives **db** of type **AppDbContext**, **env** of type **IWebHostEnvironment**. It extends **ControllerBase**.
- **14** · Continues the **Dependencies and class state** operation.

#### List · 16–28

Check project scope, compose file scope, optionally constrain taskId, order recent first and return FileDto metadata.

- **16** · Handles HTTP GET.
- **17–18** · Declares **List** with **projectId** (integer), **taskId** (optional integer). It asynchronously produces an HTTP result.
- **19** · Checks the condition. If it applies, ends the request with HTTP 404 when the resource is missing, unavailable or outside the applicable scope. It applies the caller’s project or file visibility rules, then asks SQL whether any row matches. The fields involved include **Id**.
- **20** · Starts a database expression for **files**. It applies the caller’s project or file visibility rules, then keeps rows matching the condition. The fields involved include **ProjectId**.
- **21** · Checks whether the optional value is present before applying the following branch.
- **22** · Sets **files** to the calculated value. It keeps rows matching the condition. The fields involved include **TaskId**, **Value**.
- **24** · Returns HTTP 200 with the result data. It orders values descending. The fields involved include **UploadedAt**.
- **25–27** · Continues the **List** operation. It shapes the selected data. The fields involved include **Id**, **FileName**, **Size**.

#### Upload · 29–83

Validate project and size, check optional task within project and role ownership, then copy bytes to Uploads and stage file metadata and history.

- **29** · Handles HTTP POST. Requires an authenticated identity with one of these roles — Admin, Manager, Team Lead, Employee. Sets the request size limit to 25,000,000 bytes.
- **30–31** · Declares **Upload** with **projectId** (integer), **file** (uploaded file), **taskId** (optional integer). It asynchronously produces an HTTP result.
- **32** · Stores the result in **isAdmin**. It checks the signed-in identity’s role.
- **33** · Verifies that the requested project is visible to the caller. If no row meets the rule, the next line rejects the request.
- **34** · Continues the **Upload** operation. The fields involved include **Status**.
- **35** · Ends the request with HTTP 404 when the resource is missing, unavailable or outside the applicable scope.
- **36** · Checks the condition. If it applies, ends the request with HTTP 400 and explains “Select a file”.
- **37** · Checks the condition. If it applies, ends the request with HTTP 400 and explains “Empty file”.
- **38–40** · Checks the condition. If it applies, ends the request with HTTP 400 and explains “File must be 20 MB or smaller”.
- **41–42** · Checks whether the optional value is present before applying the following branch.
- **43** · Waits for the operation and stores its result as **task**. It loads the related entity into the result. The fields involved include **Team**.
- **44** · Continues the **Upload** operation. It takes the first matching result or the default value. The fields involved include **Id**, **Value**, **ProjectId**.
- **45** · Checks the condition. If it applies, ends the request with HTTP 404 and explains “Task not found in this project”.
- **46** · Branches according to the caller’s role before applying the following branch. It checks the signed-in identity’s role, then extracts the caller’s account ID. The fields involved include **Employee**, **AssignedToId**, **UserId**.
- **47** · Ends the request with HTTP 403 because the authenticated caller lacks permission.
- **48–49** · Branches according to the caller’s role before applying the following branch. It checks the signed-in identity’s role. The fields involved include **TeamLead**.
- **50** · Ends the request with HTTP 403 because the authenticated caller lacks permission.
- **51–52** · Sets **teamId** to **TeamId** from **task**. The fields involved include **TeamId**.
- **53–54** · Branches according to the caller’s role before applying the following branch. It checks the signed-in identity’s role. The fields involved include **Employee**, **TeamLead**.
- **55–58** · Ends the request with HTTP 400 and explains “Select a task to attach this deliverable”.
- **59** · Stores the result in **stored**. It extracts the filename extension. The fields involved include **FileName**.
- **60** · Waits for the asynchronous operation before continuing.
- **61** · The awaited operation streams bytes to the destination.
- **63–64** · Stages an insert in **Files**. EF sends it to SQL at SaveChangesAsync.
- **65** · Sets **ProjectId** to the calculated value. It represents identifier of the owning project.
- **66** · Sets **TaskId** to the calculated value. It represents identifier of the linked task.
- **67** · Sets **FileName** to the calculated value. It represents user-facing file name. It keeps just the display filename component. The fields involved include **FileName**.
- **68** · Sets **StoredName** to the calculated value. It represents server-generated name used to locate the stored bytes.
- **69** · Sets **ContentType** to **ContentType** from **file**. It represents media type returned with a download. The fields involved include **ContentType**.
- **70** · Sets **Size** to **Length** from **file**. It represents number of bytes in the file.
- **71–72** · Sets **UploadedById** to the calculated value. It represents identifier of the uploader. It extracts the caller’s account ID. The fields involved include **UserId**.
- **73–74** · Stages an insert in **History**. EF sends it to SQL at SaveChangesAsync.
- **75** · Sets **ProjectId** to the calculated value. It represents identifier of the owning project.
- **76** · Sets **TeamId** to the calculated value. It represents identifier of the related team.
- **77** · Sets **PerformedById** to the calculated value. It represents identifier of the account that performed the action. It extracts the caller’s account ID. The fields involved include **UserId**.
- **78–79** · Sets **Action** to the calculated value. It represents human-readable description of an activity event. The fields involved include **FileName**.
- **80** · The awaited operation writes tracked changes to the database.
- **81–82** · Returns HTTP 200 with an empty body.

#### Download · 84–93

Check visible project and file, build disk path using StoredName and return PhysicalFile if it exists.

- **84** · Uses the route suffix or absolute override **{fileId}/download**. Handles HTTP GET.
- **85–86** · Declares **Download** with **projectId** (integer), **fileId** (integer). It asynchronously produces an HTTP result.
- **87** · Checks the condition. If it applies, ends the request with HTTP 404 when the resource is missing, unavailable or outside the applicable scope. It applies the caller’s project or file visibility rules, then asks SQL whether any row matches. The fields involved include **Id**.
- **88** · Waits for the operation and stores its result as **f**. It applies the caller’s project or file visibility rules, then takes the first matching result or the default value. The fields involved include **Id**, **ProjectId**.
- **89** · Checks the condition. If it applies, ends the request with HTTP 404 when the resource is missing, unavailable or outside the applicable scope.
- **90** · Stores the result in **path**. The fields involved include **StoredName**.
- **91–93** · Chooses between two outcomes according to the condition. It streams a physical file with its content type and user-facing name in the first branch and ends the request with HTTP 404 when the resource is missing, unavailable or outside the applicable scope in the other branch. The fields involved include **ContentType**, **FileName**.

### backend.Api/Controllers/DashboardController.cs

[Open original source](../backend.Api/Controllers/DashboardController.cs)

Return read-only project, task, roster and file statistics.

Summary groups visible projects/tasks. TeamLead focuses on active led teams and open-work counts. Project first checks scope and reports appropriate task and member counts plus visible files.

**Where the feature is called**

- **Summary** GET /api/dashboard/summary. Requires authentication. Uses route parameters when present. Result 200 project/task aggregates, user/manager counts per role. Storage Projects, ProjectTasks, Users aggregate. React caller App / Overview.
- **TeamLead** GET /api/dashboard/team-lead. Roles Team Lead. Uses route parameters when present. Result 200 active-team, roster, status, overdue and workload counts. Storage Teams, TeamMembers and ProjectTasks aggregate. React caller App / TeamLeadDashboard.
- **Project** GET /api/dashboard/project/{id}. Requires authentication. Uses route parameters when present. Result 200 scoped task, member and file counts, 404. Storage Projects, tasks, memberships and Files aggregate. React caller App / ProjectView.

#### Dependencies and class state · 1–14

- **1** · Imports **Microsoft.AspNetCore.Authorization** so this file can use role and authentication attributes.
- **2** · Imports **Microsoft.AspNetCore.Mvc** so this file can use controller classes, binding attributes and HTTP result types.
- **3** · Imports **Microsoft.EntityFrameworkCore** so this file can use EF configuration and asynchronous database methods.
- **4** · Imports **backend.Api.Data** so this file can use the application DbContext.
- **5** · Imports **backend.Api.DTOs** so this file can use HTTP input and output types.
- **6** · Imports **backend.Api.Helpers** so this file can use extension methods for identity, visibility and staffing.
- **7** · Imports **backend.Api.Models** so this file can use database entity types and workflow enums.
- **9** · Places these declarations in the **backend.Api.Controllers** namespace. Think of a namespace like a Java package for grouping types.
- **11** · Enables ASP.NET API binding and automatic responses for invalid model input. Sets the controller route to **api/[controller]**. Requires a valid authenticated identity.
- **12–13** · Declares **DashboardController**. Its primary constructor receives **db** of type **AppDbContext**. It extends **ControllerBase**.
- **14** · A developer comment records the intent of the following code. It has no runtime effect.

#### Summary · 15–50

Group visible projects and scoped tasks by status and compute Admin-only organization counters. Return values and chart labels in an anonymous object.

- **15** · Uses the route suffix or absolute override **summary**. Handles HTTP GET.
- **16–17** · Declares **Summary**. It asynchronously produces an HTTP result.
- **18** · Waits for the operation and stores its result as **groups**. It applies the caller’s project or file visibility rules, then groups items by a common value. The fields involved include **Status**.
- **19** · Continues the **Summary** operation. It shapes the selected data, then counts the relevant items, then executes the query and gathers the results in a list.
- **21** · Stores the result in **chart**.
- **22** · Continues the **Summary** operation. It shapes the selected data, then converts the value to display or claim text.
- **24** · Starts a database expression for **visibleProjectIds**. It applies the caller’s project or file visibility rules, then shapes the selected data. The fields involved include **Id**.
- **25** · Starts a database expression for **taskQuery**. It keeps rows matching the condition, then tests membership in the given value or collection. The fields involved include **ProjectId**.
- **26** · Branches according to the caller’s role before applying the following branch. It checks the signed-in identity’s role. The fields involved include **Employee**.
- **27** · Sets **taskQuery** to the calculated value. It keeps rows matching the condition, then extracts the caller’s account ID. The fields involved include **AssignedToId**, **UserId**.
- **28** · Branches according to the caller’s role before applying the following branch. It checks the signed-in identity’s role. The fields involved include **TeamLead**.
- **29** · Sets **taskQuery** to the calculated value. It keeps rows matching the condition, then extracts the caller’s account ID. The fields involved include **Team**, **UserId**.
- **30** · Waits for the operation and stores its result as **taskGroups**. It groups items by a common value. The fields involved include **Status**.
- **31** · Continues the **Summary** operation. It shapes the selected data, then counts the relevant items, then executes the query and gathers the results in a list.
- **32** · Stores the result in **taskChart**.
- **33** · Continues the **Summary** operation. It shapes the selected data, then converts the value to display or claim text.
- **35** · Stores the result in **users**. It checks the signed-in identity’s role.
- **36–37** · Continues the **Summary** operation. It counts matching rows in SQL. The fields involved include **IsActive**, **Role**.
- **38** · Stores the result in **projectManagers**. It checks the signed-in identity’s role.
- **39–40** · Continues the **Summary** operation. It counts matching rows in SQL. The fields involved include **Role**, **Manager**, **IsActive**.
- **42–43** · Returns HTTP 200 with the result data.
- **44** · Sets **projectsByStatus** to the calculated value.
- **45** · Sets **tasksByStatus** to the calculated value.
- **46** · Sets **totalUsers** to the calculated value.
- **47–49** · Sets **totalProjectManagers** to the calculated value.

#### TeamLead · 51–76

Use active visible project IDs to select led teams, count status buckets, overdue tasks and unique employees.

- **51** · Uses the route suffix or absolute override **team-lead**. Handles HTTP GET. Requires an authenticated identity with one of these roles — Team Lead.
- **52–53** · Declares **TeamLead**. It asynchronously produces an HTTP result.
- **54** · Stores the result in **userId**. It extracts the caller’s account ID. The fields involved include **UserId**.
- **55** · Starts a database expression for **projectIds**. It applies the caller’s project or file visibility rules, then keeps rows matching the condition. The fields involved include **Status**.
- **56** · Continues the **TeamLead** operation. It shapes the selected data. The fields involved include **Id**.
- **57** · Starts a database expression for **teams**. It keeps rows matching the condition, then tests membership in the given value or collection. The fields involved include **Teams**, **TeamLeadId**, **ProjectId**.
- **58** · Stores the result in **teamIds**. It shapes the selected data. The fields involved include **Id**.
- **59** · Starts a database expression for **tasks**. It keeps rows matching the condition, then tests membership in the given value or collection. The fields involved include **TeamId**.
- **60** · Stores the current UTC time in **today**.
- **62–63** · Returns HTTP 200 with the result data.
- **64** · Sets **totalTeamMembers** to the calculated value. It keeps rows matching the condition, then tests membership in the given value or collection. The fields involved include **TeamId**.
- **65** · Continues the **TeamLead** operation. It shapes the selected data, then removes duplicate values, then counts matching rows in SQL. The fields involved include **UserId**.
- **66** · Sets **totalTasks** to the calculated value. It counts matching rows in SQL.
- **67** · Sets **pendingTasks** to the calculated value. It counts matching rows in SQL. The fields involved include **Status**.
- **68** · Sets **inProgressTasks** to the calculated value. It counts matching rows in SQL. The fields involved include **Status**.
- **69** · Sets **reviewTasks** to the calculated value. It counts matching rows in SQL. The fields involved include **Status**.
- **70** · Sets **completedTasks** to the calculated value. It counts matching rows in SQL. The fields involved include **Status**.
- **71–74** · Sets **overdueTasks** to the calculated value. It counts matching rows in SQL. The fields involved include **DueDate**.
- **76** · A developer comment records the intent of the following code. It has no runtime effect.

#### Project · 77–108

Check project visibility. Apply caller task scope, aggregate work and members and count accessible files.

- **77** · Uses the route suffix or absolute override **project/{id}**. Handles HTTP GET.
- **78–79** · Declares **Project** with **id** (integer). It asynchronously produces an HTTP result.
- **80** · Checks the condition. If it applies, ends the request with HTTP 404 when the resource is missing, unavailable or outside the applicable scope. It applies the caller’s project or file visibility rules, then asks SQL whether any row matches. The fields involved include **Id**.
- **82** · Starts a database expression for **projectTasks**. It keeps rows matching the condition. The fields involved include **ProjectId**.
- **83** · Branches according to the caller’s role before applying the following branch. It checks the signed-in identity’s role. The fields involved include **TeamLead**.
- **84** · Sets **projectTasks** to the calculated value. It keeps rows matching the condition.
- **85** · Continues the **Project** operation. It extracts the caller’s account ID. The fields involved include **Team**, **UserId**.
- **86** · Branches according to the caller’s role before applying the following branch. It checks the signed-in identity’s role. The fields involved include **Employee**.
- **87** · Sets **projectTasks** to the calculated value. It keeps rows matching the condition, then extracts the caller’s account ID. The fields involved include **AssignedToId**, **UserId**.
- **88** · Waits for the operation and stores its result as **groups**.
- **89** · Continues the **Project** operation. It groups items by a common value, then shapes the selected data, then counts the relevant items, then executes the query and gathers the results in a list. The fields involved include **Status**.
- **91** · Stores the result in **tasks**.
- **92** · Continues the **Project** operation. It shapes the selected data, then converts the value to display or claim text, then creates a list.
- **94** · Stores the result in **total**. It adds the selected values. The fields involved include **Value**.
- **95** · Stores the result in **done**. It takes the first matching item. The fields involved include **Label**.
- **97–98** · Returns HTTP 200 with the result data.
- **99** · Sets **tasksByStatus** to the calculated value.
- **100** · Sets **progress** to the calculated value.
- **101** · Sets **memberCount** to the calculated value. It checks the signed-in identity’s role. The fields involved include **TeamLead**.
- **102** · Continues the **Project** operation. It counts matching rows in SQL.
- **103** · Continues the **Project** operation. It extracts the caller’s account ID. The fields involved include **Team**, **UserId**.
- **104** · Continues the **Project** operation. It counts matching rows in SQL. The fields involved include **ProjectId**.
- **105–108** · Sets **fileCount** to the calculated value. It applies the caller’s project or file visibility rules, then counts matching rows in SQL. The fields involved include **ProjectId**.

### backend.Api/Controllers/RequestsController.cs

[Open original source](../backend.Api/Controllers/RequestsController.cs)

Provide API-only Manager staffing requests and Admin decisions.

GetAll filters Managers to their own requests. Create validates active ownership and employee, then blocks a current member or matching pending request. Review revalidates approval inside the staffing transaction and adds project membership and history.

**Where the feature is called**

- **GetAll** GET /api/requests. Roles Admin, Manager. Uses route parameters when present. Result 200 RequestDto[]. Storage Requests plus Project/User names read. This action has no direct React caller.
- **Create** POST /api/requests. Roles Manager. Input RequestCreateDto. Result 200 empty, 400, 403, 409. Storage Requests insert; ProjectMembers and Users check. This action has no direct React caller.
- **Review** PUT /api/requests/{id}/review. Roles Admin. Input RequestReviewDto. Result 204, 400, 404, 409. Storage Requests update, conditional ProjectMembers and History insert. This action has no direct React caller.

#### Dependencies and class state · 1–13

- **1** · Imports **Microsoft.AspNetCore.Authorization** so this file can use role and authentication attributes.
- **2** · Imports **Microsoft.AspNetCore.Mvc** so this file can use controller classes, binding attributes and HTTP result types.
- **3** · Imports **Microsoft.EntityFrameworkCore** so this file can use EF configuration and asynchronous database methods.
- **4** · Imports **backend.Api.Data** so this file can use the application DbContext.
- **5** · Imports **backend.Api.DTOs** so this file can use HTTP input and output types.
- **6** · Imports **backend.Api.Helpers** so this file can use extension methods for identity, visibility and staffing.
- **7** · Imports **backend.Api.Models** so this file can use database entity types and workflow enums.
- **9** · Places these declarations in the **backend.Api.Controllers** namespace. Think of a namespace like a Java package for grouping types.
- **11** · Enables ASP.NET API binding and automatic responses for invalid model input. Sets the controller route to **api/[controller]**. Requires a valid authenticated identity.
- **12–13** · Declares **RequestsController**. Its primary constructor receives **db** of type **AppDbContext**. It extends **ControllerBase**.

#### GetAll · 14–24

Select request projections in descending CreatedAt order. Admin sees all, Manager sees own requests.

- **14** · Handles HTTP GET. Requires an authenticated identity with one of these roles — Admin, Manager.
- **15–16** · Declares **GetAll**. It asynchronously produces an HTTP result.
- **17** · Starts a database expression for **q**. It keeps the query composable.
- **18** · Branches according to the caller’s role before applying the following branch. It checks the signed-in identity’s role, then keeps rows matching the condition, then extracts the caller’s account ID. The fields involved include **RequestedById**, **UserId**.
- **20–23** · Returns HTTP 200 with the result data. It orders values descending, then shapes the selected data. The fields involved include **CreatedAt**.

#### Create · 25–50

Require a Manager's active project and active Employee. Block existing project membership and matching pending request. Save as Pending.

- **25** · Handles HTTP POST. Requires an authenticated identity with one of these roles — Manager.
- **26–27** · Declares **Create** with **dto** (RequestCreateDto). It asynchronously produces an HTTP result.
- **28** · Stores the result in **me**. It extracts the caller’s account ID. The fields involved include **UserId**.
- **29–30** · Runs the following branch only if this check succeeds. It asks SQL whether any row matches. The fields involved include **Id**, **ProjectId**, **ManagerId**.
- **31** · Ends the request with HTTP 403 because the authenticated caller lacks permission.
- **32** · Runs the following branch only if this check succeeds. It asks SQL whether any row matches. The fields involved include **Id**, **EmployeeId**, **Role**, **Employee**, **IsActive**.
- **33** · Ends the request with HTTP 400 and explains “Invalid employee”.
- **34** · Runs the following branch only if this check succeeds. It asks SQL whether any row matches. The fields involved include **ProjectId**, **UserId**, **EmployeeId**.
- **35** · Ends the request with HTTP 409 and explains “Employee already in this project”.
- **36** · Runs the following branch only if this check succeeds. It asks SQL whether any row matches. The fields involved include **ProjectId**, **EmployeeId**.
- **37** · Continues the **Create** operation. The fields involved include **Status**.
- **38** · Ends the request with HTTP 409 and explains “A pending request already exists”.
- **40–41** · Stages an insert in **Requests**. EF sends it to SQL at SaveChangesAsync.
- **42** · Sets **ProjectId** to **ProjectId** from **dto**. It represents identifier of the owning project. The fields involved include **ProjectId**.
- **43** · Sets **EmployeeId** to **EmployeeId** from **dto**. It represents identifier of the requested employee. The fields involved include **EmployeeId**.
- **44** · Sets **RequestedById** to the calculated value. It represents identifier of the manager who submitted the request.
- **45–46** · Sets **Note** to **Note** from **dto**. It represents optional explanation for a staffing request. The fields involved include **Note**.
- **47** · The awaited operation writes tracked changes to the database.
- **48–49** · Returns HTTP 200 with an empty body.

#### Review · 51–85

Acquire staffing lock, require Pending request, set decision time/status, revalidate active staffing on approval and add membership/history. Commit and return 204.

- **51** · Uses the route suffix or absolute override **{id}/review**. Handles HTTP PUT. Requires an authenticated identity with one of these roles — Admin.
- **52–53** · Declares **Review** with **id** (integer), **dto** (RequestReviewDto). It asynchronously produces an HTTP result.
- **54** · Waits for the operation and stores its result as **transaction**. It opens the staffing transaction and acquires its SQL Server lock. Async disposal releases the resource on exit, including an early return.
- **55** · Waits for the operation and stores its result as **r**. It loads the related entity into the result. The fields involved include **Employee**, **Project**.
- **56** · Continues the **Review** operation. It takes the first matching result or the default value. The fields involved include **Id**.
- **57** · Checks the condition. If it applies, ends the request with HTTP 404 when the resource is missing, unavailable or outside the applicable scope.
- **58** · Checks the condition. If it applies, ends the request with HTTP 400 and explains “Already reviewed”. The fields involved include **Status**.
- **60** · Sets **r.Status** to the calculated value. It represents current workflow state. The fields involved include **Status**, **Approve**.
- **61** · Sets **r.ReviewedAt** to the current UTC time. It represents time when the review decision was made. The fields involved include **ReviewedAt**.
- **63–64** · Runs the following branch only if this check succeeds. The fields involved include **Approve**.
- **65–66** · Runs the following branch only if this check succeeds. The fields involved include **Project**, **Employee**.
- **67** · Ends the request with HTTP 409 and explains “Approval requires an active project and employee”.
- **68** · Runs the following branch only if this check succeeds. It checks whether selected employees already belong to another active project. The fields involved include **ProjectId**, **EmployeeId**.
- **69** · Ends the request with HTTP 409 and explains “This employee already belongs to another active project”.
- **70–71** · Runs the following branch only if this check succeeds. It asks SQL whether any row matches. The fields involved include **ProjectId**.
- **72** · Ends the request with HTTP 409 and explains “Employee already in this project”.
- **73** · Stages an insert in **ProjectMembers**. EF sends it to SQL at SaveChangesAsync.
- **74–75** · Stages an insert in **History**. EF sends it to SQL at SaveChangesAsync.
- **76** · Sets **ProjectId** to **ProjectId** from **r**. It represents identifier of the owning project. The fields involved include **ProjectId**.
- **77** · Sets **PerformedById** to the calculated value. It represents identifier of the account that performed the action. It extracts the caller’s account ID. The fields involved include **UserId**.
- **78–80** · Sets **Action** to the calculated value. It represents human-readable description of an activity event. The fields involved include **Employee**.
- **81** · The awaited operation writes tracked changes to the database.
- **82** · The awaited operation commits the transaction.
- **83–85** · Ends the request with HTTP 204 and sends an empty body.


<a id="part-4"></a>

## Database migrations and SQL

### backend.Api/Migrations/20261118053434_InitialCreate.cs

[Open original source](../backend.Api/Migrations/20261118053434_InitialCreate.cs)

Create the initial relational schema and its indexes.

Up creates users, projects, roster, work, files, requests and history in dependency order. Down drops the tables in a safe dependency order.

#### Dependencies and class state · 1–11

- **1** · Imports **System** so this file can use base .NET types such as DateTime.
- **2** · Imports **Microsoft.EntityFrameworkCore.Migrations** so this file can use versioned schema operations.
- **4** · Turns off nullable reference type warnings for this migration source.
- **6** · Places these declarations in the **backend.Api.Migrations** namespace. Think of a namespace like a Java package for grouping types.
- **8** · XML documentation connects this declaration to the base member’s documentation.
- **9–10** · Declares **_20261118053434_InitialCreate**. It extends **Migration**.
- **11** · XML documentation connects this declaration to the base member’s documentation.

#### Up · 12–275

Receive a MigrationBuilder and register the forward DDL or data migration operations whose names and arguments are shown below. EF applies these during database migration.

- **12–13** · Declares **Up** with **migrationBuilder** (MigrationBuilder). It returns no value.
- **14** · Registers a step that creates a table for **Users**.
- **15** · Gives the schema object the name **Users**.
- **16–17** · Declares the selected columns or a definition for them given here.
- **18** · Defines **Id** as SQL **int**. A value is required. This stores unique row or result identifier.
- **19** · Configures **SqlServer:Identity** with **1, 1**, so SQL Server supplies identity values.
- **20** · Defines **FullName** as SQL **nvarchar(max)**. A value is required. This stores display name of the person.
- **21** · Defines **Email** as SQL **nvarchar(450)**. A value is required. This stores account email address and login identity.
- **22** · Defines **PasswordHash** as SQL **nvarchar(max)**. A value is required. This stores BCrypt value used for password verification.
- **23** · Defines **Role** as SQL **int**. A value is required. This stores the account role, which determines what this identity may do.
- **24** · Defines **Designation** as SQL **nvarchar(max)**. It accepts NULL. This stores optional job title or designation.
- **25** · Defines **IsActive** as SQL **bit**. A value is required. This stores whether the account is enabled.
- **26–27** · Defines **CreatedAt** as SQL **datetime2**. A value is required. This stores time when the record was created.
- **28–29** · Starts the rules that protect the table.
- **30–31** · Defines the row identifier and enforces its uniqueness.
- **33** · Registers a step that creates a table for **Projects**.
- **34** · Gives the schema object the name **Projects**.
- **35–36** · Declares the selected columns or a definition for them given here.
- **37** · Defines **Id** as SQL **int**. A value is required. This stores unique row or result identifier.
- **38** · Configures **SqlServer:Identity** with **1, 1**, so SQL Server supplies identity values.
- **39** · Defines **Name** as SQL **nvarchar(max)**. A value is required. This stores display name for this project or team.
- **40** · Defines **Description** as SQL **nvarchar(max)**. It accepts NULL. This stores longer optional details.
- **41** · Defines **StartDate** as SQL **datetime2**. A value is required. This stores scheduled date on which work begins.
- **42** · Defines **EndDate** as SQL **datetime2**. It accepts NULL. This stores optional target end date of the project.
- **43** · Defines **Status** as SQL **int**. A value is required. This stores current workflow state.
- **44–45** · Defines **ManagerId** as SQL **int**. A value is required. This stores identifier of the user who manages the project.
- **46–47** · Starts the rules that protect the table.
- **48** · Defines the row identifier and enforces its uniqueness.
- **49** · Defines the relation to an existing row in another table.
- **50** · Gives the schema object the name **FK_Projects_Users_ManagerId**.
- **51** · Uses this column given here.
- **52** · Points the foreign key to the table **Users**.
- **53** · Points the foreign key to the key column **Id**.
- **54–55** · Sets delete behavior to **ReferentialAction.Restrict**.
- **57** · Registers a step that creates a table for **Files**.
- **58** · Gives the schema object the name **Files**.
- **59–60** · Declares the selected columns or a definition for them given here.
- **61** · Defines **Id** as SQL **int**. A value is required. This stores unique row or result identifier.
- **62** · Configures **SqlServer:Identity** with **1, 1**, so SQL Server supplies identity values.
- **63** · Defines **ProjectId** as SQL **int**. A value is required. This stores identifier of the owning project.
- **64** · Defines **FileName** as SQL **nvarchar(max)**. A value is required. This stores user-facing file name.
- **65** · Defines **StoredName** as SQL **nvarchar(max)**. A value is required. This stores server-generated name used to locate the stored bytes.
- **66** · Defines **ContentType** as SQL **nvarchar(max)**. A value is required. This stores media type returned with a download.
- **67** · Defines **Size** as SQL **bigint**. A value is required. This stores number of bytes in the file.
- **68** · Defines **UploadedById** as SQL **int**. A value is required. This stores identifier of the uploader.
- **69–70** · Defines **UploadedAt** as SQL **datetime2**. A value is required. This stores UTC time of the upload.
- **71–72** · Starts the rules that protect the table.
- **73** · Defines the row identifier and enforces its uniqueness.
- **74** · Defines the relation to an existing row in another table.
- **75** · Gives the schema object the name **FK_Files_Projects_ProjectId**.
- **76** · Uses this column given here.
- **77** · Points the foreign key to the table **Projects**.
- **78** · Points the foreign key to the key column **Id**.
- **79** · Sets delete behavior to **ReferentialAction.Cascade**.
- **80** · Defines the relation to an existing row in another table.
- **81** · Gives the schema object the name **FK_Files_Users_UploadedById**.
- **82** · Uses this column given here.
- **83** · Points the foreign key to the table **Users**.
- **84** · Points the foreign key to the key column **Id**.
- **85–86** · Sets delete behavior to **ReferentialAction.Restrict**.
- **88** · Registers a step that creates a table for **History**.
- **89** · Gives the schema object the name **History**.
- **90–91** · Declares the selected columns or a definition for them given here.
- **92** · Defines **Id** as SQL **int**. A value is required. This stores unique row or result identifier.
- **93** · Configures **SqlServer:Identity** with **1, 1**, so SQL Server supplies identity values.
- **94** · Defines **ProjectId** as SQL **int**. A value is required. This stores identifier of the owning project.
- **95** · Defines **Action** as SQL **nvarchar(max)**. A value is required. This stores human-readable description of an activity event.
- **96** · Defines **PerformedById** as SQL **int**. A value is required. This stores identifier of the account that performed the action.
- **97–98** · Defines **CreatedAt** as SQL **datetime2**. A value is required. This stores time when the record was created.
- **99–100** · Starts the rules that protect the table.
- **101** · Defines the row identifier and enforces its uniqueness.
- **102** · Defines the relation to an existing row in another table.
- **103** · Gives the schema object the name **FK_History_Projects_ProjectId**.
- **104** · Uses this column given here.
- **105** · Points the foreign key to the table **Projects**.
- **106** · Points the foreign key to the key column **Id**.
- **107** · Sets delete behavior to **ReferentialAction.Cascade**.
- **108** · Defines the relation to an existing row in another table.
- **109** · Gives the schema object the name **FK_History_Users_PerformedById**.
- **110** · Uses this column given here.
- **111** · Points the foreign key to the table **Users**.
- **112** · Points the foreign key to the key column **Id**.
- **113–114** · Sets delete behavior to **ReferentialAction.Restrict**.
- **116** · Registers a step that creates a table for **ProjectMembers**.
- **117** · Gives the schema object the name **ProjectMembers**.
- **118–119** · Declares the selected columns or a definition for them given here.
- **120** · Defines **Id** as SQL **int**. A value is required. This stores unique row or result identifier.
- **121** · Configures **SqlServer:Identity** with **1, 1**, so SQL Server supplies identity values.
- **122** · Defines **ProjectId** as SQL **int**. A value is required. This stores identifier of the owning project.
- **123** · Defines **UserId** as SQL **int**. A value is required. This stores identifier of a person in a roster.
- **124–125** · Defines **JoinedAt** as SQL **datetime2**. A value is required. This stores time the membership was added.
- **126–127** · Starts the rules that protect the table.
- **128** · Defines the row identifier and enforces its uniqueness.
- **129** · Defines the relation to an existing row in another table.
- **130** · Gives the schema object the name **FK_ProjectMembers_Projects_ProjectId**.
- **131** · Uses this column given here.
- **132** · Points the foreign key to the table **Projects**.
- **133** · Points the foreign key to the key column **Id**.
- **134** · Sets delete behavior to **ReferentialAction.Cascade**.
- **135** · Defines the relation to an existing row in another table.
- **136** · Gives the schema object the name **FK_ProjectMembers_Users_UserId**.
- **137** · Uses this column given here.
- **138** · Points the foreign key to the table **Users**.
- **139** · Points the foreign key to the key column **Id**.
- **140–141** · Sets delete behavior to **ReferentialAction.Restrict**.
- **143** · Registers a step that creates a table for **ProjectTasks**.
- **144** · Gives the schema object the name **ProjectTasks**.
- **145–146** · Declares the selected columns or a definition for them given here.
- **147** · Defines **Id** as SQL **int**. A value is required. This stores unique row or result identifier.
- **148** · Configures **SqlServer:Identity** with **1, 1**, so SQL Server supplies identity values.
- **149** · Defines **ProjectId** as SQL **int**. A value is required. This stores identifier of the owning project.
- **150** · Defines **Title** as SQL **nvarchar(max)**. A value is required. This stores short name of the task.
- **151** · Defines **AssignedToId** as SQL **int**. It accepts NULL. This stores identifier of the task assignee.
- **152–153** · Defines **Status** as SQL **int**. A value is required. This stores current workflow state.
- **154–155** · Starts the rules that protect the table.
- **156** · Defines the row identifier and enforces its uniqueness.
- **157** · Defines the relation to an existing row in another table.
- **158** · Gives the schema object the name **FK_ProjectTasks_Projects_ProjectId**.
- **159** · Uses this column given here.
- **160** · Points the foreign key to the table **Projects**.
- **161** · Points the foreign key to the key column **Id**.
- **162** · Sets delete behavior to **ReferentialAction.Cascade**.
- **163** · Defines the relation to an existing row in another table.
- **164** · Gives the schema object the name **FK_ProjectTasks_Users_AssignedToId**.
- **165** · Uses this column given here.
- **166** · Points the foreign key to the table **Users**.
- **167** · Points the foreign key to the key column **Id**.
- **168–169** · Sets delete behavior to **ReferentialAction.Restrict**.
- **171** · Registers a step that creates a table for **Requests**.
- **172** · Gives the schema object the name **Requests**.
- **173–174** · Declares the selected columns or a definition for them given here.
- **175** · Defines **Id** as SQL **int**. A value is required. This stores unique row or result identifier.
- **176** · Configures **SqlServer:Identity** with **1, 1**, so SQL Server supplies identity values.
- **177** · Defines **ProjectId** as SQL **int**. A value is required. This stores identifier of the owning project.
- **178** · Defines **EmployeeId** as SQL **int**. A value is required. This stores identifier of the requested employee.
- **179** · Defines **RequestedById** as SQL **int**. A value is required. This stores identifier of the manager who submitted the request.
- **180** · Defines **Note** as SQL **nvarchar(max)**. It accepts NULL. This stores optional explanation for a staffing request.
- **181** · Defines **Status** as SQL **int**. A value is required. This stores current workflow state.
- **182** · Defines **CreatedAt** as SQL **datetime2**. A value is required. This stores time when the record was created.
- **183–184** · Defines **ReviewedAt** as SQL **datetime2**. It accepts NULL. This stores time when the review decision was made.
- **185–186** · Starts the rules that protect the table.
- **187** · Defines the row identifier and enforces its uniqueness.
- **188** · Defines the relation to an existing row in another table.
- **189** · Gives the schema object the name **FK_Requests_Projects_ProjectId**.
- **190** · Uses this column given here.
- **191** · Points the foreign key to the table **Projects**.
- **192** · Points the foreign key to the key column **Id**.
- **193** · Sets delete behavior to **ReferentialAction.Cascade**.
- **194** · Defines the relation to an existing row in another table.
- **195** · Gives the schema object the name **FK_Requests_Users_EmployeeId**.
- **196** · Uses this column given here.
- **197** · Points the foreign key to the table **Users**.
- **198** · Points the foreign key to the key column **Id**.
- **199** · Sets delete behavior to **ReferentialAction.Restrict**.
- **200** · Defines the relation to an existing row in another table.
- **201** · Gives the schema object the name **FK_Requests_Users_RequestedById**.
- **202** · Uses this column given here.
- **203** · Points the foreign key to the table **Users**.
- **204** · Points the foreign key to the key column **Id**.
- **205–206** · Sets delete behavior to **ReferentialAction.Restrict**.
- **208** · Registers a step that adds an index for lookups or uniqueness for **IX_Files_ProjectId** in **Files**.
- **209** · Gives the schema object the name **IX_Files_ProjectId**.
- **210** · Targets the table **Files**.
- **211** · Uses this column **ProjectId**.
- **213** · Registers a step that adds an index for lookups or uniqueness for **IX_Files_UploadedById** in **Files**.
- **214** · Gives the schema object the name **IX_Files_UploadedById**.
- **215** · Targets the table **Files**.
- **216** · Uses this column **UploadedById**.
- **218** · Registers a step that adds an index for lookups or uniqueness for **IX_History_PerformedById** in **History**.
- **219** · Gives the schema object the name **IX_History_PerformedById**.
- **220** · Targets the table **History**.
- **221** · Uses this column **PerformedById**.
- **223** · Registers a step that adds an index for lookups or uniqueness for **IX_History_ProjectId** in **History**.
- **224** · Gives the schema object the name **IX_History_ProjectId**.
- **225** · Targets the table **History**.
- **226** · Uses this column **ProjectId**.
- **228** · Registers a step that adds an index for lookups or uniqueness for **IX_ProjectMembers_ProjectId** in **ProjectMembers**.
- **229** · Gives the schema object the name **IX_ProjectMembers_ProjectId**.
- **230** · Targets the table **ProjectMembers**.
- **231** · Uses this column **ProjectId**.
- **233** · Registers a step that adds an index for lookups or uniqueness for **IX_ProjectMembers_UserId** in **ProjectMembers**.
- **234** · Gives the schema object the name **IX_ProjectMembers_UserId**.
- **235** · Targets the table **ProjectMembers**.
- **236** · Uses this column **UserId**.
- **238** · Registers a step that adds an index for lookups or uniqueness for **IX_Projects_ManagerId** in **Projects**.
- **239** · Gives the schema object the name **IX_Projects_ManagerId**.
- **240** · Targets the table **Projects**.
- **241** · Uses this column **ManagerId**.
- **243** · Registers a step that adds an index for lookups or uniqueness for **IX_ProjectTasks_AssignedToId** in **ProjectTasks**.
- **244** · Gives the schema object the name **IX_ProjectTasks_AssignedToId**.
- **245** · Targets the table **ProjectTasks**.
- **246** · Uses this column **AssignedToId**.
- **248** · Registers a step that adds an index for lookups or uniqueness for **IX_ProjectTasks_ProjectId** in **ProjectTasks**.
- **249** · Gives the schema object the name **IX_ProjectTasks_ProjectId**.
- **250** · Targets the table **ProjectTasks**.
- **251** · Uses this column **ProjectId**.
- **253** · Registers a step that adds an index for lookups or uniqueness for **IX_Requests_EmployeeId** in **Requests**.
- **254** · Gives the schema object the name **IX_Requests_EmployeeId**.
- **255** · Targets the table **Requests**.
- **256** · Uses this column **EmployeeId**.
- **258** · Registers a step that adds an index for lookups or uniqueness for **IX_Requests_ProjectId** in **Requests**.
- **259** · Gives the schema object the name **IX_Requests_ProjectId**.
- **260** · Targets the table **Requests**.
- **261** · Uses this column **ProjectId**.
- **263** · Registers a step that adds an index for lookups or uniqueness for **IX_Requests_RequestedById** in **Requests**.
- **264** · Gives the schema object the name **IX_Requests_RequestedById**.
- **265** · Targets the table **Requests**.
- **266** · Uses this column **RequestedById**.
- **268** · Registers a step that adds an index for lookups or uniqueness for **IX_Users_Email** in **Users**.
- **269** · Gives the schema object the name **IX_Users_Email**.
- **270** · Targets the table **Users**.
- **271** · Uses this column **Email**.
- **272–273** · Sets uniqueness to **true**.
- **275** · XML documentation connects this declaration to the base member’s documentation.

#### Down · 276–299

Receive a MigrationBuilder and register reversal operations. Dropping columns or tables can discard data when a rollback is executed.

- **276–277** · Declares **Down** with **migrationBuilder** (MigrationBuilder). It returns no value.
- **278** · Registers a step that removes a table for **Files** in **History**.
- **279** · Gives the schema object the name **Files**.
- **281** · Registers a step that removes a table for **History** in **ProjectMembers**.
- **282** · Gives the schema object the name **History**.
- **284** · Registers a step that removes a table for **ProjectMembers** in **ProjectTasks**.
- **285** · Gives the schema object the name **ProjectMembers**.
- **287** · Registers a step that removes a table for **ProjectTasks** in **Requests**.
- **288** · Gives the schema object the name **ProjectTasks**.
- **290** · Registers a step that removes a table for **Requests** in **Projects**.
- **291** · Gives the schema object the name **Requests**.
- **293** · Registers a step that removes a table for **Projects** in **Users**.
- **294** · Gives the schema object the name **Projects**.
- **296** · Registers a step that removes a table for **Users**.
- **297–299** · Gives the schema object the name **Users**.

### backend.Api/Migrations/20261118150451_AddTaskReviewAndComments.cs

[Open original source](../backend.Api/Migrations/20261118150451_AddTaskReviewAndComments.cs)

Add due dates, priority, reviewer metadata and task comment storage.

Up adds columns and TaskComments with a task and author FK, then indexes the relationships. Down removes the additions. The presence of a table provides storage only.

#### Declarations · 1–122

- **1** · Imports **System** so this file can use base .NET types such as DateTime.
- **2** · Imports **Microsoft.EntityFrameworkCore.Migrations** so this file can use versioned schema operations.
- **4** · Turns off nullable reference type warnings for this migration source.
- **6–7** · Places these declarations in the **backend.Api.Migrations** namespace. Think of a namespace like a Java package for grouping types.
- **8** · XML documentation connects this declaration to the base member’s documentation.
- **9–10** · Declares **AddTaskReviewAndComments**. It extends **Migration**.
- **11** · XML documentation connects this declaration to the base member’s documentation.
- **12–13** · Declares **Up** with **migrationBuilder** (MigrationBuilder). It returns no value.
- **14** · Registers a step that adds a column for **DueDate** in **ProjectTasks**.
- **15** · Gives the schema object the name **DueDate**.
- **16** · Targets the table **ProjectTasks**.
- **17** · Uses this SQL data type **datetime2**.
- **18** · Sets whether SQL NULL is accepted to **true**.
- **20** · Registers a step that adds a column for **Priority** in **ProjectTasks**.
- **21** · Gives the schema object the name **Priority**.
- **22** · Targets the table **ProjectTasks**.
- **23** · Uses this SQL data type **int**.
- **24** · Sets whether SQL NULL is accepted to **false**.
- **25** · Sets the SQL default to **2**.
- **27** · Registers a step that adds a column for **ReviewedAt** in **ProjectTasks**.
- **28** · Gives the schema object the name **ReviewedAt**.
- **29** · Targets the table **ProjectTasks**.
- **30** · Uses this SQL data type **datetime2**.
- **31** · Sets whether SQL NULL is accepted to **true**.
- **33** · Registers a step that adds a column for **ReviewedById** in **ProjectTasks**.
- **34** · Gives the schema object the name **ReviewedById**.
- **35** · Targets the table **ProjectTasks**.
- **36** · Uses this SQL data type **int**.
- **37** · Sets whether SQL NULL is accepted to **true**.
- **39** · Registers a step that creates a table for **TaskComments**.
- **40** · Gives the schema object the name **TaskComments**.
- **41–42** · Declares the selected columns or a definition for them given here.
- **43** · Defines **Id** as SQL **int**. A value is required. This stores unique row or result identifier.
- **44** · Configures **SqlServer:Identity** with **1, 1**, so SQL Server supplies identity values.
- **45** · Defines **TaskId** as SQL **int**. A value is required. This stores identifier of the linked task.
- **46** · Defines **AuthorId** as SQL **int**. A value is required. This stores identifier of the comment author.
- **47** · Defines **Content** as SQL **nvarchar(max)**. A value is required. This stores text content of a task comment.
- **48–49** · Defines **CreatedAt** as SQL **datetime2**. A value is required. This stores time when the record was created.
- **50–51** · Starts the rules that protect the table.
- **52** · Defines the row identifier and enforces its uniqueness.
- **53** · Defines the relation to an existing row in another table.
- **54** · Gives the schema object the name **FK_TaskComments_ProjectTasks_TaskId**.
- **55** · Uses this column given here.
- **56** · Points the foreign key to the table **ProjectTasks**.
- **57** · Points the foreign key to the key column **Id**.
- **58** · Sets delete behavior to **ReferentialAction.Cascade**.
- **59** · Defines the relation to an existing row in another table.
- **60** · Gives the schema object the name **FK_TaskComments_Users_AuthorId**.
- **61** · Uses this column given here.
- **62** · Points the foreign key to the table **Users**.
- **63** · Points the foreign key to the key column **Id**.
- **64–65** · Sets delete behavior to **ReferentialAction.Restrict**.
- **67** · Registers a step that adds an index for lookups or uniqueness for **IX_ProjectTasks_ReviewedById** in **ProjectTasks**.
- **68** · Gives the schema object the name **IX_ProjectTasks_ReviewedById**.
- **69** · Targets the table **ProjectTasks**.
- **70** · Uses this column **ReviewedById**.
- **72** · Registers a step that adds an index for lookups or uniqueness for **IX_TaskComments_AuthorId** in **TaskComments**.
- **73** · Gives the schema object the name **IX_TaskComments_AuthorId**.
- **74** · Targets the table **TaskComments**.
- **75** · Uses this column **AuthorId**.
- **77** · Registers a step that adds an index for lookups or uniqueness for **IX_TaskComments_TaskId** in **TaskComments**.
- **78** · Gives the schema object the name **IX_TaskComments_TaskId**.
- **79** · Targets the table **TaskComments**.
- **80** · Uses this column **TaskId**.
- **82** · Registers a step that adds a relationship enforced by SQL for **FK_ProjectTasks_Users_ReviewedById** in **ProjectTasks**.
- **83** · Gives the schema object the name **FK_ProjectTasks_Users_ReviewedById**.
- **84** · Targets the table **ProjectTasks**.
- **85** · Uses this column **ReviewedById**.
- **86** · Points the foreign key to the table **Users**.
- **87** · Points the foreign key to the key column **Id**.
- **88–89** · Sets delete behavior to **ReferentialAction.Restrict**.
- **91** · XML documentation connects this declaration to the base member’s documentation.
- **92–93** · Declares **Down** with **migrationBuilder** (MigrationBuilder). It returns no value.
- **94** · Registers a step that removes a foreign-key constraint for **FK_ProjectTasks_Users_ReviewedById** in **ProjectTasks**.
- **95** · Gives the schema object the name **FK_ProjectTasks_Users_ReviewedById**.
- **96** · Targets the table **ProjectTasks**.
- **98** · Registers a step that removes a table for **TaskComments** in **IX_ProjectTasks_ReviewedById**.
- **99** · Gives the schema object the name **TaskComments**.
- **101** · Registers a step that removes an index for **IX_ProjectTasks_ReviewedById** in **ProjectTasks**.
- **102** · Gives the schema object the name **IX_ProjectTasks_ReviewedById**.
- **103** · Targets the table **ProjectTasks**.
- **105** · Registers a step that drops a column for **DueDate** in **ProjectTasks**.
- **106** · Gives the schema object the name **DueDate**.
- **107** · Targets the table **ProjectTasks**.
- **109** · Registers a step that drops a column for **Priority** in **ProjectTasks**.
- **110** · Gives the schema object the name **Priority**.
- **111** · Targets the table **ProjectTasks**.
- **113** · Registers a step that drops a column for **ReviewedAt** in **ProjectTasks**.
- **114** · Gives the schema object the name **ReviewedAt**.
- **115** · Targets the table **ProjectTasks**.
- **117** · Registers a step that drops a column for **ReviewedById** in **ProjectTasks**.
- **118** · Gives the schema object the name **ReviewedById**.
- **119–122** · Targets the table **ProjectTasks**.

### backend.Api/Migrations/20261126150732_AddTeamsAndNotifications.cs

[Open original source](../backend.Api/Migrations/20261126150732_AddTeamsAndNotifications.cs)

Introduce team roster storage and task/file relationship fields.

Up adds Teams, TeamMembers, ProjectTasks.TeamId and AssignedById, and Files.TaskId with indexes/FKs. The filename refers to notifications, while the model has no dedicated notification table.

#### Declarations · 1–185

- **1** · Imports **System** so this file can use base .NET types such as DateTime.
- **2** · Imports **Microsoft.EntityFrameworkCore.Migrations** so this file can use versioned schema operations.
- **4** · Turns off nullable reference type warnings for this migration source.
- **6–7** · Places these declarations in the **backend.Api.Migrations** namespace. Think of a namespace like a Java package for grouping types.
- **8** · XML documentation connects this declaration to the base member’s documentation.
- **9–10** · Declares **AddTeamsAndNotifications**. It extends **Migration**.
- **11** · XML documentation connects this declaration to the base member’s documentation.
- **12–13** · Declares **Up** with **migrationBuilder** (MigrationBuilder). It returns no value.
- **14** · Registers a step that adds a column for **AssignedById** in **ProjectTasks**.
- **15** · Gives the schema object the name **AssignedById**.
- **16** · Targets the table **ProjectTasks**.
- **17** · Uses this SQL data type **int**.
- **18** · Sets whether SQL NULL is accepted to **true**.
- **20** · Registers a step that adds a column for **TeamId** in **ProjectTasks**.
- **21** · Gives the schema object the name **TeamId**.
- **22** · Targets the table **ProjectTasks**.
- **23** · Uses this SQL data type **int**.
- **24** · Sets whether SQL NULL is accepted to **true**.
- **26** · Registers a step that adds a column for **TaskId** in **Files**.
- **27** · Gives the schema object the name **TaskId**.
- **28** · Targets the table **Files**.
- **29** · Uses this SQL data type **int**.
- **30** · Sets whether SQL NULL is accepted to **true**.
- **32** · Registers a step that creates a table for **Teams**.
- **33** · Gives the schema object the name **Teams**.
- **34–35** · Declares the selected columns or a definition for them given here.
- **36** · Defines **Id** as SQL **int**. A value is required. This stores unique row or result identifier.
- **37** · Configures **SqlServer:Identity** with **1, 1**, so SQL Server supplies identity values.
- **38** · Defines **ProjectId** as SQL **int**. A value is required. This stores identifier of the owning project.
- **39** · Defines **Name** as SQL **nvarchar(max)**. A value is required. This stores display name for this project or team.
- **40–41** · Defines **TeamLeadId** as SQL **int**. A value is required. This stores identifier of the team’s lead account.
- **42–43** · Starts the rules that protect the table.
- **44** · Defines the row identifier and enforces its uniqueness.
- **45** · Defines the relation to an existing row in another table.
- **46** · Gives the schema object the name **FK_Teams_Projects_ProjectId**.
- **47** · Uses this column given here.
- **48** · Points the foreign key to the table **Projects**.
- **49** · Points the foreign key to the key column **Id**.
- **50** · Sets delete behavior to **ReferentialAction.Cascade**.
- **51** · Defines the relation to an existing row in another table.
- **52** · Gives the schema object the name **FK_Teams_Users_TeamLeadId**.
- **53** · Uses this column given here.
- **54** · Points the foreign key to the table **Users**.
- **55** · Points the foreign key to the key column **Id**.
- **56–57** · Sets delete behavior to **ReferentialAction.Restrict**.
- **59** · Registers a step that creates a table for **TeamMembers**.
- **60** · Gives the schema object the name **TeamMembers**.
- **61–62** · Declares the selected columns or a definition for them given here.
- **63** · Defines **TeamId** as SQL **int**. A value is required. This stores identifier of the related team.
- **64** · Defines **UserId** as SQL **int**. A value is required. This stores identifier of a person in a roster.
- **65–66** · Defines **JoinedAt** as SQL **datetime2**. A value is required. This stores time the membership was added.
- **67–68** · Starts the rules that protect the table.
- **69** · Defines the row identifier and enforces its uniqueness.
- **70** · Defines the relation to an existing row in another table.
- **71** · Gives the schema object the name **FK_TeamMembers_Teams_TeamId**.
- **72** · Uses this column given here.
- **73** · Points the foreign key to the table **Teams**.
- **74** · Points the foreign key to the key column **Id**.
- **75** · Sets delete behavior to **ReferentialAction.Cascade**.
- **76** · Defines the relation to an existing row in another table.
- **77** · Gives the schema object the name **FK_TeamMembers_Users_UserId**.
- **78** · Uses this column given here.
- **79** · Points the foreign key to the table **Users**.
- **80** · Points the foreign key to the key column **Id**.
- **81–82** · Sets delete behavior to **ReferentialAction.Restrict**.
- **84** · Registers a step that adds an index for lookups or uniqueness for **IX_ProjectTasks_AssignedById** in **ProjectTasks**.
- **85** · Gives the schema object the name **IX_ProjectTasks_AssignedById**.
- **86** · Targets the table **ProjectTasks**.
- **87** · Uses this column **AssignedById**.
- **89** · Registers a step that adds an index for lookups or uniqueness for **IX_ProjectTasks_TeamId** in **ProjectTasks**.
- **90** · Gives the schema object the name **IX_ProjectTasks_TeamId**.
- **91** · Targets the table **ProjectTasks**.
- **92** · Uses this column **TeamId**.
- **94** · Registers a step that adds an index for lookups or uniqueness for **IX_Files_TaskId** in **Files**.
- **95** · Gives the schema object the name **IX_Files_TaskId**.
- **96** · Targets the table **Files**.
- **97** · Uses this column **TaskId**.
- **99** · Registers a step that adds an index for lookups or uniqueness for **IX_TeamMembers_UserId** in **TeamMembers**.
- **100** · Gives the schema object the name **IX_TeamMembers_UserId**.
- **101** · Targets the table **TeamMembers**.
- **102** · Uses this column **UserId**.
- **104** · Registers a step that adds an index for lookups or uniqueness for **IX_Teams_ProjectId** in **Teams**.
- **105** · Gives the schema object the name **IX_Teams_ProjectId**.
- **106** · Targets the table **Teams**.
- **107** · Uses this column **ProjectId**.
- **109** · Registers a step that adds an index for lookups or uniqueness for **IX_Teams_TeamLeadId** in **Teams**.
- **110** · Gives the schema object the name **IX_Teams_TeamLeadId**.
- **111** · Targets the table **Teams**.
- **112** · Uses this column **TeamLeadId**.
- **114** · Registers a step that adds a relationship enforced by SQL for **FK_Files_ProjectTasks_TaskId** in **Files**.
- **115** · Gives the schema object the name **FK_Files_ProjectTasks_TaskId**.
- **116** · Targets the table **Files**.
- **117** · Uses this column **TaskId**.
- **118** · Points the foreign key to the table **ProjectTasks**.
- **119** · Points the foreign key to the key column **Id**.
- **120** · Sets delete behavior to **ReferentialAction.Restrict**.
- **122** · Registers a step that adds a relationship enforced by SQL for **FK_ProjectTasks_Teams_TeamId** in **ProjectTasks**.
- **123** · Gives the schema object the name **FK_ProjectTasks_Teams_TeamId**.
- **124** · Targets the table **ProjectTasks**.
- **125** · Uses this column **TeamId**.
- **126** · Points the foreign key to the table **Teams**.
- **127** · Points the foreign key to the key column **Id**.
- **128** · Sets delete behavior to **ReferentialAction.Restrict**.
- **130** · Registers a step that adds a relationship enforced by SQL for **FK_ProjectTasks_Users_AssignedById** in **ProjectTasks**.
- **131** · Gives the schema object the name **FK_ProjectTasks_Users_AssignedById**.
- **132** · Targets the table **ProjectTasks**.
- **133** · Uses this column **AssignedById**.
- **134** · Points the foreign key to the table **Users**.
- **135** · Points the foreign key to the key column **Id**.
- **136–137** · Sets delete behavior to **ReferentialAction.Restrict**.
- **139** · XML documentation connects this declaration to the base member’s documentation.
- **140–141** · Declares **Down** with **migrationBuilder** (MigrationBuilder). It returns no value.
- **142** · Registers a step that removes a foreign-key constraint for **FK_Files_ProjectTasks_TaskId** in **Files**.
- **143** · Gives the schema object the name **FK_Files_ProjectTasks_TaskId**.
- **144** · Targets the table **Files**.
- **146** · Registers a step that removes a foreign-key constraint for **FK_ProjectTasks_Teams_TeamId** in **ProjectTasks**.
- **147** · Gives the schema object the name **FK_ProjectTasks_Teams_TeamId**.
- **148** · Targets the table **ProjectTasks**.
- **150** · Registers a step that removes a foreign-key constraint for **FK_ProjectTasks_Users_AssignedById** in **ProjectTasks**.
- **151** · Gives the schema object the name **FK_ProjectTasks_Users_AssignedById**.
- **152** · Targets the table **ProjectTasks**.
- **154** · Registers a step that removes a table for **TeamMembers** in **Teams**.
- **155** · Gives the schema object the name **TeamMembers**.
- **157** · Registers a step that removes a table for **Teams** in **IX_ProjectTasks_AssignedById**.
- **158** · Gives the schema object the name **Teams**.
- **160** · Registers a step that removes an index for **IX_ProjectTasks_AssignedById** in **ProjectTasks**.
- **161** · Gives the schema object the name **IX_ProjectTasks_AssignedById**.
- **162** · Targets the table **ProjectTasks**.
- **164** · Registers a step that removes an index for **IX_ProjectTasks_TeamId** in **ProjectTasks**.
- **165** · Gives the schema object the name **IX_ProjectTasks_TeamId**.
- **166** · Targets the table **ProjectTasks**.
- **168** · Registers a step that removes an index for **IX_Files_TaskId** in **Files**.
- **169** · Gives the schema object the name **IX_Files_TaskId**.
- **170** · Targets the table **Files**.
- **172** · Registers a step that drops a column for **AssignedById** in **ProjectTasks**.
- **173** · Gives the schema object the name **AssignedById**.
- **174** · Targets the table **ProjectTasks**.
- **176** · Registers a step that drops a column for **TeamId** in **ProjectTasks**.
- **177** · Gives the schema object the name **TeamId**.
- **178** · Targets the table **ProjectTasks**.
- **180** · Registers a step that drops a column for **TaskId** in **Files**.
- **181** · Gives the schema object the name **TaskId**.
- **182–185** · Targets the table **Files**.

### backend.Api/Migrations/20261127043916_AddTaskDescription.cs

[Open original source](../backend.Api/Migrations/20261127043916_AddTaskDescription.cs)

Add optional long-form task description.

Up adds nullable text and Down drops that column. The API later enforces a 5000-character description limit.

#### Declarations · 1–28

- **1** · Imports **Microsoft.EntityFrameworkCore.Migrations** so this file can use versioned schema operations.
- **3** · Turns off nullable reference type warnings for this migration source.
- **5–6** · Places these declarations in the **backend.Api.Migrations** namespace. Think of a namespace like a Java package for grouping types.
- **7** · XML documentation connects this declaration to the base member’s documentation.
- **8–9** · Declares **AddTaskDescription**. It extends **Migration**.
- **10** · XML documentation connects this declaration to the base member’s documentation.
- **11–12** · Declares **Up** with **migrationBuilder** (MigrationBuilder). It returns no value.
- **13** · Registers a step that adds a column for **Description** in **ProjectTasks**.
- **14** · Gives the schema object the name **Description**.
- **15** · Targets the table **ProjectTasks**.
- **16** · Uses this SQL data type **nvarchar(max)**.
- **17–18** · Sets whether SQL NULL is accepted to **true**.
- **20** · XML documentation connects this declaration to the base member’s documentation.
- **21–22** · Declares **Down** with **migrationBuilder** (MigrationBuilder). It returns no value.
- **23** · Registers a step that drops a column for **Description** in **ProjectTasks**.
- **24** · Gives the schema object the name **Description**.
- **25–28** · Targets the table **ProjectTasks**.

### backend.Api/Migrations/20261127093310_AddTeamResources.cs

[Open original source](../backend.Api/Migrations/20261127093310_AddTeamResources.cs)

Make project files optionally team-bound.

Adds Files.TeamId with an index and foreign key to Teams. Down removes the constraint and index before the column.

#### Declarations · 1–48

- **1** · Imports **Microsoft.EntityFrameworkCore.Migrations** so this file can use versioned schema operations.
- **3** · Turns off nullable reference type warnings for this migration source.
- **5–6** · Places these declarations in the **backend.Api.Migrations** namespace. Think of a namespace like a Java package for grouping types.
- **7** · XML documentation connects this declaration to the base member’s documentation.
- **8–9** · Declares **AddTeamResources**. It extends **Migration**.
- **10** · XML documentation connects this declaration to the base member’s documentation.
- **11–12** · Declares **Up** with **migrationBuilder** (MigrationBuilder). It returns no value.
- **13** · Registers a step that adds a column for **TeamId** in **Files**.
- **14** · Gives the schema object the name **TeamId**.
- **15** · Targets the table **Files**.
- **16** · Uses this SQL data type **int**.
- **17** · Sets whether SQL NULL is accepted to **true**.
- **19** · Registers a step that adds an index for lookups or uniqueness for **IX_Files_TeamId** in **Files**.
- **20** · Gives the schema object the name **IX_Files_TeamId**.
- **21** · Targets the table **Files**.
- **22** · Uses this column **TeamId**.
- **24** · Registers a step that adds a relationship enforced by SQL for **FK_Files_Teams_TeamId** in **Files**.
- **25** · Gives the schema object the name **FK_Files_Teams_TeamId**.
- **26** · Targets the table **Files**.
- **27** · Uses this column **TeamId**.
- **28** · Points the foreign key to the table **Teams**.
- **29–30** · Points the foreign key to the key column **Id**.
- **32** · XML documentation connects this declaration to the base member’s documentation.
- **33–34** · Declares **Down** with **migrationBuilder** (MigrationBuilder). It returns no value.
- **35** · Registers a step that removes a foreign-key constraint for **FK_Files_Teams_TeamId** in **Files**.
- **36** · Gives the schema object the name **FK_Files_Teams_TeamId**.
- **37** · Targets the table **Files**.
- **39** · Registers a step that removes an index for **IX_Files_TeamId** in **Files**.
- **40** · Gives the schema object the name **IX_Files_TeamId**.
- **41** · Targets the table **Files**.
- **43** · Registers a step that drops a column for **TeamId** in **Files**.
- **44** · Gives the schema object the name **TeamId**.
- **45–48** · Targets the table **Files**.

### backend.Api/Migrations/20261127103530_AddTeamActivity.cs

[Open original source](../backend.Api/Migrations/20261127103530_AddTeamActivity.cs)

Give History entries a team scope and backfill older activity where a match can be inferred.

Up adds History.TeamId, uses a SQL backfill, and adds FK/index. The nullable link preserves history when an older row cannot be matched.

#### Declarations · 1–75

- **1** · Imports **Microsoft.EntityFrameworkCore.Migrations** so this file can use versioned schema operations.
- **3** · Turns off nullable reference type warnings for this migration source.
- **5–6** · Places these declarations in the **backend.Api.Migrations** namespace. Think of a namespace like a Java package for grouping types.
- **7** · XML documentation connects this declaration to the base member’s documentation.
- **8–9** · Declares **AddTeamActivity**. It extends **Migration**.
- **10** · XML documentation connects this declaration to the base member’s documentation.
- **11–12** · Declares **Up** with **migrationBuilder** (MigrationBuilder). It returns no value.
- **13** · Registers a step that adds a column for **TeamId** in **History**.
- **14** · Gives the schema object the name **TeamId**.
- **15** · Targets the table **History**.
- **16** · Uses this SQL data type **int**.
- **17** · Sets whether SQL NULL is accepted to **true**.
- **19** · A developer comment records the intent of the following code. It has no runtime effect.
- **20** · A developer comment records the intent of the following code. It has no runtime effect.
- **21** · Runs a SQL data backfill after adding the new nullable TeamId to History.
- **22** · Creates a query for candidate matching history rows and their team IDs.
- **23–24** · Collects the history row ID and a candidate team ID for each matched group.
- **25** · Looks for tasks in the same project as the activity entry.
- **26** · Combines candidate tasks with the known phrases used to describe task workflow events.
- **27–34** · Recognizes task creation and the subsequent workflow phrases through line 33.
- **35–36** · Matches the text of an older activity entry with a generated task title and action phrase using an exact binary collation.
- **37** · Groups the matches per history record.
- **38–39** · Uses a match only when every matching task has a team and all candidates identify the same team.
- **40–44** · Updates matched historical rows with the agreed team ID. The join by history ID identifies exactly which entries are backfilled.
- **46** · Registers a step that adds an index for lookups or uniqueness for **IX_History_TeamId** in **History**.
- **47** · Gives the schema object the name **IX_History_TeamId**.
- **48** · Targets the table **History**.
- **49** · Uses this column **TeamId**.
- **51** · Registers a step that adds a relationship enforced by SQL for **FK_History_Teams_TeamId** in **History**.
- **52** · Gives the schema object the name **FK_History_Teams_TeamId**.
- **53** · Targets the table **History**.
- **54** · Uses this column **TeamId**.
- **55** · Points the foreign key to the table **Teams**.
- **56–57** · Points the foreign key to the key column **Id**.
- **59** · XML documentation connects this declaration to the base member’s documentation.
- **60–61** · Declares **Down** with **migrationBuilder** (MigrationBuilder). It returns no value.
- **62** · Registers a step that removes a foreign-key constraint for **FK_History_Teams_TeamId** in **History**.
- **63** · Gives the schema object the name **FK_History_Teams_TeamId**.
- **64** · Targets the table **History**.
- **66** · Registers a step that removes an index for **IX_History_TeamId** in **History**.
- **67** · Gives the schema object the name **IX_History_TeamId**.
- **68** · Targets the table **History**.
- **70** · Registers a step that drops a column for **TeamId** in **History**.
- **71** · Gives the schema object the name **TeamId**.
- **72–75** · Targets the table **History**.

### backend.Api/Migrations/20261127111849_AddTaskStartDate.cs

[Open original source](../backend.Api/Migrations/20261127111849_AddTaskStartDate.cs)

Add an optional date-only start date for task scheduling.

Up adds a date column. Down drops it. TaskCreateDto uses DateOnly? and the action compares with the deadline date.

#### Declarations · 1–29

- **1** · Imports **System** so this file can use base .NET types such as DateTime.
- **2** · Imports **Microsoft.EntityFrameworkCore.Migrations** so this file can use versioned schema operations.
- **4** · Turns off nullable reference type warnings for this migration source.
- **6–7** · Places these declarations in the **backend.Api.Migrations** namespace. Think of a namespace like a Java package for grouping types.
- **8** · XML documentation connects this declaration to the base member’s documentation.
- **9–10** · Declares **AddTaskStartDate**. It extends **Migration**.
- **11** · XML documentation connects this declaration to the base member’s documentation.
- **12–13** · Declares **Up** with **migrationBuilder** (MigrationBuilder). It returns no value.
- **14** · Registers a step that adds a column for **StartDate** in **ProjectTasks**.
- **15** · Gives the schema object the name **StartDate**.
- **16** · Targets the table **ProjectTasks**.
- **17** · Uses this SQL data type **date**.
- **18–19** · Sets whether SQL NULL is accepted to **true**.
- **21** · XML documentation connects this declaration to the base member’s documentation.
- **22–23** · Declares **Down** with **migrationBuilder** (MigrationBuilder). It returns no value.
- **24** · Registers a step that drops a column for **StartDate** in **ProjectTasks**.
- **25** · Gives the schema object the name **StartDate**.
- **26–29** · Targets the table **ProjectTasks**.

### AddTaskReviewAndComments.sql

[Open original source](../AddTaskReviewAndComments.sql)

Provide SQL-level schema updates for review data and comment storage.

Compare it with EF migration history and use one consistent schema management workflow. This guide used it to corroborate design.

#### Implementation · 1–33

- **1** · Starts a database transaction to apply the schema work as a unit.
- **2** · Adds **DueDate** to **ProjectTasks**. It uses SQL date/time. The value is nullable.
- **4** · Adds **Priority** to **ProjectTasks**. It uses a SQL integer. A value is required and the default fills rows when omitted.
- **6** · Adds **ReviewedAt** to **ProjectTasks**. It uses SQL date/time. The value is nullable.
- **8** · Adds **ReviewedById** to **ProjectTasks**. It uses a SQL integer. The value is nullable.
- **10** · Creates the **TaskComments** table with the fields and constraints that follow.
- **11** · Declares **Id** as **int**. SQL Server generates it. A value is required.
- **12** · Declares **TaskId** as **int**. A value is required.
- **13** · Declares **AuthorId** as **int**. A value is required.
- **14** · Declares **Content** as **nvarchar(max)**. A value is required.
- **15** · Declares **CreatedAt** as **datetime2**. A value is required.
- **16** · Defines the row’s primary key and rejects duplicate key values.
- **17** · Enforces the reference to an existing row. Deleting the referenced task removes its comments.
- **18–25** · Enforces the reference to an existing row. There is no automatic delete of dependent rows.
- **27** · Enforces the reference to an existing row. There is no automatic delete of dependent rows.
- **29** · Records the named migration and EF version as applied in the migration history table.
- **30** · Records the named migration and EF version as applied in the migration history table.
- **32** · Commits the schema and migration-history changes as one transaction.
- **33** · Ends the SQL tool’s batch.


<a id="part-5"></a>

## Configuration, templates and repository references

### .gitignore

[Open original source](../.gitignore)

Exclude local, generated or build artifacts from source control.

Ignore patterns shape repository hygiene and help separate handwritten source from environment output.

#### Implementation · 1–3

- **1** · Marks matching untracked files or directories as ignored. This keeps local tooling and build output out of Git.
- **2** · Marks matching untracked files or directories as ignored. This keeps local tooling and build output out of Git.
- **3** · Marks matching untracked files or directories as ignored. This keeps local tooling and build output out of Git.

### Novac.postman_collection.json

[Open original source](../Novac.postman_collection.json)

Bundle repeatable manual requests for login, seed setup and review workflow.

Uses role tokens, collection variables and IDs. A forbidden Employee approval request exercises role policy. Values and scripts holding credentials are not reproduced.

The collection groups HTTP requests and can reuse environment or collection variables for IDs and credentials. Authorization belongs to each request’s configured role. Stored credential values and token values are omitted.

**Authentication**

- Admin login. Sends POST {{baseUrl}}/api/auth/login. The body carries input for that controller action. The request has a Postman script attached.
- Manager login. Sends POST {{baseUrl}}/api/auth/login. The body carries input for that controller action. The request has a Postman script attached.
- Team Leader login. Sends POST {{baseUrl}}/api/auth/login. The body carries input for that controller action. The request has a Postman script attached.
- Employee login. Sends POST {{baseUrl}}/api/auth/login. The body carries input for that controller action. The request has a Postman script attached.

**Setup (Admin then Manager)**

- Create Project Manager. Sends POST {{baseUrl}}/api/users. The body carries input for that controller action. The request has a Postman script attached.
- Create Employee. Sends POST {{baseUrl}}/api/users. The body carries input for that controller action. The request has a Postman script attached.
- Create Team Leader. Sends POST {{baseUrl}}/api/users. The body carries input for that controller action. The request has a Postman script attached.
- Create project. Sends POST {{baseUrl}}/api/projects. The body carries input for that controller action. The request has a Postman script attached.
- Add employee to project. Sends POST {{baseUrl}}/api/projects/{{projectId}}/members/bulk. The body carries input for that controller action. The request has a Postman script attached.
- Create team and assign lead. Sends POST {{baseUrl}}/api/projects/{{projectId}}/teams. The body carries input for that controller action. The request has a Postman script attached.

**Workflow (Team Leader, Employee, Team Leader)**

- Team Leader dashboard. Sends GET {{baseUrl}}/api/dashboard/team-lead.
- Team Leader creates assigned task. Sends POST {{baseUrl}}/api/projects/{{projectId}}/tasks. The body carries input for that controller action. The request has a Postman script attached.
- Employee starts task. Sends PUT {{baseUrl}}/api/projects/{{projectId}}/tasks/{{taskId}}/status. The body carries input for that controller action.
- Employee submits for review. Sends PUT {{baseUrl}}/api/projects/{{projectId}}/tasks/{{taskId}}/status. The body carries input for that controller action.
- Employee cannot approve task (expect 403). Sends PUT {{baseUrl}}/api/projects/{{projectId}}/tasks/{{taskId}}/review. The body carries input for that controller action. The request has a Postman script attached.
- Team Leader returns task for changes. Sends PUT {{baseUrl}}/api/projects/{{projectId}}/tasks/{{taskId}}/review. The body carries input for that controller action.
- Employee resubmits after corrections. Sends PUT {{baseUrl}}/api/projects/{{projectId}}/tasks/{{taskId}}/status. The body carries input for that controller action.
- Team Leader approves task. Sends PUT {{baseUrl}}/api/projects/{{projectId}}/tasks/{{taskId}}/review. The body carries input for that controller action.

### README.md

[Open original source](../README.md)

Describe project setup, Postman workflow, roles, Docker and example checks.

Treat commands as setup guidance. Controller attributes and UI structure establish the implemented feature list.

- **1** · Novac Project Management System introduces the project and its role-driven scope.
- **5** · Stack lists the browser, API and database technologies.
- **11** · Run locally organizes prerequisites and how to run the two applications.
- **13** · Backend describes API configuration, database migration and first-Admin setup.
- **30** · Frontend describes installing dependencies, running Vite and the API proxy.
- **42** · Database migration / SSMS describes schema updates and how to inspect SQL Server.
- **48** · Postman examples walks through authentication, setup and work review calls.
- **163** · Docker describes running SQL Server, API and nginx together.
- **177** · Roles summarizes what each type of user normally does.
- **184** · Build checks lists build and lint commands one can run.

### backend.Api/Controllers/WeatherForecastController.cs

[Open original source](../backend.Api/Controllers/WeatherForecastController.cs)

Expose the starter weather endpoint under the root controller route.

Get maps Enumerable.Range to five random sample rows with DateOnly dates and summary labels. It does not involve AppDbContext.

**Where the feature is called**

- **Get** GET /WeatherForecast. Roles Public. Uses route parameters when present. Result 200 WeatherForecast[]. Storage No database; random template data. This action has no direct React caller.

#### Dependencies and class state · 1–13

- **1** · Imports **Microsoft.AspNetCore.Mvc** so this file can use controller classes, binding attributes and HTTP result types.
- **3** · Places these declarations in the **backend.Api.Controllers** namespace. Think of a namespace like a Java package for grouping types.
- **5** · Enables ASP.NET API binding and automatic responses for invalid model input.
- **6** · Sets the controller route to **[controller]**.
- **7–12** · Declares **WeatherForecastController**. It extends **ControllerBase**.

#### Get · 14–25

Return five template records with future DateOnly dates, random temperatures and random summary names.

- **14** · Handles HTTP GET.
- **15–16** · Declares **Get**. Its result type is IEnumerable<WeatherForecast>.
- **17–18** · Returns the computed value to its caller. It shapes the selected data.
- **19** · Sets **Date** to the calculated value.
- **20** · Sets **TemperatureC** to the calculated value.
- **21–22** · Sets **Summary** to the calculated value.
- **23–25** · Continues the **Get** operation. It creates an array.

### backend.Api/Dockerfile

[Open original source](../backend.Api/Dockerfile)

Build and run the .NET API image in stages.

Build stage restores/publishes, and runtime stage runs the published assembly with ASP.NET runtime.

#### Implementation · 1–13

- **1** · Selects the base image and names the stage when supplied.
- **2** · Sets the working directory for following container commands.
- **3** · Copies the named build inputs or previous stage’s output.
- **4** · Executes the build step, such as restoring dependencies or publishing the application.
- **5** · Copies the named build inputs or previous stage’s output.
- **6** · Executes the build step, such as restoring dependencies or publishing the application.
- **8** · Selects the base image and names the stage when supplied.
- **9** · Sets the working directory for following container commands.
- **10** · Establishes an environment setting for the container.
- **11** · Copies the named build inputs or previous stage’s output.
- **12** · Documents the service port.
- **13** · Specifies the command that starts the application.

### backend.Api/Properties/launchSettings.json

[Open original source](../backend.Api/Properties/launchSettings.json)

Supply local IDE/dotnet launch profiles.

HTTP/HTTPS listening URLs and the Development environment support debugging. The Vite proxy targets the HTTP profile's 5025 port.

- **2** · **$schema** provides the **$schema** runtime or launch setting.
- **3** · **profiles** contains IDE and dotnet run launch profiles.
- **4** · **http** provides the **http** runtime or launch setting.
- **5** · **commandName** selects how the profile starts the application.
- **6** · **dotnetRunMessages** enables dotnet launch messages.
- **7** · **launchBrowser** controls opening the browser at startup.
- **8** · **applicationUrl** specifies the local listening addresses.
- **9** · **environmentVariables** sets environment settings when the profile launches.
- **10** · **ASPNETCORE_ENVIRONMENT** selects Development or another runtime environment.
- **13** · **https** provides the **https** runtime or launch setting.
- **14** · **commandName** selects how the profile starts the application.
- **15** · **dotnetRunMessages** enables dotnet launch messages.
- **16** · **launchBrowser** controls opening the browser at startup.
- **17** · **applicationUrl** specifies the local listening addresses.
- **18** · **environmentVariables** sets environment settings when the profile launches.
- **19** · **ASPNETCORE_ENVIRONMENT** selects Development or another runtime environment.

### backend.Api/WeatherForecast.cs

[Open original source](../backend.Api/WeatherForecast.cs)

Define the sample endpoint's response model.

Date and TemperatureC are mutable properties. Fahrenheit is calculated as an integer from Celsius, and Summary is optional.

#### Namespace and dependencies · 1–2

- **1** · Places these declarations in the **backend.Api** namespace. Think of a namespace like a Java package for grouping types.

#### WeatherForecast · 3–12

- **3–4** · Declares **WeatherForecast**.
- **5** · Defines **Date** as date (calendar date). C# creates its getter and setter.
- **7** · Defines **TemperatureC** as temperature c (integer). C# creates its getter and setter.
- **9** · Continues the **WeatherForecast** operation.
- **11–12** · Defines **Summary** as summary (optional text). C# creates its getter and setter.

### backend.Api/appsettings.Development.json

[Open original source](../backend.Api/appsettings.Development.json)

Provide configuration overrides for the Development environment.

ASP.NET loads environment-specific settings over the base file. Logging configuration controls verbosity during development.

- **2** · **Jwt** groups the token settings.
- **3** · **Key** supplies the private HMAC signing key.
- **5** · **Logging** groups runtime log configuration.
- **6** · **LogLevel** controls the minimum log level.
- **7** · **Default** supplies the SQL Server connection to Program.cs.
- **8** · **Microsoft.AspNetCore** overrides the minimum log level for that framework category.

### backend.Api/appsettings.json

[Open original source](../backend.Api/appsettings.json)

Provide base host, DB, JWT and related settings.

Program accesses configuration by keys; environment overrides are used for deployment. Values for any sensitive sections are omitted here.

- **2** · **ConnectionStrings** groups database connection settings.
- **3** · **Default** supplies the SQL Server connection to Program.cs.
- **5** · **Jwt** groups the token settings.
- **6** · **Issuer** identifies the expected token issuer.
- **7** · **Audience** identifies the expected recipient.
- **9** · **Cors** groups allowed browser origins.
- **10** · **AllowedOrigins** provides the frontend origin allowlist.
- **12** · **Logging** groups runtime log configuration.
- **13** · **AllowedHosts** limits the allowed HTTP host names when configured.

### backend.Api/backend.Api.csproj

[Open original source](../backend.Api/backend.Api.csproj)

Describe .NET target, compiler settings and NuGet dependencies.

The Web SDK enables the ASP.NET build conventions. Nullable enables reference checks and implicit usings supplies common namespaces. EF Design is scoped to tooling by PrivateAssets.

#### Implementation · 1–20

- **1** · Uses the .NET Web SDK so the build includes ASP.NET conventions and web hosting.
- **3** · Groups build and compiler settings.
- **4** · Targets .NET 10, the framework version the API builds against.
- **5** · Enables compiler checks for references that might be null.
- **6–7** · Lets the Web SDK add common imports automatically.
- **9** · Groups declarations for the backend’s external packages.
- **10** · Restores the **BCrypt.Net-Next** NuGet dependency for the backend.
- **11** · Restores the **Microsoft.AspNetCore.Authentication.JwtBearer** NuGet dependency for the backend.
- **12** · Restores the **Microsoft.AspNetCore.OpenApi** NuGet dependency for the backend.
- **13** · Restores the **Microsoft.EntityFrameworkCore.Design** NuGet dependency for the backend.
- **14** · Allows the listed asset groups to be used by the EF design-time package.
- **15–16** · Keeps the EF design-time dependency from flowing outward to projects that reference this project.
- **17–20** · Restores the **Microsoft.EntityFrameworkCore.SqlServer** NuGet dependency for the backend.

### backend.Api/backend.Api.http

[Open original source](../backend.Api/backend.Api.http)

Include an IDE-friendly weather HTTP request template.

Sends GET to the template endpoint. The richer Novac workflows are in the Postman collection.

#### Implementation · 1–11

- **1** · Sets the base URL variable used by the sample request.
- **3** · Sends the sample GET request to the WeatherForecast controller.
- **4** · Requests the response in JSON format.
- **6** · Marks the boundary of an IDE HTTP request.
- **8** · Sends the sample GET request to the WeatherForecast controller.
- **9** · Requests the response in JSON format.
- **11** · Marks the boundary of an IDE HTTP request.

### docker-compose.yml

[Open original source](../docker-compose.yml)

Wire SQL Server, API and nginx frontend containers.

SQL has health/startup coordination. The API gets configuration via environment and depends on SQL. nginx serves the build and forwards API HTTP. Credential values are omitted.

- **1** · **services** declares the Compose services.
- **2** · **sqlserver** provides the associated service setting.
- **3** · **image** selects the runtime image.
- **4** · **environment** passes settings into the service.
- **5** · **ACCEPT_EULA** provides the associated service setting.
- **6** · **MSSQL_PID** provides the associated service setting.
- **7** · **MSSQL_SA_PASSWORD** provides the associated service setting.
- **8** · **ports** maps host and container ports.
- **10** · **volumes** defines storage attached to the container.
- **12** · **healthcheck** defines a test for service availability.
- **13** · **test** defines the healthcheck command.
- **14** · **interval** sets timing between health checks.
- **15** · **timeout** sets the healthcheck timeout.
- **16** · **retries** sets the number of retries before unhealthy.
- **17** · **start_period** provides the associated service setting.
- **19** · **api** runs the ASP.NET app.
- **20** · **build** creates the production assets.
- **21** · **context** selects the directory sent to the Docker build.
- **22** · **dockerfile** selects the Dockerfile used to build the service.
- **23** · **environment** passes settings into the service.
- **24** · **ASPNETCORE_ENVIRONMENT** selects Development or another runtime environment.
- **25** · **ConnectionStrings__Default** provides the associated service setting.
- **26** · **Jwt__Key** provides the associated service setting.
- **27** · **BootstrapAdmin__Email** provides the associated service setting.
- **28** · **BootstrapAdmin__Password** provides the associated service setting.
- **29** · **Cors__AllowedOrigins__0** provides the associated service setting.
- **30** · **depends_on** expresses service startup dependencies.
- **31** · **sqlserver** provides the associated service setting.
- **32** · **condition** specifies the state a dependency must reach.
- **34** · **frontend** runs the web frontend.
- **35** · **build** creates the production assets.
- **36** · **context** selects the directory sent to the Docker build.
- **37** · **dockerfile** selects the Dockerfile used to build the service.
- **38** · **ports** maps host and container ports.
- **40** · **depends_on** expresses service startup dependencies.
- **43** · **volumes** defines storage attached to the container.
- **44** · **sqlserver-data** provides the associated service setting.

### frontend/.gitignore

[Open original source](../frontend/.gitignore)

Ignore developer-local and generated frontend artifacts.

Patterns cover node/build and editor artifacts.

#### Implementation · 1–24

- **1** · Documents what the nearby ignore rules cover.
- **2** · Marks matching untracked files or directories as ignored. This keeps local tooling and build output out of Git.
- **3** · Marks matching untracked files or directories as ignored. This keeps local tooling and build output out of Git.
- **4** · Marks matching untracked files or directories as ignored. This keeps local tooling and build output out of Git.
- **5** · Marks matching untracked files or directories as ignored. This keeps local tooling and build output out of Git.
- **6** · Marks matching untracked files or directories as ignored. This keeps local tooling and build output out of Git.
- **7** · Marks matching untracked files or directories as ignored. This keeps local tooling and build output out of Git.
- **8** · Marks matching untracked files or directories as ignored. This keeps local tooling and build output out of Git.
- **10** · Marks matching untracked files or directories as ignored. This keeps local tooling and build output out of Git.
- **11** · Marks matching untracked files or directories as ignored. This keeps local tooling and build output out of Git.
- **12** · Marks matching untracked files or directories as ignored. This keeps local tooling and build output out of Git.
- **13** · Marks matching untracked files or directories as ignored. This keeps local tooling and build output out of Git.
- **15** · Documents what the nearby ignore rules cover.
- **16** · Marks matching untracked files or directories as ignored. This keeps local tooling and build output out of Git.
- **17** · Marks matching untracked files or directories as ignored. This keeps local tooling and build output out of Git.
- **18** · Marks matching untracked files or directories as ignored. This keeps local tooling and build output out of Git.
- **19** · Marks matching untracked files or directories as ignored. This keeps local tooling and build output out of Git.
- **20** · Marks matching untracked files or directories as ignored. This keeps local tooling and build output out of Git.
- **21** · Marks matching untracked files or directories as ignored. This keeps local tooling and build output out of Git.
- **22** · Marks matching untracked files or directories as ignored. This keeps local tooling and build output out of Git.
- **23** · Marks matching untracked files or directories as ignored. This keeps local tooling and build output out of Git.
- **24** · Marks matching untracked files or directories as ignored. This keeps local tooling and build output out of Git.

### frontend/Dockerfile

[Open original source](../frontend/Dockerfile)

Build static assets and serve them with nginx in a smaller runtime stage.

The build installs dependencies with the lockfile and runs the Vite build. The runtime serves dist and uses the provided nginx configuration.

#### Implementation · 1–11

- **1** · Selects the base image and names the stage when supplied.
- **2** · Sets the working directory for following container commands.
- **3** · Copies the named build inputs or previous stage’s output.
- **4** · Executes the build step, such as restoring dependencies or publishing the application.
- **5** · Copies the named build inputs or previous stage’s output.
- **6** · Executes the build step, such as restoring dependencies or publishing the application.
- **8** · Selects the base image and names the stage when supplied.
- **9** · Copies the named build inputs or previous stage’s output.
- **10** · Copies the named build inputs or previous stage’s output.
- **11** · Documents the service port.

### frontend/README.md

[Open original source](../frontend/README.md)

Retain the React/Vite template's setup notes.

This file mainly describes template tooling. The app implementation and the root README explain Novac's behavior.

- **1** · React + Vite introduces the template’s development tooling and plugins.
- **10** · React Compiler describes the starter template’s compiler setup.
- **14** · Expanding the ESLint configuration gives optional advice for extending lint rules.

### frontend/eslint.config.js

[Open original source](../frontend/eslint.config.js)

Configure static checks for JS/JSX and React hook patterns.

Uses flat configuration, browser globals, React hooks and React refresh rules, with generated distribution outputs ignored.

#### Implementation · 1–21

- **1** · Imports from **@eslint/js**. **js** supplies the referenced tooling or application entry point.
- **2** · Imports from **globals**. **globals** supplies the referenced tooling or application entry point.
- **3** · Imports from **eslint-plugin-react-hooks**. **reactHooks** supplies the referenced tooling or application entry point.
- **4** · Imports from **eslint-plugin-react-refresh**. **reactRefresh** supplies the referenced tooling or application entry point.
- **5** · Imports from **eslint/config**. **defineConfig** supplies the referenced tooling or application entry point. **globalIgnores** supplies the referenced tooling or application entry point.
- **7–9** · Makes this component or configuration the default import for this file.
- **10** · Provides the **files** field or option for the surrounding object.
- **11–15** · Provides the **extends** field or option for the surrounding object.
- **16** · Provides the **languageOptions** field or option for the surrounding object.
- **17** · Provides the **globals** field or option for the surrounding object.
- **18–21** · Provides the **parserOptions** field or option for the surrounding object.

### frontend/nginx.conf

[Open original source](../frontend/nginx.conf)

Serve static frontend files and proxy API traffic.

The /api/ location forwards traffic to api:8080. try_files falls back to index.html. client_max_body_size bounds upload size at the proxy.

#### Implementation · 1–20

- **1** · Defines the web server.
- **2** · Listens on the configured HTTP port.
- **3** · Accepts the configured host pattern.
- **4** · Limits how large an upload request nginx accepts.
- **5** · Sets the directory of compiled frontend assets.
- **6** · Chooses the default HTML file.
- **8** · Selects the handler for the path.
- **9** · Forwards requests to the ASP.NET API service.
- **10** · Selects the protocol version used to talk to the upstream.
- **11** · Forwards host or connection information to the API.
- **12** · Forwards host or connection information to the API.
- **13** · Forwards host or connection information to the API.
- **14–15** · Forwards host or connection information to the API.
- **17** · Selects the handler for the path.
- **18–20** · Looks for a static file or directory and falls back to the React entry document.

### frontend/package.json

[Open original source](../frontend/package.json)

Declare frontend scripts and dependencies.

Dev, build, lint and preview scripts use Vite/ESLint. Runtime dependencies include React, React DOM and Bootstrap.

- **2** · **name** assigns the package or entry name.
- **3** · **private** marks the frontend package as private.
- **4** · **version** records the package version.
- **5** · **type** selects ES module behavior for JavaScript.
- **6** · **scripts** provides named npm commands.
- **7** · **dev** starts the Vite local dev server.
- **8** · **build** creates the production assets.
- **9** · **lint** runs ESLint on the source.
- **10** · **preview** serves the built app for local preview.
- **12** · **dependencies** lists packages loaded by the frontend.
- **13** · **bootstrap** adds the **bootstrap** package or package metadata.
- **14** · **react** adds the **react** package or package metadata.
- **15** · **react-dom** adds the **react-dom** package or package metadata.
- **17** · **devDependencies** lists packages used for tooling, type support or building.
- **18** · **@eslint/js** adds the **@eslint/js** package or package metadata.
- **19** · **@types/react** adds the **@types/react** package or package metadata.
- **20** · **@types/react-dom** adds the **@types/react-dom** package or package metadata.
- **21** · **@vitejs/plugin-react** adds the **@vitejs/plugin-react** package or package metadata.
- **22** · **eslint** adds the **eslint** package or package metadata.
- **23** · **eslint-plugin-react-hooks** adds the **eslint-plugin-react-hooks** package or package metadata.
- **24** · **eslint-plugin-react-refresh** adds the **eslint-plugin-react-refresh** package or package metadata.
- **25** · **globals** adds the **globals** package or package metadata.
- **26** · **vite** adds the **vite** package or package metadata.

### frontend/public/favicon.svg

[Open original source](../frontend/public/favicon.svg)

Provide the browser tab icon linked by index.html.

SVG describes scalable vector artwork.

This is static visual data. The browser can show it as an image when referenced. SVG uses shape paths or symbols, and PNG stores pixels.

### frontend/public/icons.svg

[Open original source](../frontend/public/icons.svg)

Provide a static SVG symbol asset.

An SVG symbol set can be referenced by ID; the inspected React source contains its own inline icons and text glyphs.

This is static visual data. The browser can show it as an image when referenced. SVG uses shape paths or symbols, and PNG stores pixels.

### frontend/src/assets/hero.png

[Open original source](../frontend/src/assets/hero.png)

Store a raster image asset.

The PNG is a visual resource. No page dependency was found in the current App imports.

This is static visual data. The browser can show it as an image when referenced. SVG uses shape paths or symbols, and PNG stores pixels.

### frontend/src/assets/react.svg

[Open original source](../frontend/src/assets/react.svg)

Store the React template logo asset.

It is vector artwork and has no role in project persistence.

This is static visual data. The browser can show it as an image when referenced. SVG uses shape paths or symbols, and PNG stores pixels.

### frontend/src/assets/vite.svg

[Open original source](../frontend/src/assets/vite.svg)

Store the Vite template logo asset.

The asset is presentation data carried by the project scaffold.

This is static visual data. The browser can show it as an image when referenced. SVG uses shape paths or symbols, and PNG stores pixels.

### frontend/vite.config.js

[Open original source](../frontend/vite.config.js)

Configure Vite's React transformation and development API proxy.

Imports defineConfig and the React plugin. Requests matching /api go to the backend HTTP port. import.meta.env in api.js can override the default.

#### Implementation · 1–15

- **1** · Imports from **@vitejs/plugin-react**. **react** supplies the referenced tooling or application entry point.
- **2** · Imports from **vite**. **defineConfig** supplies the referenced tooling or application entry point.
- **4** · This comment documents the surrounding implementation and has no runtime effect.
- **5** · Makes this component or configuration the default import for this file.
- **6** · Provides the **plugins** field or option for the surrounding object.
- **7** · Provides the **server** field or option for the surrounding object.
- **8–9** · Provides the **proxy** field or option for the surrounding object.
- **10** · Provides the **target** field or option for the surrounding object.
- **11–15** · Provides the **changeOrigin** field or option for the surrounding object.

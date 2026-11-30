# frontend/src/App.css

[Open actual source](../../../frontend/src/App.css) · [Study index](../../00_START_HERE.md)

## Purpose

Style the workspace, cards, task rows, forms and modals.

## Dependencies, types and declarations

Flexbox arranges controls along an axis. Grid sets card columns and major panels. Descendant selectors scope child typography. Media queries adapt navigation and layout.



## Connections and functions

Flexbox arranges controls along an axis. Grid sets card columns and major panels. Descendant selectors scope child typography. Media queries adapt navigation and layout.

## Code walkthrough

### Shell and controls (lines 1–107)

Fixed sidebar, sticky topbar, main content offsets and shared button treatments.

~~~css
.app-shell { display: flex; min-height: 100vh; }

.sidebar {
  position: fixed;
  inset: 0 auto 0 0;
  z-index: 4;
  display: flex;
  width: 248px;
  flex-direction: column;
  padding: 28px 17px 18px;
  border-right: 1px solid var(--line);
  background: #fff;
}

.brand, .login-brand {
  display: inline-flex;
  align-items: center;
  gap: 10px;
  color: var(--ink);
  font: 800 21px Manrope, sans-serif;
  letter-spacing: -1px;
  text-decoration: none;
}

.brand { padding: 0 8px; }
.brand-light { color: #777d8e; font-weight: 500; }
.brand-mark {
  display: grid;
  width: 34px;
  height: 34px;
  place-items: center;
  border-radius: 11px;
  background: linear-gradient(145deg, #8279ed, #6056cb);
  box-shadow: 0 5px 12px rgba(109, 99, 217, .23);
  color: #fff;
  font: 800 18px Manrope, sans-serif;
}

.workspace-label, .eyebrow {
  color: #a0a5b2;
  font-size: 10px;
  font-weight: 700;
  letter-spacing: 1.15px;
}

.workspace-label { margin: 49px 11px 12px; }
.side-nav { display: grid; gap: 5px; }
.nav-item {
  display: flex;
  min-height: 43px;
  align-items: center;
  gap: 12px;
  padding: 0 12px;
  border: 0;
  border-radius: 8px;
  background: transparent;
  color: #747b8b;
  text-align: left;
  font-size: 13px;
  font-weight: 500;
  transition: background .16s, color .16s;
}
.nav-item:hover { background: #f7f7fc; color: var(--ink); }
.nav-item.active { background: #f0efff; color: #5d53ca; font-weight: 700; }
.nav-icon { display: inline-grid; width: 19px; place-items: center; font-size: 17px; }
.nav-count { display: grid; width: 20px; height: 20px; margin-left: auto; place-items: center; border-radius: 50%; background: #e7e4ff; color: #5d53ca; font-size: 10px; font-weight: 700; }

.sidebar-bottom { display: flex; align-items: center; gap: 6px; margin-top: auto; padding-top: 12px; border-top: 1px solid var(--line); }
.profile-button { display: flex; width: 100%; align-items: center; gap: 10px; padding: 0 6px; border: 0; background: transparent; text-align: left; }
.avatar { display: grid; width: 34px; height: 34px; flex: 0 0 auto; place-items: center; border-radius: 50%; background: #eeeaff; color: #655bd1; font-size: 11px; font-weight: 700; }
.profile-text { display: grid; min-width: 0; gap: 3px; }
.profile-text strong { overflow: hidden; color: #424858; font-size: 11px; text-overflow: ellipsis; white-space: nowrap; }
.profile-text small { color: #969baa; font-size: 10px; }
.signout-icon { margin-left: auto; padding: 4px 6px; border: 0; border-radius: 6px; background: transparent; color: #6f7787; font-size: 18px; }
.signout-icon:hover { background: #f0efff; color: #5d53ca; }
.account-menu { position: relative; }
.sidebar-account-menu { flex: 1; min-width: 0; }
.account-options { position: absolute; top: calc(100% + 8px); right: 0; z-index: 5; display: grid; min-width: 134px; padding: 5px; border: 1px solid var(--line); border-radius: 8px; background: #fff; box-shadow: 0 8px 20px #272d3a18; }
.sidebar-account-menu .account-options { inset: auto auto calc(100% + 8px) 0; }
.account-options button { padding: 8px 10px; border: 0; border-radius: 5px; background: transparent; color: #424858; text-align: left; white-space: nowrap; }
.account-options button:hover, .account-options button:focus-visible { background: #f0efff; color: #5d53ca; }
.nav-item.mobile-signout { display: none; }

.main-content { width: calc(100% - 248px); min-width: 0; margin-left: 248px; }
.topbar { position: sticky; top: 0; z-index: 3; display: flex; height: 68px; align-items: center; justify-content: space-between; padding: 0 42px; border-bottom: 1px solid var(--line); background: rgba(255,255,255,.92); backdrop-filter: blur(12px); }
.breadcrumbs { display: flex; align-items: center; gap: 10px; color: #9ba1ae; font-size: 12px; }
.breadcrumbs strong { color: #555b6a; font-weight: 600; }
.crumb-slash { color: #c6c9d1; }
.topbar-actions { display: flex; align-items: center; gap: 20px; }
.today-label { color: #858b99; font-size: 11px; }
.avatar-small { width: 30px; height: 30px; font-size: 10px; }
.page-content { max-width: 1360px; margin: 0 auto; padding: 42px; }
.page-heading { margin-bottom: 27px; }
.page-heading h1 { margin: 8px 0 7px; color: #272d3a; font-size: clamp(26px, 3vw, 34px); font-weight: 700; letter-spacing: -1.15px; }
.page-heading p { margin: 0; color: #9399a8; font-size: 13px; }
.heading-row { display: flex; align-items: end; justify-content: space-between; gap: 18px; }

.button { display: inline-flex; min-height: 40px; align-items: center; justify-content: center; gap: 9px; padding: 0 16px; border: 1px solid transparent; border-radius: 8px; font-size: 12px; font-weight: 600; transition: background .15s, box-shadow .15s, transform .15s; }
.button:hover:not(:disabled) { transform: translateY(-1px); }
.button-primary { background: var(--purple); box-shadow: 0 4px 10px rgba(109, 99, 217, .17); color: #fff; }
.button-primary:hover:not(:disabled) { background: var(--purple-dark); }
.button-secondary { border-color: #e8e9ef; background: #fff; color: #626878; }
.button-secondary:hover:not(:disabled) { background: #fafaff; }
.button-small { min-height: 34px; padding: 0 12px; font-size: 11px; }
.text-button { padding: 4px 0; border: 0; background: transparent; color: #665bd1; font-size: 11px; font-weight: 700; }
.text-button:hover { color: #4f45bd; }
~~~


### Dashboard grid and projects (lines 108–164)

Grid controls card columns, Flexbox aligns project rows and status pills color-code state.

~~~css
.stat-grid, .detail-stat-grid { display: grid; grid-template-columns: repeat(4, minmax(0, 1fr)); gap: 15px; margin-bottom: 22px; }
.stat-card { display: flex; min-height: 150px; flex-direction: column; align-items: flex-start; padding: 17px 18px; border: 1px solid #eff0f4; border-radius: 12px; background: #fff; box-shadow: var(--shadow); }
.stat-icon { display: grid; width: 31px; height: 31px; margin-bottom: 12px; place-items: center; border-radius: 9px; font-size: 16px; }
.stat-icon.blue { background: #e9f2ff; color: #4784cf; }
.stat-icon.violet { background: #f0edff; color: #7866d6; }
.stat-icon.green { background: #e7f7f1; color: #32a17b; }
.stat-icon.orange { background: #fff3e5; color: #dc9847; }
.stat-label { color: #8d93a2; font-size: 11px; }
.stat-value { margin-top: 4px; color: #343a48; font: 700 25px Manrope, sans-serif; letter-spacing: -.8px; }
.stat-detail { margin-top: 5px; color: #a1a6b2; font-size: 10px; }

.content-grid { display: grid; grid-template-columns: minmax(0, 1.65fr) minmax(260px, .9fr); gap: 17px; }
.panel { min-width: 0; border: 1px solid #eff0f4; border-radius: 12px; background: #fff; box-shadow: var(--shadow); }
.project-panel, .focus-panel, .task-panel, .activity-panel, .project-members-panel { padding: 20px; }
.panel-heading { display: flex; align-items: flex-start; justify-content: space-between; gap: 12px; margin-bottom: 19px; }
.panel-heading h2, .table-heading h2 { margin: 0 0 4px; color: #353b49; font-size: 15px; font-weight: 700; letter-spacing: -.2px; }
.panel-heading p, .table-heading p { margin: 0; color: #a1a6b2; font-size: 10px; }
.snapshot-icon { color: #7268db; font-size: 18px; }
.project-list { display: grid; }
.project-row { display: flex; width: 100%; align-items: center; gap: 12px; padding: 13px 0; border: 0; border-top: 1px solid #f1f2f5; background: transparent; text-align: left; }
.project-row:hover .row-project-name strong { color: #6459d1; }
.project-symbol { display: grid; width: 35px; height: 35px; flex: 0 0 auto; place-items: center; border-radius: 10px; background: #f2f0ff; color: #786ddf; font-size: 15px; }
.row-project-name { display: grid; min-width: 105px; flex: 1; gap: 4px; }
.row-project-name strong { overflow: hidden; color: #454b59; font-size: 11px; font-weight: 600; text-overflow: ellipsis; white-space: nowrap; }
.row-project-name small { color: #a0a5b0; font-size: 9px; }
.row-progress { display: flex; width: 95px; align-items: center; gap: 7px; }
.row-progress small { min-width: 24px; color: #878d9b; font-size: 9px; }
.progress-track { display: block; height: 5px; overflow: hidden; flex: 1; border-radius: 5px; background: #f0f1f5; }
.progress-track > span { display: block; height: 100%; border-radius: inherit; background: linear-gradient(90deg, #7d73e5, #9d95f2); transition: width .25s; }
.status-pill { display: inline-flex; align-items: center; padding: 5px 8px; border-radius: 20px; background: #f0f1f4; color: #7e8492; font-size: 9px; font-weight: 600; white-space: nowrap; }
.status-pill.active, .status-pill.approved { background: #e7f6ef; color: #39966b; }
.status-pill.completed { background: #eaf1ff; color: #5980c8; }
.status-pill.on-hold { background: #fff3e3; color: #c1873d; }
.status-pill.pending { background: #fff3e3; color: #c1873d; }
.status-pill.rejected { background: #fdecec; color: #c96969; }
.row-chevron { color: #b6bac4; font-size: 19px; }
.snapshot-progress { display: flex; align-items: baseline; gap: 9px; margin: 26px 0 16px; }
.snapshot-value { color: #383e4c; font: 700 38px Manrope, sans-serif; letter-spacing: -1.7px; }
.snapshot-value small { color: #7167d9; font-size: 18px; }
.snapshot-progress > span { color: #999eaa; font-size: 10px; }
.focus-panel .progress-track { height: 7px; }
.snapshot-meta { display: flex; justify-content: space-between; margin-top: 9px; color: #9ca1ad; font-size: 9px; }
.focus-note { display: flex; gap: 10px; margin-top: 28px; padding: 12px; border-radius: 9px; background: #f8f7ff; color: #756bd7; }
.focus-note > span { font-size: 14px; }
.focus-note p { margin: 0; color: #858a9a; font-size: 10px; line-height: 1.55; }

.toolbar { display: flex; align-items: center; justify-content: space-between; margin: 26px 0 15px; }
.search-box { display: flex; width: min(340px, 100%); height: 38px; align-items: center; gap: 8px; padding: 0 11px; border: 1px solid #e8eaf0; border-radius: 8px; background: #fff; color: #999eab; }
.search-box > span { font-size: 20px; transform: rotate(-20deg); }
.search-box input { width: 100%; border: 0; outline: 0; color: #424858; font-size: 11px; }
.search-box input::placeholder { color: #b1b5bf; }
.result-count { color: #a1a6b2; font-size: 10px; }
.projects-grid { display: grid; grid-template-columns: repeat(3, minmax(0, 1fr)); gap: 15px; }
.project-card { position: relative; min-width: 0; padding: 18px; border: 1px solid #eff0f4; border-radius: 12px; background: #fff; box-shadow: var(--shadow); text-align: left; transition: transform .18s, box-shadow .18s; }
.project-card:hover { transform: translateY(-2px); box-shadow: 0 11px 28px rgba(34, 41, 58, .08); }
.project-card-top { display: flex; align-items: center; gap: 8px; }
.project-card-top .card-arrow { margin-left: auto; color: #b5bac5; font-size: 16px; }
~~~


### Work and data panels (lines 165–236)

Task states, activity rows, tables and card sections organize scoped data and actions.

~~~css
.project-card h3 { overflow: hidden; margin: 16px 0 5px; color: #363c49; font-size: 14px; text-overflow: ellipsis; white-space: nowrap; }
.project-card-manager { overflow: hidden; margin: 0; color: #9ba1ae; font-size: 10px; text-overflow: ellipsis; white-space: nowrap; }
.project-card-meta { display: flex; justify-content: space-between; gap: 7px; margin: 19px 0; color: #8e94a2; font-size: 9px; }
.project-progress-label { display: flex; justify-content: space-between; margin-bottom: 7px; color: #9298a5; font-size: 9px; }
.project-progress-label strong { color: #5d6473; font-size: 10px; }

.back-link { margin: 0 0 18px; padding: 0; border: 0; background: transparent; color: #7c8290; font-size: 11px; }
.back-link:hover { color: #5d53ca; }
.project-detail-heading { display: flex; align-items: center; justify-content: space-between; gap: 20px; }
.project-heading-actions { display: flex; align-items: center; gap: 10px; }
.detail-stat-grid { margin-top: 22px; }
.detail-grid { grid-template-columns: minmax(0, 1.65fr) minmax(245px, .8fr); }
.task-list { border-top: 1px solid #f0f1f4; }
.task-row { display: flex; min-height: 57px; align-items: center; gap: 10px; border-bottom: 1px solid #f1f2f5; }
.task-row-button { width: 100%; padding: 8px 0; border: 0; border-bottom: 1px solid #f1f2f5; background: transparent; text-align: left; }
.task-row-button:hover .task-copy strong { color: #6459d1; }
.task-status-dot { width: 8px; height: 8px; flex: 0 0 auto; border-radius: 50%; background: #c8cbd3; }
.task-status-dot.status-2 { background: #e4a857; }
.task-status-dot.status-3 { background: #42a784; }
.task-status-dot.status-4 { background: #8175dc; }
.task-copy { display: grid; min-width: 0; flex: 1; gap: 3px; }
.task-copy strong { overflow: hidden; color: #4b5160; font-size: 11px; font-weight: 600; text-overflow: ellipsis; white-space: nowrap; }
.task-copy small { color: #a0a5b1; font-size: 9px; }
.task-row select { max-width: 120px; padding: 6px 22px 6px 7px; border: 1px solid #eceef2; border-radius: 6px; background: #fff; color: #777d8c; font-size: 9px; }
.task-pill.status-4 { background: #f0edff; color: #7065ca; }
.task-pill.status-3 { background: #e7f6ef; color: #39966b; }
.task-due { color: #969baa; font-size: 9px; white-space: nowrap; }
.task-detail-title { display: flex; align-items: flex-start; justify-content: space-between; gap: 12px; }
.task-detail-title h3 { margin: 0; color: #383e4c; font-size: 17px; }
.task-detail-meta { display: grid; grid-template-columns: repeat(3, minmax(0, 1fr)); gap: 10px; margin: 17px 0; padding: 13px 0; border-top: 1px solid #f0f1f4; border-bottom: 1px solid #f0f1f4; }
.task-detail-meta span { display: grid; gap: 4px; color: #767c8a; font-size: 10px; }
.task-detail-meta strong { color: #a0a5b1; font-size: 9px; font-weight: 500; }
.task-action { margin-bottom: 12px; }
.review-message { margin: 0 0 12px; padding: 10px; border-radius: 7px; background: #f5f3ff; color: #7065ca; font-size: 10px; }
.deliverables-section { margin-top: 19px; }
.remove-member { color: #b26060; }
.checkbox-label { display: flex !important; align-items: center; gap: 8px !important; }
.checkbox-label input { width: auto !important; min-height: 0 !important; }
.team-section { margin-top: 24px; }
.admin-project-content .team-section { margin-top: 0; }
.task-filters { grid-template-columns: repeat(auto-fit, minmax(124px, 1fr)); margin-bottom: 14px; }
.clear-task-filters { grid-column: 1 / -1; justify-self: start; }
.subheading { display: flex; align-items: center; gap: 8px; margin-bottom: 12px; }
.subheading h3 { margin: 0; color: #434957; font-size: 12px; }
.subheading > span { display: grid; min-width: 18px; height: 18px; place-items: center; border-radius: 8px; background: #f0efff; color: #6d63d9; font-size: 9px; }
.member-list { display: grid; }
.member-row { display: flex; align-items: center; gap: 9px; padding: 9px 0; border-top: 1px solid #f1f2f5; }
.member-row .avatar { width: 29px; height: 29px; font-size: 9px; }
.member-row > span:nth-child(2) { display: grid; min-width: 0; flex: 1; gap: 3px; }
.member-row strong { overflow: hidden; color: #525867; font-size: 10px; text-overflow: ellipsis; white-space: nowrap; }
.member-row small, .member-date { color: #a0a5b1; font-size: 9px; }
.muted-copy { color: #a0a5b1; font-size: 10px; }
.activity-list { display: grid; }
.activity-item { display: flex; gap: 10px; padding: 12px 0; border-top: 1px solid #f1f2f5; }
.activity-dot { width: 8px; height: 8px; flex: 0 0 auto; margin-top: 4px; border: 2px solid #a9a2ed; border-radius: 50%; background: #f1efff; }
.activity-item p { margin: 0 0 5px; color: #5f6573; font-size: 10px; line-height: 1.5; }
.activity-item small { color: #a2a7b2; font-size: 9px; }

.table-panel { overflow: hidden; }
.table-heading { padding: 20px 20px 17px; }
.table-wrap { overflow-x: auto; }
table { width: 100%; border-collapse: collapse; text-align: left; }
th { padding: 11px 16px; border-top: 1px solid #f0f1f4; border-bottom: 1px solid #f0f1f4; background: #fbfbfd; color: #9ba1ad; font-size: 9px; font-weight: 600; letter-spacing: .2px; white-space: nowrap; }
td { padding: 13px 16px; border-bottom: 1px solid #f2f3f6; color: #777d8b; font-size: 10px; white-space: nowrap; }
tbody tr:last-child td { border-bottom: 0; }
td strong { color: #4c5260; font-size: 10px; font-weight: 600; }
.table-person { display: flex; align-items: center; gap: 9px; }
.table-person .avatar { width: 31px; height: 31px; font-size: 9px; }
.table-person > span:last-child { display: grid; gap: 3px; }
.table-person small { color: #9da2ae; font-size: 9px; }
.role-label { display: inline-flex; padding: 5px 8px; border-radius: 20px; background: #f0efff; color: #7167d2; font-size: 9px; font-weight: 600; }
.user-state { display: inline-flex; align-items: center; gap: 5px; font-size: 9px; }
~~~


### Forms and overlays (lines 237–337)

Inputs share box and focus rules, and modal/backdrop styling layers the dialogs over content.

~~~css
.user-state::before { width: 6px; height: 6px; border-radius: 50%; background: currentColor; content: ''; }
.user-state.enabled { color: #39966b; }
.user-state.disabled { color: #a1a6b0; }
.table-actions { display: flex; gap: 9px; }
.approve-button, .reject-button { padding: 5px 8px; border: 0; border-radius: 5px; background: #e9f6ef; color: #348b65; font-size: 9px; font-weight: 600; }
.reject-button { background: #fdf0ef; color: #c36868; }
.request-summary { display: flex; align-items: center; gap: 12px; margin-bottom: 17px; padding: 15px 18px; border: 1px solid #f2ebdc; border-radius: 10px; background: #fffbf4; }
.request-summary-icon { display: grid; width: 32px; height: 32px; place-items: center; border-radius: 9px; background: #fff1d9; color: #cc9147; font-size: 16px; }
.request-summary > div { display: grid; gap: 3px; }
.request-summary strong { color: #5a5860; font-size: 11px; }
.request-summary span:last-child { color: #9b9693; font-size: 9px; }

.empty-state { display: flex; min-height: 180px; flex-direction: column; align-items: center; justify-content: center; padding: 25px; text-align: center; }
.empty-icon { display: grid; width: 38px; height: 38px; margin-bottom: 10px; place-items: center; border-radius: 12px; background: #f3f1ff; color: #8278e1; font-size: 18px; }
.empty-state strong { margin-bottom: 5px; color: #555b69; font-size: 12px; }
.empty-state p { max-width: 260px; margin: 0; color: #9ba1ad; font-size: 10px; line-height: 1.5; }
.alert { display: flex; align-items: center; justify-content: space-between; gap: 10px; margin-bottom: 17px; padding: 10px 13px; border-radius: 8px; font-size: 11px; line-height: 1.4; }
.alert-error { border: 1px solid #f4d8d6; background: #fff6f5; color: #aa5750; }
.alert-success { border: 1px solid #d5ecde; background: #f3fbf5; color: #39805f; }
.alert button { border: 0; background: transparent; color: inherit; font-size: 17px; }
.loading-state { display: flex; min-height: 60vh; align-items: center; justify-content: center; gap: 10px; color: #9197a5; font-size: 12px; }
.spinner { width: 17px; height: 17px; border: 2px solid #e9e7fb; border-top-color: #776ddd; border-radius: 50%; animation: spin .7s linear infinite; }
@keyframes spin { to { transform: rotate(360deg); } }

.modal-backdrop { position: fixed; inset: 0; z-index: 10; display: grid; overflow-y: auto; place-items: center; padding: 20px; background: rgba(32, 36, 49, .42); backdrop-filter: blur(3px); }
.page-content:has(.modal-backdrop) > :is(.page-error, .page-notice) { display: none; }
.modal-card { width: min(100%, 500px); max-height: calc(100vh - 40px); overflow-y: auto; padding: 23px; border: 1px solid #eff0f4; border-radius: 14px; background: #fff; box-shadow: 0 20px 70px rgba(27, 31, 44, .2); }
.modal-heading { display: flex; align-items: center; justify-content: space-between; margin-bottom: 20px; }
.modal-heading h2 { margin: 0; color: #373d4b; font-size: 18px; }
.close-button { display: grid; width: 30px; height: 30px; place-items: center; border: 0; border-radius: 7px; background: #f5f5f8; color: #7d8390; font-size: 19px; }
.form-stack { display: grid; gap: 14px; }
.form-stack label { display: grid; gap: 6px; color: #606675; font-size: 10px; font-weight: 600; }
.form-stack input, .form-stack select, .form-stack textarea { width: 100%; min-width: 0; min-height: 39px; padding: 9px 10px; border: 1px solid #e8eaf0; border-radius: 7px; background: #fff; color: #404654; font-size: 11px; font-weight: 400; }
.form-stack textarea { resize: vertical; }
.form-stack input::placeholder, .form-stack textarea::placeholder { color: #b1b5c0; }
.form-row { display: grid; grid-template-columns: repeat(2, minmax(0, 1fr)); gap: 12px; }
.form-actions { display: flex; justify-content: flex-end; margin-top: 4px; }
.employee-picker { display: grid; max-height: 260px; gap: 8px; overflow-y: auto; }
.employee-picker .employee-option { display: flex; align-items: center; gap: 10px; padding: 10px; border: 1px solid #e8eaf0; border-radius: 7px; cursor: pointer; }
.employee-picker .employee-option input { width: auto; min-height: 0; flex: 0 0 auto; }
.employee-option > span { display: grid; gap: 3px; }
.employee-option strong { color: #424858; font-size: 11px; }
.employee-option small { color: #969baa; font-size: 10px; font-weight: 400; }
.admin-detail-stat-grid { grid-template-columns: repeat(3, minmax(0, 1fr)); }

.login-page { display: flex; min-height: 100vh; flex-direction: column; align-items: center; justify-content: center; padding: 35px 20px; background: radial-gradient(ellipse at 50% 35%, #f5f3ff 0, #f7f8fb 52%, #f5f7fb 100%); }
.login-brand { margin-bottom: 25px; }
.login-card { width: min(100%, 420px); padding: 35px; border: 1px solid #eceef4; border-radius: 15px; background: #fff; box-shadow: 0 16px 50px rgba(47, 51, 72, .07); }
.login-card .eyebrow { color: #8279d8; font-size: 9px; }
.login-card h1 { margin: 12px 0 6px; color: #303645; font-size: 27px; letter-spacing: -1px; }
.login-subtitle { margin-bottom: 24px; color: #969caa; font-size: 11px; }
.login-submit { width: 100%; margin-top: 5px; }
.login-submit span { margin-left: auto; font-size: 16px; }
.login-footnote { margin: 18px 0 0; color: #a2a7b2; text-align: center; font-size: 9px; }
.login-copyright { margin: 25px 0 0; color: #a5aab5; font-size: 9px; }

@media (max-width: 1100px) {
  .page-content { padding: 32px 26px; }
  .topbar { padding: 0 26px; }
  .projects-grid { grid-template-columns: repeat(2, minmax(0, 1fr)); }
  .stat-grid, .detail-stat-grid { gap: 10px; }
  .stat-card { padding: 15px; }
}

@media (max-width: 760px) {
  .sidebar { position: fixed; inset: auto 0 0; width: 100%; height: 63px; flex-direction: row; align-items: center; justify-content: space-around; padding: 5px 8px; border-top: 1px solid var(--line); border-right: 0; }
  .sidebar > .brand, .workspace-label, .sidebar-bottom { display: none; }
  .side-nav { display: flex; width: 100%; justify-content: space-around; gap: 3px; }
  .nav-item.mobile-signout { display: flex; }
  .nav-item { min-width: 64px; min-height: 48px; flex-direction: column; justify-content: center; gap: 1px; padding: 3px 6px; font-size: 9px; }
  .nav-icon { height: 21px; font-size: 16px; }
  .nav-count { position: absolute; transform: translate(17px, -12px); width: 16px; height: 16px; font-size: 8px; }
  .main-content { width: 100%; margin: 0; padding-bottom: 63px; }
  .topbar { height: 58px; padding: 0 18px; }
  .page-content { padding: 27px 18px; }
  .content-grid, .detail-grid { grid-template-columns: 1fr; }
  .focus-panel { min-height: 0; }
  .stat-grid, .detail-stat-grid { grid-template-columns: repeat(2, minmax(0, 1fr)); }
  .stat-card { min-height: 137px; }
  .heading-row { align-items: flex-start; }
  .heading-row > .button { align-self: center; flex: 0 0 auto; }
  .page-heading h1 { font-size: 27px; }
  .project-row { gap: 8px; }
  .row-progress { width: 72px; }
  .project-row .status-pill { display: none; }
  .detail-stat-grid .stat-card:last-child { grid-column: span 2; }
}

@media (max-width: 480px) {
  .page-content { padding: 23px 13px; }
  .topbar { padding: 0 13px; }
  .today-label { display: none; }
  .page-heading { margin-bottom: 21px; }
  .heading-row { flex-direction: column; align-items: stretch; }
  .heading-row > .button { align-self: flex-start; }
  .stat-grid, .detail-stat-grid { gap: 8px; }
  .stat-card { min-height: 132px; padding: 13px; }
  .projects-grid { grid-template-columns: 1fr; }
  .row-progress { display: none; }
  .project-panel, .focus-panel, .task-panel, .activity-panel, .project-members-panel { padding: 15px; }
  .project-card-meta { font-size: 9px; }
~~~


### Responsive layout (lines 338–400)

Media rules reduce grid columns, reflow page sections and adapt the sidebar or navigation to smaller screens.

~~~css
  .project-detail-heading { align-items: flex-start; }
  .project-heading-actions { flex-direction: column-reverse; align-items: flex-end; }
  .project-detail-heading > .status-pill { margin-top: 12px; }
  .form-row { grid-template-columns: 1fr; }
  .login-card { padding: 27px 22px; }
  .task-row select { max-width: 104px; }
  .task-due { display: none; }
  .task-detail-meta { grid-template-columns: 1fr; }
}

.admin-dashboard-stat-grid { grid-template-columns: repeat(4, minmax(0, 1fr)); }
.team-lead-stat-grid { grid-template-columns: repeat(3, minmax(0, 1fr)); }
.team-section .subheading > .text-button { margin-left: auto; }
.team-card-list { display: grid; gap: 12px; }
.team-card { padding: 14px; border: 1px solid #eff0f4; border-radius: 9px; background: #fcfcfe; }
.team-card-heading { display: flex; align-items: flex-start; justify-content: space-between; gap: 10px; }
.team-card-heading > div { display: grid; gap: 4px; }
.team-card-heading strong { color: #454b59; font-size: 11px; }
.team-card-heading small { color: #999eaa; font-size: 9px; }
.team-member-chips { display: flex; flex-wrap: wrap; gap: 6px; margin-top: 12px; }
.team-member-chip { padding: 5px 8px; border-radius: 20px; background: #f0efff; color: #7167d2; font-size: 9px; }
.team-progress-counts { display: flex; flex-wrap: wrap; gap: 7px 12px; margin-top: 12px; color: #9096a3; font-size: 9px; }
.task-description { margin: 0 0 15px; color: #707684; font-size: 11px; line-height: 1.55; white-space: pre-wrap; overflow-wrap: anywhere; }
.task-files { display: grid; gap: 7px; margin: 9px 0 13px; }
.task-file { display: flex; align-items: center; gap: 9px; padding: 9px; border: 1px solid #eff0f4; border-radius: 7px; }
.task-file > span { color: #786ddf; font-size: 15px; }
.task-file > div { display: grid; min-width: 0; flex: 1; gap: 3px; }
.task-file strong { overflow: hidden; color: #515765; font-size: 10px; text-overflow: ellipsis; white-space: nowrap; }
.task-file small { color: #a0a5b1; font-size: 9px; }
.file-upload { display: grid; gap: 6px; color: #777d8a; font-size: 10px; }
.file-upload input { width: 100%; color: #777d8a; font-size: 10px; }
.field-label { display: block; margin-bottom: 7px; color: #606675; font-size: 10px; font-weight: 600; }
.form-error { margin: 0; color: #b26060; font-size: 10px; }
.directory-heading { display: flex; align-items: center; justify-content: space-between; gap: 14px; }
.role-filter { display: grid; gap: 5px; color: #8d93a2; font-size: 9px; }
.role-filter select { min-width: 150px; padding: 8px 9px; border: 1px solid #e8eaf0; border-radius: 7px; background: #fff; color: #515765; font-size: 10px; }
.profile-card { display: flex; align-items: center; gap: 14px; padding: 20px; }
.profile-card .avatar { width: 48px; height: 48px; font-size: 14px; }
.profile-card h2 { margin: 0 0 4px; color: #3d4351; font-size: 15px; }
.profile-card p { margin: 0 0 8px; color: #969baa; font-size: 10px; }
.profile-details { display: flex; flex-wrap: wrap; gap: 8px 18px; margin: 0; font-size: 11px; }
.profile-details dt { color: #626979; }
.profile-details dd { margin: 0; color: #3d4351; }
.account-avatar { border: 0; cursor: pointer; }
.password-panel { max-width: 460px; margin-top: 18px; padding: 20px; }
.password-panel h2 { margin: 0 0 16px; font-size: 16px; }

@media (max-width: 1100px) {
  .admin-dashboard-stat-grid { grid-template-columns: repeat(3, minmax(0, 1fr)); }
}

@media (max-width: 760px) {
  .team-lead-stat-grid, .admin-dashboard-stat-grid { grid-template-columns: repeat(2, minmax(0, 1fr)); }
  .team-lead-sidebar .side-nav { justify-content: space-between; gap: 0; }
  .team-lead-sidebar .nav-item { min-width: 0; flex: 1 1 0; padding-right: 1px; padding-left: 1px; font-size: 8px; }
  .team-lead-sidebar .nav-icon { font-size: 14px; }
}

@media (max-width: 480px) {
  .directory-heading { align-items: stretch; flex-direction: column; }
  .role-filter select { width: 100%; }
}
~~~


## CSS reading map

- .sidebar and .main-content form the desktop frame. The sidebar's fixed positioning is paired with a left offset for the main content. .topbar uses sticky and z-index.
- .stat-grid and .detail-stat-grid use four equal Grid tracks. .content-grid uses different fractions for a main panel and a supporting panel. gap creates space without margin on every item.
- .project-row and .task-row-button use Flexbox for alignment, and .progress-track clips a colored child whose width reflects the percentage. .status-pill modifier names come from StatusPill.
- .table-wrap and responsive table utility classes allow horizontal movement when row content cannot shrink.
- .modal-backdrop and .modal-card place overlays above the normal workspace and constrain the visible panel. Focus rules in index.css support keyboard interaction.
- Media-query breakpoints at 1100px, 760px and 480px reflow cards and forms and adapt the sidebar. Later team-related media blocks add sizing rules for that content.

## Practical example

Follow the relevant stage of the [demo project walkthrough](../../11_End_to_End_Workflows.md) and locate the linked block.

## Viva practice

**Why use minmax(0, 1fr)?** It allows a grid column to shrink to fit the available space.

## Revision

Flexbox arranges controls along an axis. Grid sets card columns and major panels. Descendant selectors scope child typography. Media queries adapt navigation and layout.

[API reference](../../08_API_Reference.md) · [Business rules](../../12_Business_Logic.md)

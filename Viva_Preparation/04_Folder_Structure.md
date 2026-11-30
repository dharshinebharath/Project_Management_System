# Project inventory and coverage

Study Program.cs, AuthController.cs, UserExtensions.cs, AppDbContext.cs, ProjectsController.cs, TeamsController.cs, TasksController.cs, App.jsx and api.js first. Continue with dashboards, files, requests, then migration history and build files.

~~~text
Repository
  .gitignore
  AddTaskReviewAndComments.sql
  Novac.postman_collection.json
  README.md
  backend.Api/Controllers/AuthController.cs
  backend.Api/Controllers/DashboardController.cs
  backend.Api/Controllers/FilesController.cs
  backend.Api/Controllers/ProjectsController.cs
  backend.Api/Controllers/RequestsController.cs
  backend.Api/Controllers/TasksController.cs
  backend.Api/Controllers/TeamsController.cs
  backend.Api/Controllers/UsersController.cs
  backend.Api/Controllers/WeatherForecastController.cs
  backend.Api/DTOs/Dtos.cs
  backend.Api/DTOs/RegisterDto.cs
  backend.Api/Data/AppDbContext.cs
  backend.Api/Dockerfile
  backend.Api/Helpers/ProjectStaffing.cs
  backend.Api/Helpers/UserExtensions.cs
  backend.Api/Migrations/20261118053434_InitialCreate.Designer.cs
  backend.Api/Migrations/20261118053434_InitialCreate.cs
  backend.Api/Migrations/20261118150451_AddTaskReviewAndComments.Designer.cs
  backend.Api/Migrations/20261118150451_AddTaskReviewAndComments.cs
  backend.Api/Migrations/20261126150732_AddTeamsAndNotifications.Designer.cs
  backend.Api/Migrations/20261126150732_AddTeamsAndNotifications.cs
  backend.Api/Migrations/20261127043916_AddTaskDescription.Designer.cs
  backend.Api/Migrations/20261127043916_AddTaskDescription.cs
  backend.Api/Migrations/20261127093310_AddTeamResources.Designer.cs
  backend.Api/Migrations/20261127093310_AddTeamResources.cs
  backend.Api/Migrations/20261127103530_AddTeamActivity.Designer.cs
  backend.Api/Migrations/20261127103530_AddTeamActivity.cs
  backend.Api/Migrations/20261127111849_AddTaskStartDate.Designer.cs
  backend.Api/Migrations/20261127111849_AddTaskStartDate.cs
  backend.Api/Migrations/AppDbContextModelSnapshot.cs
  backend.Api/Models/Entities.cs
  backend.Api/Program.cs
  backend.Api/Properties/launchSettings.json
  backend.Api/Services/JwtService.cs
  backend.Api/WeatherForecast.cs
  backend.Api/appsettings.Development.json
  backend.Api/appsettings.json
  backend.Api/backend.Api.csproj
  backend.Api/backend.Api.http
  docker-compose.yml
  frontend/.gitignore
  frontend/Dockerfile
  frontend/README.md
  frontend/eslint.config.js
  frontend/index.html
  frontend/nginx.conf
  frontend/package-lock.json
  frontend/package.json
  frontend/public/favicon.svg
  frontend/public/icons.svg
  frontend/src/App.css
  frontend/src/App.jsx
  frontend/src/api.js
  frontend/src/assets/hero.png
  frontend/src/assets/react.svg
  frontend/src/assets/vite.svg
  frontend/src/index.css
  frontend/src/main.jsx
  frontend/vite.config.js
~~~

## Responsibilities

- **backend.Api/** contains startup, dependency and runtime files. **Controllers/** connects HTTP to business actions. **Services/** issues JWTs. **Helpers/** composes reusable visibility and staffing rules.
- **Models/** defines entity types. **DTOs/** defines client/server payloads. **Data/** maps types into SQL tables. **Migrations/** records changes to that mapping over time.
- **frontend/src/** mounts React, renders the app and wraps HTTP. **public/** and **src/assets/** supply visuals. The frontend root configures scripts, developer proxy and deployable static serving.
- Root reference files describe setup, SQL schema changes, manual Postman calls and Compose deployment.

## File coverage checklist

- [x] [backend.Api/Program.cs](../backend.Api/Program.cs) · [walkthrough](Backend_File_Explanations/Program.cs.md)
- [x] [backend.Api/Data/AppDbContext.cs](../backend.Api/Data/AppDbContext.cs) · [walkthrough](Backend_File_Explanations/Data/AppDbContext.cs.md)
- [x] [backend.Api/Models/Entities.cs](../backend.Api/Models/Entities.cs) · [walkthrough](Backend_File_Explanations/Models/Entities.cs.md)
- [x] [backend.Api/DTOs/Dtos.cs](../backend.Api/DTOs/Dtos.cs) · [walkthrough](Backend_File_Explanations/DTOs/Dtos.cs.md)
- [x] [backend.Api/DTOs/RegisterDto.cs](../backend.Api/DTOs/RegisterDto.cs) · [walkthrough](Backend_File_Explanations/DTOs/RegisterDto.cs.md)
- [x] [backend.Api/Services/JwtService.cs](../backend.Api/Services/JwtService.cs) · [walkthrough](Backend_File_Explanations/Services/JwtService.cs.md)
- [x] [backend.Api/Helpers/UserExtensions.cs](../backend.Api/Helpers/UserExtensions.cs) · [walkthrough](Backend_File_Explanations/Helpers/UserExtensions.cs.md)
- [x] [backend.Api/Helpers/ProjectStaffing.cs](../backend.Api/Helpers/ProjectStaffing.cs) · [walkthrough](Backend_File_Explanations/Helpers/ProjectStaffing.cs.md)
- [x] [backend.Api/Controllers/AuthController.cs](../backend.Api/Controllers/AuthController.cs) · [walkthrough](Backend_File_Explanations/Controllers/AuthController.cs.md)
- [x] [backend.Api/Controllers/UsersController.cs](../backend.Api/Controllers/UsersController.cs) · [walkthrough](Backend_File_Explanations/Controllers/UsersController.cs.md)
- [x] [backend.Api/Controllers/ProjectsController.cs](../backend.Api/Controllers/ProjectsController.cs) · [walkthrough](Backend_File_Explanations/Controllers/ProjectsController.cs.md)
- [x] [backend.Api/Controllers/TeamsController.cs](../backend.Api/Controllers/TeamsController.cs) · [walkthrough](Backend_File_Explanations/Controllers/TeamsController.cs.md)
- [x] [backend.Api/Controllers/TasksController.cs](../backend.Api/Controllers/TasksController.cs) · [walkthrough](Backend_File_Explanations/Controllers/TasksController.cs.md)
- [x] [backend.Api/Controllers/FilesController.cs](../backend.Api/Controllers/FilesController.cs) · [walkthrough](Backend_File_Explanations/Controllers/FilesController.cs.md)
- [x] [backend.Api/Controllers/RequestsController.cs](../backend.Api/Controllers/RequestsController.cs) · [walkthrough](Backend_File_Explanations/Controllers/RequestsController.cs.md)
- [x] [backend.Api/Controllers/DashboardController.cs](../backend.Api/Controllers/DashboardController.cs) · [walkthrough](Backend_File_Explanations/Controllers/DashboardController.cs.md)
- [x] [backend.Api/Controllers/WeatherForecastController.cs](../backend.Api/Controllers/WeatherForecastController.cs) · [walkthrough](Backend_File_Explanations/Controllers/WeatherForecastController.cs.md)
- [x] [backend.Api/WeatherForecast.cs](../backend.Api/WeatherForecast.cs) · [walkthrough](Backend_File_Explanations/WeatherForecast.cs.md)
- [x] [backend.Api/backend.Api.csproj](../backend.Api/backend.Api.csproj) · [walkthrough](Backend_File_Explanations/backend.Api.csproj.md)
- [x] [backend.Api/appsettings.json](../backend.Api/appsettings.json) · [walkthrough](Backend_File_Explanations/appsettings.json.md)
- [x] [backend.Api/appsettings.Development.json](../backend.Api/appsettings.Development.json) · [walkthrough](Backend_File_Explanations/appsettings.Development.json.md)
- [x] [backend.Api/Properties/launchSettings.json](../backend.Api/Properties/launchSettings.json) · [walkthrough](Backend_File_Explanations/Properties/launchSettings.json.md)
- [x] [backend.Api/backend.Api.http](../backend.Api/backend.Api.http) · [walkthrough](Backend_File_Explanations/backend.Api.http.md)
- [x] [backend.Api/Dockerfile](../backend.Api/Dockerfile) · [walkthrough](Backend_File_Explanations/Dockerfile.md)
- [x] [backend.Api/Migrations/20261118053434_InitialCreate.cs](../backend.Api/Migrations/20261118053434_InitialCreate.cs) · [walkthrough](Backend_File_Explanations/Migrations/20261118053434_InitialCreate.cs.md)
- [x] [backend.Api/Migrations/20261118150451_AddTaskReviewAndComments.cs](../backend.Api/Migrations/20261118150451_AddTaskReviewAndComments.cs) · [walkthrough](Backend_File_Explanations/Migrations/20261118150451_AddTaskReviewAndComments.cs.md)
- [x] [backend.Api/Migrations/20261126150732_AddTeamsAndNotifications.cs](../backend.Api/Migrations/20261126150732_AddTeamsAndNotifications.cs) · [walkthrough](Backend_File_Explanations/Migrations/20261126150732_AddTeamsAndNotifications.cs.md)
- [x] [backend.Api/Migrations/20261127043916_AddTaskDescription.cs](../backend.Api/Migrations/20261127043916_AddTaskDescription.cs) · [walkthrough](Backend_File_Explanations/Migrations/20261127043916_AddTaskDescription.cs.md)
- [x] [backend.Api/Migrations/20261127093310_AddTeamResources.cs](../backend.Api/Migrations/20261127093310_AddTeamResources.cs) · [walkthrough](Backend_File_Explanations/Migrations/20261127093310_AddTeamResources.cs.md)
- [x] [backend.Api/Migrations/20261127103530_AddTeamActivity.cs](../backend.Api/Migrations/20261127103530_AddTeamActivity.cs) · [walkthrough](Backend_File_Explanations/Migrations/20261127103530_AddTeamActivity.cs.md)
- [x] [backend.Api/Migrations/20261127111849_AddTaskStartDate.cs](../backend.Api/Migrations/20261127111849_AddTaskStartDate.cs) · [walkthrough](Backend_File_Explanations/Migrations/20261127111849_AddTaskStartDate.cs.md)
- [x] [README.md](../README.md) · [walkthrough](Backend_File_Explanations/Repository/README.md.md)
- [x] [AddTaskReviewAndComments.sql](../AddTaskReviewAndComments.sql) · [walkthrough](Backend_File_Explanations/Repository/AddTaskReviewAndComments.sql.md)
- [x] [docker-compose.yml](../docker-compose.yml) · [walkthrough](Backend_File_Explanations/Repository/docker-compose.yml.md)
- [x] [Novac.postman_collection.json](../Novac.postman_collection.json) · [walkthrough](Backend_File_Explanations/Repository/Novac.postman_collection.json.md)
- [x] [.gitignore](../.gitignore) · [walkthrough](Backend_File_Explanations/Repository/.gitignore.md)
- [x] [frontend/src/main.jsx](../frontend/src/main.jsx) · [walkthrough](Frontend_File_Explanations/src/main.jsx.md)
- [x] [frontend/src/api.js](../frontend/src/api.js) · [walkthrough](Frontend_File_Explanations/src/api.js.md)
- [x] [frontend/src/App.jsx](../frontend/src/App.jsx) · [walkthrough](Frontend_File_Explanations/src/App.jsx.md)
- [x] [frontend/src/App.css](../frontend/src/App.css) · [walkthrough](Frontend_File_Explanations/src/App.css.md)
- [x] [frontend/src/index.css](../frontend/src/index.css) · [walkthrough](Frontend_File_Explanations/src/index.css.md)
- [x] [frontend/index.html](../frontend/index.html) · [walkthrough](Frontend_File_Explanations/index.html.md)
- [x] [frontend/vite.config.js](../frontend/vite.config.js) · [walkthrough](Frontend_File_Explanations/vite.config.js.md)
- [x] [frontend/package.json](../frontend/package.json) · [walkthrough](Frontend_File_Explanations/package.json.md)
- [x] [frontend/eslint.config.js](../frontend/eslint.config.js) · [walkthrough](Frontend_File_Explanations/eslint.config.js.md)
- [x] [frontend/Dockerfile](../frontend/Dockerfile) · [walkthrough](Frontend_File_Explanations/Dockerfile.md)
- [x] [frontend/nginx.conf](../frontend/nginx.conf) · [walkthrough](Frontend_File_Explanations/nginx.conf.md)
- [x] [frontend/README.md](../frontend/README.md) · [walkthrough](Frontend_File_Explanations/README.md.md)
- [x] [frontend/.gitignore](../frontend/.gitignore) · [walkthrough](Frontend_File_Explanations/.gitignore.md)
- [x] [frontend/public/favicon.svg](../frontend/public/favicon.svg) · [walkthrough](Frontend_File_Explanations/public/favicon.svg.md)
- [x] [frontend/public/icons.svg](../frontend/public/icons.svg) · [walkthrough](Frontend_File_Explanations/public/icons.svg.md)
- [x] [frontend/src/assets/react.svg](../frontend/src/assets/react.svg) · [walkthrough](Frontend_File_Explanations/src/assets/react.svg.md)
- [x] [frontend/src/assets/vite.svg](../frontend/src/assets/vite.svg) · [walkthrough](Frontend_File_Explanations/src/assets/vite.svg.md)
- [x] [frontend/src/assets/hero.png](../frontend/src/assets/hero.png) · [walkthrough](Frontend_File_Explanations/src/assets/hero.png.md)

## Generated artifacts

- EF designer companions and model snapshot are generated. The [generated snapshot](../backend.Api/Migrations/AppDbContextModelSnapshot.cs) corroborates data types, indexes and relationships in [database notes](07_Database_and_ER_Diagram.md). Each listed migration walkthrough describes its Up and Down operations.
- package-lock.json is generated resolution metadata used by npm. Installed packages, bin, obj, dist and other generated output are excluded.

[Two-day plan](17_Two_Day_Study_Plan.md)

## Preparation checklist

- [x] Inventory, priorities and study order
- [x] Architecture, authentication, roles and workflow traces
- [x] Entity relationships, 10-table dictionary, SQL examples and ER diagram
- [x] All 40 controller actions, including content-type variants and the weather template
- [x] 54 file walkthroughs and linked original sources
- [x] 19-slide outline, speaking scripts and live demo
- [x] 179 practice questions, 30 source excerpts and interactive mock viva prompt

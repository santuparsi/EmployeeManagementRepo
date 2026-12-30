# EmployeeManagement

One ASP.NET Core Web API (.NET 10 LTS) for all 20 Azure DevOps training sessions. Includes CRUD, health checks, an in-memory employee store, and xUnit service tests. No Azure subscription or database is needed for the starter.

## Prerequisites
- .NET 10 SDK (not only runtime), Git and an editor such as VS Code.
- NuGet access for the initial test package restore. Run these commands from the extracted EmployeeManagement folder in PowerShell, Git Bash or macOS Terminal.

```sh
dotnet --version
dotnet restore EmployeeManagement.sln
dotnet build EmployeeManagement.sln --configuration Release --no-restore
dotnet test EmployeeManagement.sln --configuration Release --no-build
dotnet run --project src/EmployeeManagement.Api --launch-profile http
```

Open http://localhost:5080/health (expected HTTP 200, Healthy). Stop the app with Ctrl+C.
Open EmployeeManagement.http using a REST client or use curl (curl.exe on Windows PowerShell).

| Method | Route | Expected success |
|---|---|---|
| GET | / | 200, app name and environment |
| GET | /health | 200, Healthy |
| GET | /api/employees | 200, list |
| GET | /api/employees/1 | 200, employee |
| POST | /api/employees | 201, assigned ID and Location |
| PUT | /api/employees/{id} | 200, updated employee |
| DELETE | /api/employees/{id} | 204 |

Missing ID: 404. Invalid required fields or email: 400. POST and PUT require name, email and department. Use the actual created ID in subsequent calls. Eight unit tests are included.

## Course continuity
- Existing Azure Boards project: EmployeeManagement. Keep the work items created in Session 2; use actual work item IDs in branch names and commit messages.
- Repository name: EmployeeManagement; default branch: main.
- The ZIP intentionally has no .git directory, remote URL, pipelines or cloud resources. Start version control in Session 3, publish to the chosen repository in Session 4 and add later automation incrementally.
- See [Azure Boards mapping](docs/AzureBoards.md), [Session 3 Git demonstrations](docs/Session03-Git-Lab.md) and [course continuity](docs/CourseRoadmap.md).

## Lab limitations
The store is in memory and resets on restart. Each deployment replica has separate data. It is intentionally lightweight for Git/CI/CD/containers and must not be used for real employee information. The health check reports application liveness, not database readiness. The API uses HTTP for the local lab and has no authentication; restrict any cloud deployment to the approved training environment. Never expose real HR records or secrets. Introduce persistence/authentication separately if required. Build and tests must be verified on a .NET 10 machine before class.
## Employee Management Features

- Employee registration
- Employee retrieval
- Employee update
- Employee deletion
- Application health check
Local health-check endpoint: /health
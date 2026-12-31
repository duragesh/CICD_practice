# Employee Management API - CI/CD practice

.NET 8 ASP.NET Core REST API with in-memory storage, xUnit tests, Docker, Azure Pipelines, and GitHub Actions.

## Prerequisites
- .NET 8 SDK
- Git
- Optional: Docker

## Run locally
```bash
dotnet restore tests/EmployeeManagement.Tests/EmployeeManagement.Tests.csproj
dotnet build tests/EmployeeManagement.Tests/EmployeeManagement.Tests.csproj
dotnet test tests/EmployeeManagement.Tests/EmployeeManagement.Tests.csproj
dotnet run --project src/EmployeeManagement.Api --urls http://localhost:5000
```

## API endpoints
- `GET /health` health check
- `GET /api/employees` list
- `GET /api/employees/{id}` details
- `POST /api/employees` create
- `PUT /api/employees/{id}` update
- `DELETE /api/employees/{id}` delete

Example:
```bash
curl -X POST http://localhost:5000/api/employees -H 'Content-Type: application/json' -d '{"name":"Asha","department":"IT"}'
curl http://localhost:5000/api/employees
```

Data is stored in memory and resets when the process restarts. No database or authentication is configured; this is for CI/CD practice, not production.

## Push to repository
```bash
git init
git add .
git commit -m "Initial employee API"
git branch -M main
git remote add origin YOUR_REPOSITORY_URL
git push -u origin main
```

## Azure DevOps
Create a pipeline from the repository and select `azure-pipelines.yml`. It restores, builds, tests, publishes and uploads a build artifact. To deploy to Azure App Service, create an Azure service connection and add a deployment stage with your actual app name and connection name.

## GitHub Actions
Push to `main` or open a pull request. The workflow in `.github/workflows/dotnet.yml` builds, tests and uploads the published application artifact.

## Docker
```bash
docker build -t employee-api .
docker run --rm -p 8080:8080 employee-api
```
Open `http://localhost:8080/health`.

## CI vs CD
The included workflows implement CI and publish deployment-ready artifacts. Actual deployment (CD) requires your cloud target and credentials to be configured.

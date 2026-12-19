# Freelance Platform

A full-stack freelance project collaboration platform where Clients post projects and Freelancers submit proposals. Built with ASP.NET Core, SQL Server, and Angular, and containerized with Docker Compose.

## Architecture

```text
Angular SPA (port 4200) --> ASP.NET Core Web API (port 8080) --> SQL Server (port 1433)
```

- **Frontend:** Angular 22, TypeScript, and Nginx (Docker image).
- **API:** ASP.NET Core 11 Web API, ASP.NET Core Identity, JWT authentication, and Entity Framework Core.
- **Database:** SQL Server 2022. EF Core applies database migrations when the API starts.
- **Containers:** Docker Compose starts the database, API, and frontend.

## Features

- Register and sign in as a Client or Freelancer.
- Browse open projects; Clients can create, view, and complete their projects.
- Freelancers can submit proposals and view their proposals.
- Clients can review proposals and accept one; other proposals for that project are rejected.
- JWT-protected endpoints with role-based authorization.

## Run with Docker Compose

Prerequisites: Docker Desktop (or Docker Engine) with the Compose plugin.

1. Copy `.env.example` to `.env` and replace both values with local-only credentials. Keep `.env` private; it is ignored by Git.
2. From the repository root, run:

   ```bash
   docker compose up --build
   ```

3. Open the frontend at [http://localhost:4200](http://localhost:4200). The API is at [http://localhost:8080](http://localhost:8080), with Swagger UI at [http://localhost:8080/swagger](http://localhost:8080/swagger) while running in Development.

To stop the containers, press `Ctrl+C` and run `docker compose down`. To also remove the local database volume, run `docker compose down --volumes` (this permanently deletes its data).

## Run locally

- **API:** Configure `ConnectionStrings:DefaultConnection` and `Jwt:Key` via user secrets or environment variables, then run `dotnet run --project FreelancePlatform/FreelancePlatform.csproj`. The API listens on the URL configured by its launch profile.
- **Frontend:** In `frontend/`, run `npm ci` and then `npm start`. The Angular development server is available at [http://localhost:4200](http://localhost:4200); the API's development CORS policy allows this origin.

## Build and test

```bash
dotnet build FreelancePlatform/FreelancePlatform.csproj --configuration Release
cd frontend
npm ci
npm run build
npm test -- --watch=false
```

GitHub Actions runs the .NET build and Angular build and unit tests for pushes to `master`, pull requests targeting `master`, and manual workflow dispatches. The API currently has no separate .NET test project.

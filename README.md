# Bank Appointment Booking System

A three-tier web application for booking bank branch appointments.

---

## How to Run This Project

### Option A — Using Docker (recommended)

> **Prerequisites:** [Docker Desktop](https://www.docker.com/products/docker-desktop/) installed and running.

**Step 1.** Open a terminal and navigate to the project root folder:

```powershell
cd "c:\Work\Practice\Bank Appointment"
```

**Step 2.** Build and start all services with one command:

```powershell
docker-compose up --build
```

**Step 3.** Wait for the build to complete. Once you see logs from all services, open your browser and go to:

```
http://localhost:3000
```

**Step 4.** To stop all services, press `Ctrl+C` in the terminal, then run:

```powershell
docker-compose down
```

To also remove the database volume (fresh start):

```powershell
docker-compose down -v
```

---

### Option B — Running Locally Without Docker

> **Prerequisites:**
> - [.NET 7 SDK](https://dotnet.microsoft.com/download/dotnet/7.0) (or later)
> - [Node.js 20+](https://nodejs.org/)

**Step 1.** Open a terminal and navigate to the project root:

```powershell
cd "c:\Work\Practice\Bank Appointment"
```

**Step 2.** Start the Data API (backend database service):

```powershell
cd backend/data
$env:ASPNETCORE_ENVIRONMENT="Development"
dotnet run
```

Leave this terminal running. The Data API starts on **http://localhost:5002**.

**Step 3.** Open a **second terminal** and start the Gateway API:

```powershell
cd "c:\Work\Practice\Bank Appointment\backend\gateway"
$env:ASPNETCORE_ENVIRONMENT="Development"
dotnet run
```

Leave this terminal running. The Gateway starts on **http://localhost:5001**.

**Step 4.** Open a **third terminal** and start the Frontend:

```powershell
cd "c:\Work\Practice\Bank Appointment\frontend"
npm install --legacy-peer-deps
npm run dev
```

The frontend starts on **http://localhost:3000**.

**Step 5.** Open your browser and go to:

```
http://localhost:3000
```

**Step 6.** To stop any service, press `Ctrl+C` in its terminal.

---

## Default Login Credentials

| Role  | Username | Password   |
|-------|----------|------------|
| Admin | `admin`  | `admin123` |

---

## Architecture

| Service       | Tech                              | Port  |
|---------------|-----------------------------------|-------|
| **Frontend**  | React 18 + TypeScript + Vite      | 3000  |
| **Gateway**   | ASP.NET 7 Web API (BFF)           | 5001  |
| **Data API**  | ASP.NET 7 Web API + EF Core       | 5002  |
| **Database**  | PostgreSQL 15                      | 5432  |

```
Browser (:3000) ──> Gateway (:5001) ──> Data API (:5002) ──> PostgreSQL (:5432)
```

> If PostgreSQL isn't running, the Data API automatically falls back to SQLite (dev) or InMemory.

---

## Running Tests

### Backend (xUnit — 34 tests)

```powershell
dotnet test backend/data.Tests
```

### Frontend (Vitest + React Testing Library — 17 tests)

```powershell
cd frontend
npm run test
```

### Run all tests at once

```powershell
dotnet test backend/data.Tests ; cd frontend ; npm run test ; cd ..
```

---

## Project Structure

```
├── docker-compose.yml          # Full-stack orchestration
├── backend/
│   ├── data/                   # Data API — EF Core, controllers, models
│   │   ├── Dockerfile
│   │   ├── Controllers/
│   │   ├── Models.cs
│   │   ├── AppDbContext.cs
│   │   └── DbSeeder.cs
│   ├── data.Tests/             # Backend unit tests (xUnit)
│   └── gateway/                # Gateway / BFF API
│       ├── Dockerfile
│       └── Controllers/
└── frontend/                   # React + TypeScript client
    ├── Dockerfile
    ├── nginx.conf              # Production proxy config
    ├── src/
    │   ├── App.tsx
    │   └── App.test.tsx
    └── .env.production         # API URL for Docker builds
```

---

## Environment Variables

| Variable | Service | Default | Description |
|----------|---------|---------|-------------|
| `ASPNETCORE_URLS` | Data API | `http://localhost:5002` | Binding URL |
| `ConnectionStrings__DefaultConnection` | Data API | — | PostgreSQL connection string |
| `DataApiUrl` | Gateway | `http://localhost:5002/` | Data API base URL |
| `VITE_API_URL` | Frontend | `http://localhost:5001/api` | API base URL (relative `/api` in Docker) |

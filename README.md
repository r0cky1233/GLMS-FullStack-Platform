# GLMS Full-Stack Platform

A decoupled full-stack application for managing clients, contracts, and service requests, built with **ASP.NET Core Web API**, **ASP.NET Core MVC**, **Entity Framework**, **Docker**, and automated integration tests.

## Solution Structure

```
PROG7311Part3/
├── GlmsApi/                  ← NEW: ASP.NET Core Web API (backend)
├── ST10448759PROG3AP2/       ← UPDATED: MVC Frontend (no longer touches DB directly)
├── GlmsApi.Tests/            ← NEW: Integration Tests
├── docker-compose.yml
└── PROG7311Part3.sln
```

## Login Credentials
- **Username:** admin  
- **Password:** admin123

---

## Running Locally (Visual Studio)

1. Open `PROG7311Part3.sln`
2. Right-click the solution → **Set Startup Projects** → **Multiple startup projects**
3. Set both `GlmsApi` and `ST10448759PROG3AP2` to **Start**
4. Run — the API starts on `https://localhost:7001`, MVC on `https://localhost:7000`
5. The MVC `appsettings.Development.json` already points to `https://localhost:7001/`

> **Note:** GlmsApi will auto-create the database on first run using LocalDB.

---

## Running with Docker

Make sure Docker Desktop is running, then from the root folder:

```bash
docker-compose up --build
```

| Service | URL |
|---|---|
| MVC Frontend | http://localhost:5000 |
| Web API | http://localhost:5001 |
| Swagger | http://localhost:5001/swagger |

---

## Running the Tests

```bash
cd GlmsApi.Tests
dotnet test
```

Or right-click `GlmsApi.Tests` in Visual Studio → **Run Tests**

---

## API Endpoints

| Method | Endpoint | Description |
|---|---|---|
| POST | /api/auth/login | Get JWT token |
| GET | /api/clients | List all clients |
| POST | /api/clients | Create a client |
| GET | /api/contracts | List contracts (supports ?status=Active filter) |
| POST | /api/contracts | Create a contract |
| PATCH | /api/contracts/{id}/status | Approve / Decline a contract |
| GET | /api/servicerequests | List all service requests |
| POST | /api/servicerequests | Create a service request (enforces business rules) |

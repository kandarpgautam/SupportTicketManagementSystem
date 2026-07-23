# Support Ticket Management System

A backend-heavy support ticket management application with a .NET Web API, React frontend, and SQLite persistence.

## Features

- Create, list, view, and update support tickets
- Add comments to tickets
- Keyword search and status filtering
- Strict ticket status state machine with validation
- Seeded users (Admin, Agent, Customer)
- Integration tests for state machine transitions

## Tech Stack

- **Backend:** ASP.NET Core 8 Web API, Entity Framework Core, SQLite
- **Frontend:** React 19, TypeScript, Vite
- **Tests:** xUnit, ASP.NET Core integration testing

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- [Node.js 20+](https://nodejs.org/)

## Quick Start

### Backend

```bash
cd backend
dotnet restore
dotnet run --project SupportTicket.Api
```

API runs at `http://localhost:5000`.

### Frontend

```bash
cd frontend
npm install
npm run dev
```

UI runs at `http://localhost:5173` and proxies API requests to the backend.

### Run Tests

```bash
cd backend
dotnet test
```

## API Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/tickets` | List tickets (`keyword`, `status` query params) |
| GET | `/api/tickets/{id}` | Get ticket by ID |
| POST | `/api/tickets` | Create ticket |
| PUT | `/api/tickets/{id}` | Update ticket fields |
| PATCH | `/api/tickets/{id}/status` | Update ticket status (state machine) |
| GET | `/api/comments/ticket/{ticketId}` | List comments |
| POST | `/api/comments/ticket/{ticketId}` | Add comment |
| GET | `/api/users` | List seeded users |

## Status State Machine

| From | Allowed To |
|------|------------|
| Open | In Progress, Cancelled |
| In Progress | Resolved, Cancelled |
| Resolved | Closed |
| Closed | *(terminal)* |
| Cancelled | *(terminal)* |

Invalid transitions return `400 Bad Request`.

## Seeded Users

| ID | Name | Role |
|----|------|------|
| 1 | Alice Admin | Admin |
| 2 | Bob Agent | Agent |
| 3 | Carol Customer | Customer |

## Project Structure

```
backend/          .NET API and integration tests
frontend/         React UI
database/         Database setup notes
ai-prompts/       AI prompt history by lifecycle phase
tool-specific/    Cursor workflow artifacts
```

## Database

SQLite database file `supportticket.db` is created automatically on first run. See [database/setup-notes.md](database/setup-notes.md).

## Lifecycle Artifacts

Planning, design, testing, and review documentation are in the repository root and `tool-specific/cursor-workflow/`.

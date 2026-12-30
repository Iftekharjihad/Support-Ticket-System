# Support Ticket System

Backend API for a support ticket system, built with ASP.NET Core and Clean Architecture.

## Tech Stack

- ASP.NET Core Web API
- Clean Architecture (Domain / Application / Infrastructure / API)
- Swagger / OpenAPI

## Project Structure

```text
SupportTicketSystem/
├── backend/
│   ├── SupportTicketSystem.Domain/          # Entities, enums, core rules
│   ├── SupportTicketSystem.Application/     # Use cases, interfaces, DTOs
│   ├── SupportTicketSystem.Infrastructure/  # Database, external services
│   └── SupportTicketSystem.Api/             # Controllers, Program.cs
├── docs/                                    # ER diagram and documentation
└── frontend/                                # Planned
```

Dependencies point inward: `Api -> Infrastructure/Application -> Domain`.
The Domain layer does not depend on any other layer.

## Getting Started

1. Open `backend/SupportTicketSystem.slnx` in Visual Studio.
2. Set `SupportTicketSystem.Api` as the startup project.
3. Run with IIS Express and open `/swagger` in the browser.
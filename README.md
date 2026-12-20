# Campus Venue & Event Reservation Portal

A web application for student organizations to reserve campus venues for events and request event equipment. The app uses an ASP.NET Core Web API, a SQLite database, and a plain HTML/CSS/JavaScript frontend served from `wwwroot`.

## Members and Roles

- [Name] - Project Lead / Backend Developer
- [Name] - Frontend Developer
- [Name] - Database Developer
- [Name] - Documentation and QA
- [Name] - Git and Repository Manager

## System Architecture

The browser loads static files from `wwwroot` and calls the Web API with `fetch`. Controllers delegate validation and business rules to services, services use repositories, and repositories access SQLite with parameterized ADO.NET commands.

```mermaid
flowchart LR
    UI["Browser UI<br/>HTML + CSS + vanilla JavaScript"] -->|"fetch JSON"| API["ASP.NET Core Web API<br/>Controllers"]
    API --> Services["Services<br/>validation + business rules"]
    Services --> Repos["Repositories<br/>ADO.NET + parameterized SQL"]
    Repos --> DB[("SQLite<br/>campus_venue.db")]
```

### Tech Stack

| Layer | Technology | Purpose |
|---|---|---|
| Backend | C# / .NET 8 | Application language and runtime |
| Web API | ASP.NET Core Web API (controllers) | REST endpoints for all four entities |
| Frontend | HTML, CSS, vanilla JavaScript | Responsive UI using the Fetch API |
| Database | SQLite | Local relational data storage |
| Data access | Microsoft.Data.Sqlite + ADO.NET | Parameterized queries and transactions |
| Tooling | Git and GitHub | Branch, pull request, and review workflow |

### Project Structure

```text
/Controllers   API controllers and shared API error handling
/Data          DatabaseHelper and one repository per entity
/Models        Organization, Venue, EventBooking, EquipmentRequest
/Services      Validation and business rules
/wwwroot       index.html, CSS, and one JavaScript file per module
Program.cs     Application startup, dependency registration, static hosting
```

## Features

- Full CRUD for organizations, venues, event bookings, and equipment requests.
- Live table refresh after every add, edit, or delete.
- Name-based dropdowns for organizations, venues, and bookings.
- Row selection fills the form for editing.
- Clear/Reset button on every form and a search box above every table.
- Client-side and server-side validation.
- Duplicate organization and venue names are rejected.
- Event dates cannot be in the past, and end times must be after start times.
- Expected attendees cannot exceed the selected venue's capacity.
- Overlapping Pending/Approved bookings are prevented for the same venue, date, and time.
- Foreign keys are enabled, and parent records with children cannot be deleted.
- Friendly JSON error messages appear in the page's message area.
- Confirmation before deleting a record.
- Responsive layout with navigation tabs.
- Automatic database creation and demo seed data on first run.

## Database Schema

```mermaid
erDiagram
    ORGANIZATION ||--o{ EVENT_BOOKING : creates
    VENUE ||--o{ EVENT_BOOKING : hosts
    EVENT_BOOKING ||--o{ EQUIPMENT_REQUEST : includes

    ORGANIZATION {
        INTEGER OrganizationId PK
        TEXT Name UK
        TEXT Adviser
        TEXT ContactEmail
        TEXT ContactNumber
    }

    VENUE {
        INTEGER VenueId PK
        TEXT Name UK
        TEXT Location
        INTEGER Capacity
        BOOLEAN IsAvailable
    }

    EVENT_BOOKING {
        INTEGER BookingId PK
        INTEGER OrganizationId FK
        INTEGER VenueId FK
        TEXT EventTitle
        TEXT EventDate
        TEXT StartTime
        TEXT EndTime
        INTEGER ExpectedAttendees
        TEXT Status
    }

    EQUIPMENT_REQUEST {
        INTEGER RequestId PK
        INTEGER BookingId FK
        TEXT EquipmentName
        INTEGER Quantity
        TEXT Status
    }
```

### Relationships and Constraints

- One organization can have many event bookings.
- One venue can have many event bookings.
- One event booking can have many equipment requests.
- `PRAGMA foreign_keys = ON` is executed for every database connection.
- Parent deletes use `ON DELETE RESTRICT`.
- Organization and venue names are unique and case-insensitive.
- Status values and positive numeric fields are protected by `CHECK` constraints.

## API Endpoints

Each entity supports the same REST shape:

| Entity | Base Route |
|---|---|
| Organizations | `/api/organizations` |
| Venues | `/api/venues` |
| Event Bookings | `/api/bookings` |
| Equipment Requests | `/api/equipment-requests` |

For each route:

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/{entity}` | List records; optional `?search=text` |
| GET | `/api/{entity}/{id}` | Get one record |
| POST | `/api/{entity}` | Create a record |
| PUT | `/api/{entity}/{id}` | Update a record |
| DELETE | `/api/{entity}/{id}` | Delete a record |

Errors return a JSON body such as:

```json
{ "message": "This venue still has event bookings. Delete or reassign those bookings first." }
```

## Setup and Installation

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- Git
- A modern web browser
- Optional: Visual Studio 2022, Visual Studio Code, or another C# editor

### Clone and Run

```bash
git clone https://github.com/<your-username>/campus-venue-reservation.git
cd campus-venue-reservation
dotnet restore
dotnet run
```

Open:

```text
http://localhost:5000
```

The application creates `campus_venue.db` automatically on first run and inserts sample organizations, venues, bookings, and equipment requests. Delete the database file if you want to reset the demo data.

The SQLite package is already referenced in the project file. To re-add it:

```bash
dotnet add package Microsoft.Data.Sqlite
```

## Validation Rules

| Area | Rule |
|---|---|
| Required fields | Names, titles, booking references, dates, and times cannot be empty |
| Numbers | Capacity, attendees, and quantity must be positive whole numbers |
| Email | Organization contact email must be valid when supplied |
| Dates | Event date cannot be in the past |
| Times | End time must be after start time |
| Capacity | Attendees cannot exceed the venue capacity |
| Uniqueness | Organization and venue names must be unique |
| Availability | A venue cannot have overlapping Pending/Approved bookings |
| References | Foreign keys must point to existing organizations, venues, or bookings |
| Parent deletes | Records with dependent children cannot be deleted |

## Development Workflow

- `main` contains stable, released work.
- `dev` is the integration branch.
- Each feature is developed on its own branch and merged into `dev` through a pull request.
- Final releases merge `dev` into `main` through a pull request.
- Commit messages use a short prefix: `feat:`, `fix:`, `docs:`, `style:`, `refactor:`, or `chore:`.

Example:

```text
feature/organization-crud -> PR -> dev -> PR -> main
```

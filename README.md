# Campus Venue & Event Reservation Portal

A web app for reserving campus venues and requesting equipment for events. A student organization can choose a venue, submit a booking, and attach equipment requests to that booking. The same interface is used to manage the records and update their approval status.

The frontend is plain HTML, CSS, and JavaScript. The backend is an ASP.NET Core Web API on .NET 8, and the data is stored in a local SQLite file. There is no frontend build step and no separate database server to install.

## System Architecture

The browser loads the static files from `wwwroot` and calls the API with `fetch`. Controllers receive the requests, services handle validation and business rules, repositories run the SQL, and SQLite stores the data.

```mermaid
flowchart LR
    UI["Browser UI<br/>HTML + CSS + vanilla JavaScript"] -->|"fetch JSON"| API["ASP.NET Core Web API<br/>Controllers"]
    API --> Services["Services<br/>validation + business rules"]
    Services --> Repos["Repositories<br/>ADO.NET + parameterized SQL"]
    Repos --> DB[("SQLite<br/>campus_venue.db")]
```

### Tech Stack

| Layer | Technology | Why it is used |
|---|---|---|
| Backend | C# / .NET 8 | Main language and runtime |
| Web API | ASP.NET Core Web API (controllers) | REST endpoints for the four entities |
| Frontend | HTML, CSS, vanilla JavaScript | Simple UI with no extra framework |
| Database | SQLite | Small local database with no server setup |
| Data access | Microsoft.Data.Sqlite + ADO.NET | Parameterized queries and transactions |
| Tooling | Git and GitHub | Branches, pull requests, and review |

### Project Structure

```text
/Controllers   API controllers and shared API error handling
/Data          DatabaseHelper and one repository per entity
/Models        Organization, Venue, EventBooking, EquipmentRequest
/Services      Validation and business rules
/wwwroot       index.html, CSS, and one JavaScript file per module
Program.cs     Startup, dependency registration, and static file hosting
```

## What the App Can Do

- Create, view, update, and delete organizations, venues, bookings, and equipment requests.
- Refresh each table immediately after a change, without reloading the page.
- Choose organizations, venues, and bookings from dropdowns that show names instead of IDs.
- Click a table row to load that record into the form for editing.
- Clear a form with one button and search any table from its search box.
- Validate input in the browser and again on the server.
- Reject duplicate organization and venue names.
- Reject past event dates and end times that are not after the start time.
- Reject bookings with more attendees than the venue's capacity.
- Prevent overlapping Pending or Approved bookings for the same venue, date, and time.
- Keep foreign keys enabled and block deleting records that still have children.
- Show readable JSON error messages in the page's message area instead of `alert()` popups.
- Ask for confirmation before deleting a record.
- Work on smaller screens as well as desktop.
- Create the database and sample data automatically on the first run.

## Running It Locally

You need the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0), Git, and a modern browser. Visual Studio 2022, Visual Studio Code, or any C# editor is optional.

```bash
git clone https://github.com/<your-username>/campus-venue-reservation.git
cd campus-venue-reservation
dotnet restore
dotnet run
```

Then open:

```text
http://localhost:5000
```

The app creates `campus_venue.db` on startup and adds sample organizations, venues, bookings, and equipment requests when the database is empty. If you want a clean demo, delete the database file and run the app again.

`Microsoft.Data.Sqlite` is already in the project file. If it ever needs to be added again:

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

## Notes From Development

- Event dates and times are stored as text in `yyyy-MM-dd` and `HH:mm` formats. This keeps SQLite comparisons simple and predictable.
- Two time ranges are treated as overlapping when one starts before the other ends and the other starts before the first ends. This means back-to-back bookings are allowed.
- Rejected and cancelled bookings do not reserve a venue, so they are left out of the overlap check.
- Search happens in SQL through parameterized `LIKE` queries instead of hiding rows in the browser.
- The seed routine checks whether organizations already exist, so restarting the app does not duplicate the sample data.

## Development Workflow

- `main` holds stable, released work.
- `dev` is the integration branch.
- Each feature is built on its own branch and merged into `dev` through a pull request.
- Releases merge `dev` into `main` through a final pull request.
- Commit messages use a short prefix: `feat:`, `fix:`, `docs:`, `style:`, `refactor:`, or `chore:`.

using System.Globalization;
using Microsoft.Data.Sqlite;

namespace CampusVenueReservation.Data;

/// <summary>
/// Owns the SQLite connection details, schema creation and first-run sample data.
/// Repositories will reuse <see cref="GetConnection"/> so foreign keys are always on.
/// </summary>
public static class DatabaseHelper
{
    public static string DatabasePath { get; } =
        Path.Combine(AppContext.BaseDirectory, "campus_venue.db");

    public static SqliteConnection GetConnection()
    {
        var connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = DatabasePath,
            Mode = SqliteOpenMode.ReadWriteCreate
        }.ToString();

        var connection = new SqliteConnection(connectionString);
        connection.Open();

        // SQLite disables foreign keys per connection by default.
        // Turning them on here guarantees every repository gets the same behavior.
        using var pragma = connection.CreateCommand();
        pragma.CommandText = "PRAGMA foreign_keys = ON;";
        pragma.ExecuteNonQuery();

        return connection;
    }

    public static void InitializeDatabase()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(DatabasePath)!);

        using var connection = GetConnection();
        CreateSchema(connection);
        SeedSampleData(connection);
    }

    private static void CreateSchema(SqliteConnection connection)
    {
        const string schemaSql = """
            CREATE TABLE IF NOT EXISTS Organization (
                OrganizationId INTEGER PRIMARY KEY AUTOINCREMENT,
                Name           TEXT NOT NULL COLLATE NOCASE UNIQUE,
                Adviser        TEXT NOT NULL DEFAULT '',
                ContactEmail   TEXT NOT NULL DEFAULT '',
                ContactNumber  TEXT NOT NULL DEFAULT ''
            );

            CREATE TABLE IF NOT EXISTS Venue (
                VenueId     INTEGER PRIMARY KEY AUTOINCREMENT,
                Name        TEXT NOT NULL COLLATE NOCASE UNIQUE,
                Location    TEXT NOT NULL DEFAULT '',
                Capacity    INTEGER NOT NULL CHECK (Capacity > 0),
                IsAvailable INTEGER NOT NULL DEFAULT 1 CHECK (IsAvailable IN (0, 1))
            );

            CREATE TABLE IF NOT EXISTS EventBooking (
                BookingId         INTEGER PRIMARY KEY AUTOINCREMENT,
                OrganizationId    INTEGER NOT NULL,
                VenueId           INTEGER NOT NULL,
                EventTitle        TEXT NOT NULL,
                EventDate         TEXT NOT NULL,
                StartTime         TEXT NOT NULL,
                EndTime           TEXT NOT NULL,
                ExpectedAttendees INTEGER NOT NULL CHECK (ExpectedAttendees > 0),
                Status            TEXT NOT NULL DEFAULT 'Pending'
                                  CHECK (Status IN ('Pending', 'Approved', 'Rejected', 'Cancelled')),
                FOREIGN KEY (OrganizationId) REFERENCES Organization(OrganizationId) ON DELETE RESTRICT,
                FOREIGN KEY (VenueId) REFERENCES Venue(VenueId) ON DELETE RESTRICT,
                CHECK (EndTime > StartTime)
            );

            CREATE TABLE IF NOT EXISTS EquipmentRequest (
                RequestId     INTEGER PRIMARY KEY AUTOINCREMENT,
                BookingId     INTEGER NOT NULL,
                EquipmentName TEXT NOT NULL,
                Quantity      INTEGER NOT NULL CHECK (Quantity > 0),
                Status        TEXT NOT NULL DEFAULT 'Pending'
                              CHECK (Status IN ('Pending', 'Approved', 'Rejected')),
                FOREIGN KEY (BookingId) REFERENCES EventBooking(BookingId) ON DELETE RESTRICT
            );

            CREATE INDEX IF NOT EXISTS IX_EventBooking_Venue_Date
                ON EventBooking (VenueId, EventDate);

            CREATE INDEX IF NOT EXISTS IX_EventBooking_Organization
                ON EventBooking (OrganizationId);

            CREATE INDEX IF NOT EXISTS IX_EquipmentRequest_Booking
                ON EquipmentRequest (BookingId);
            """;

        using var command = connection.CreateCommand();
        command.CommandText = schemaSql;
        command.ExecuteNonQuery();
    }

    private static void SeedSampleData(SqliteConnection connection)
    {
        using (var countCommand = connection.CreateCommand())
        {
            countCommand.CommandText = "SELECT COUNT(*) FROM Organization;";
            var existingOrganizations = Convert.ToInt64(countCommand.ExecuteScalar());
            if (existingOrganizations > 0)
            {
                return; // The database already has data; never duplicate the demo rows.
            }
        }

        using var transaction = connection.BeginTransaction();

        var organizationIds = InsertOrganizations(connection, transaction);
        var venueIds = InsertVenues(connection, transaction);
        var bookingIds = InsertBookings(connection, transaction, organizationIds, venueIds);
        InsertEquipmentRequests(connection, transaction, bookingIds);

        transaction.Commit();
    }

    private static List<long> InsertOrganizations(SqliteConnection connection, SqliteTransaction transaction)
    {
        var ids = new List<long>();
        var samples = new[]
        {
            ("Computer Science Society", "Dr. Maya Santos", "cs.society@campus.edu", "0917-100-2001"),
            ("Student Arts Council", "Prof. Elena Cruz", "arts.council@campus.edu", "0917-100-2002"),
            ("Robotics Club", "Engr. Noah Reyes", "robotics@campus.edu", "0917-100-2003")
        };

        foreach (var (name, adviser, email, number) in samples)
        {
            using var command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText = """
                INSERT INTO Organization (Name, Adviser, ContactEmail, ContactNumber)
                VALUES ($name, $adviser, $email, $number);
                SELECT last_insert_rowid();
                """;
            command.Parameters.AddWithValue("$name", name);
            command.Parameters.AddWithValue("$adviser", adviser);
            command.Parameters.AddWithValue("$email", email);
            command.Parameters.AddWithValue("$number", number);

            ids.Add(Convert.ToInt64(command.ExecuteScalar()));
        }

        return ids;
    }

    private static List<long> InsertVenues(SqliteConnection connection, SqliteTransaction transaction)
    {
        var ids = new List<long>();
        var samples = new[]
        {
            ("Grand Auditorium", "Main Building", 500, true),
            ("Engineering Lab 2", "Engineering Building", 60, true),
            ("Student Lounge", "Student Center", 120, true)
        };

        foreach (var (name, location, capacity, isAvailable) in samples)
        {
            using var command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText = """
                INSERT INTO Venue (Name, Location, Capacity, IsAvailable)
                VALUES ($name, $location, $capacity, $isAvailable);
                SELECT last_insert_rowid();
                """;
            command.Parameters.AddWithValue("$name", name);
            command.Parameters.AddWithValue("$location", location);
            command.Parameters.AddWithValue("$capacity", capacity);
            command.Parameters.AddWithValue("$isAvailable", isAvailable ? 1 : 0);

            ids.Add(Convert.ToInt64(command.ExecuteScalar()));
        }

        return ids;
    }

    private static List<long> InsertBookings(
        SqliteConnection connection,
        SqliteTransaction transaction,
        IReadOnlyList<long> organizationIds,
        IReadOnlyList<long> venueIds)
    {
        var ids = new List<long>();
        var nextWeek = DateTime.Today.AddDays(7).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        var twoWeeksLater = DateTime.Today.AddDays(14).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

        var samples = new[]
        {
            (organizationIds[0], venueIds[0], "Intro to C# Workshop", nextWeek, "09:00", "12:00", 180, "Approved"),
            (organizationIds[1], venueIds[2], "Art Exhibit Opening", twoWeeksLater, "13:00", "17:00", 100, "Pending"),
            (organizationIds[2], venueIds[1], "Robot Build Night", nextWeek, "18:00", "21:00", 45, "Pending")
        };

        foreach (var (organizationId, venueId, title, date, start, end, attendees, status) in samples)
        {
            using var command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText = """
                INSERT INTO EventBooking
                    (OrganizationId, VenueId, EventTitle, EventDate, StartTime, EndTime, ExpectedAttendees, Status)
                VALUES
                    ($organizationId, $venueId, $title, $date, $start, $end, $attendees, $status);
                SELECT last_insert_rowid();
                """;
            command.Parameters.AddWithValue("$organizationId", organizationId);
            command.Parameters.AddWithValue("$venueId", venueId);
            command.Parameters.AddWithValue("$title", title);
            command.Parameters.AddWithValue("$date", date);
            command.Parameters.AddWithValue("$start", start);
            command.Parameters.AddWithValue("$end", end);
            command.Parameters.AddWithValue("$attendees", attendees);
            command.Parameters.AddWithValue("$status", status);

            ids.Add(Convert.ToInt64(command.ExecuteScalar()));
        }

        return ids;
    }

    private static void InsertEquipmentRequests(
        SqliteConnection connection,
        SqliteTransaction transaction,
        IReadOnlyList<long> bookingIds)
    {
        var samples = new[]
        {
            (bookingIds[0], "Projector", 1, "Approved"),
            (bookingIds[0], "Microphone", 2, "Pending"),
            (bookingIds[2], "Extension Cord", 4, "Pending")
        };

        foreach (var (bookingId, equipment, quantity, status) in samples)
        {
            using var command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText = """
                INSERT INTO EquipmentRequest (BookingId, EquipmentName, Quantity, Status)
                VALUES ($bookingId, $equipment, $quantity, $status);
                """;
            command.Parameters.AddWithValue("$bookingId", bookingId);
            command.Parameters.AddWithValue("$equipment", equipment);
            command.Parameters.AddWithValue("$quantity", quantity);
            command.Parameters.AddWithValue("$status", status);
            command.ExecuteNonQuery();
        }
    }
}

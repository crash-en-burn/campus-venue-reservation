using CampusVenueReservation.Models;
using Microsoft.Data.Sqlite;

namespace CampusVenueReservation.Data;

public sealed class EventBookingRepository
{
    private const string SelectBookings = """
        SELECT b.BookingId,
               b.OrganizationId,
               o.Name AS OrganizationName,
               b.VenueId,
               v.Name AS VenueName,
               b.EventTitle,
               b.EventDate,
               b.StartTime,
               b.EndTime,
               b.ExpectedAttendees,
               b.Status
        FROM EventBooking b
        INNER JOIN Organization o ON o.OrganizationId = b.OrganizationId
        INNER JOIN Venue v ON v.VenueId = b.VenueId
        """;

    public IReadOnlyList<EventBooking> GetAll(string? search = null)
    {
        var bookings = new List<EventBooking>();
        var term = search?.Trim() ?? string.Empty;

        using var connection = DatabaseHelper.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = $"""
            {SelectBookings}
            WHERE $search = ''
               OR b.EventTitle LIKE $pattern
               OR o.Name LIKE $pattern
               OR v.Name LIKE $pattern
               OR b.EventDate LIKE $pattern
               OR b.Status LIKE $pattern
            ORDER BY b.EventDate, b.StartTime;
            """;
        command.Parameters.AddWithValue("$search", term);
        command.Parameters.AddWithValue("$pattern", $"%{term}%");

        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            bookings.Add(MapBooking(reader));
        }

        return bookings;
    }

    public EventBooking? GetById(int bookingId)
    {
        using var connection = DatabaseHelper.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = $"{SelectBookings} WHERE b.BookingId = $bookingId;";
        command.Parameters.AddWithValue("$bookingId", bookingId);

        using var reader = command.ExecuteReader();
        return reader.Read() ? MapBooking(reader) : null;
    }

    public int Add(EventBooking booking)
    {
        using var connection = DatabaseHelper.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO EventBooking
                (OrganizationId, VenueId, EventTitle, EventDate, StartTime, EndTime, ExpectedAttendees, Status)
            VALUES
                ($organizationId, $venueId, $eventTitle, $eventDate, $startTime, $endTime, $expectedAttendees, $status);
            SELECT last_insert_rowid();
            """;
        AddEditableParameters(command, booking);

        return Convert.ToInt32(command.ExecuteScalar());
    }

    public bool Update(int bookingId, EventBooking booking)
    {
        using var connection = DatabaseHelper.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            UPDATE EventBooking
            SET OrganizationId = $organizationId,
                VenueId = $venueId,
                EventTitle = $eventTitle,
                EventDate = $eventDate,
                StartTime = $startTime,
                EndTime = $endTime,
                ExpectedAttendees = $expectedAttendees,
                Status = $status
            WHERE BookingId = $bookingId;
            """;
        command.Parameters.AddWithValue("$bookingId", bookingId);
        AddEditableParameters(command, booking);

        return command.ExecuteNonQuery() > 0;
    }

    public bool Delete(int bookingId)
    {
        using var connection = DatabaseHelper.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM EventBooking WHERE BookingId = $bookingId;";
        command.Parameters.AddWithValue("$bookingId", bookingId);

        return command.ExecuteNonQuery() > 0;
    }

    public bool HasOverlappingBooking(
        int venueId,
        string eventDate,
        string startTime,
        string endTime,
        int? excludingBookingId = null)
    {
        using var connection = DatabaseHelper.GetConnection();
        using var command = connection.CreateCommand();

        // Two time ranges overlap when one starts before the other ends and vice versa.
        // Comparing HH:mm text works because the service stores zero-padded 24-hour times.
        command.CommandText = $"""
            SELECT EXISTS(
                SELECT 1
                FROM EventBooking
                WHERE VenueId = $venueId
                  AND EventDate = $eventDate
                  AND Status IN ('Pending', 'Approved')
                  AND StartTime < $endTime
                  AND EndTime > $startTime
                  {(excludingBookingId.HasValue ? "AND BookingId <> $bookingId" : string.Empty)}
            );
            """;
        command.Parameters.AddWithValue("$venueId", venueId);
        command.Parameters.AddWithValue("$eventDate", eventDate);
        command.Parameters.AddWithValue("$startTime", startTime);
        command.Parameters.AddWithValue("$endTime", endTime);

        if (excludingBookingId.HasValue)
        {
            command.Parameters.AddWithValue("$bookingId", excludingBookingId.Value);
        }

        return Convert.ToInt32(command.ExecuteScalar()) == 1;
    }

    public bool HasEquipmentRequests(int bookingId)
    {
        using var connection = DatabaseHelper.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT EXISTS(
                SELECT 1 FROM EquipmentRequest WHERE BookingId = $bookingId
            );
            """;
        command.Parameters.AddWithValue("$bookingId", bookingId);

        return Convert.ToInt32(command.ExecuteScalar()) == 1;
    }

    private static void AddEditableParameters(SqliteCommand command, EventBooking booking)
    {
        command.Parameters.AddWithValue("$organizationId", booking.OrganizationId);
        command.Parameters.AddWithValue("$venueId", booking.VenueId);
        command.Parameters.AddWithValue("$eventTitle", booking.EventTitle);
        command.Parameters.AddWithValue("$eventDate", booking.EventDate);
        command.Parameters.AddWithValue("$startTime", booking.StartTime);
        command.Parameters.AddWithValue("$endTime", booking.EndTime);
        command.Parameters.AddWithValue("$expectedAttendees", booking.ExpectedAttendees);
        command.Parameters.AddWithValue("$status", booking.Status);
    }

    private static EventBooking MapBooking(SqliteDataReader reader)
    {
        return new EventBooking
        {
            BookingId = reader.GetInt32(0),
            OrganizationId = reader.GetInt32(1),
            OrganizationName = reader.GetString(2),
            VenueId = reader.GetInt32(3),
            VenueName = reader.GetString(4),
            EventTitle = reader.GetString(5),
            EventDate = reader.GetString(6),
            StartTime = reader.GetString(7),
            EndTime = reader.GetString(8),
            ExpectedAttendees = reader.GetInt32(9),
            Status = reader.GetString(10)
        };
    }
}

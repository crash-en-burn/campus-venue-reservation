using CampusVenueReservation.Models;
using Microsoft.Data.Sqlite;

namespace CampusVenueReservation.Data;

public sealed class VenueRepository
{
    public IReadOnlyList<Venue> GetAll(string? search = null)
    {
        var venues = new List<Venue>();
        var term = search?.Trim() ?? string.Empty;

        using var connection = DatabaseHelper.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT VenueId, Name, Location, Capacity, IsAvailable
            FROM Venue
            WHERE $search = ''
               OR Name LIKE $pattern
               OR Location LIKE $pattern
            ORDER BY Name COLLATE NOCASE;
            """;
        command.Parameters.AddWithValue("$search", term);
        command.Parameters.AddWithValue("$pattern", $"%{term}%");

        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            venues.Add(MapVenue(reader));
        }

        return venues;
    }

    public Venue? GetById(int venueId)
    {
        using var connection = DatabaseHelper.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT VenueId, Name, Location, Capacity, IsAvailable
            FROM Venue
            WHERE VenueId = $venueId;
            """;
        command.Parameters.AddWithValue("$venueId", venueId);

        using var reader = command.ExecuteReader();
        return reader.Read() ? MapVenue(reader) : null;
    }

    public int Add(Venue venue)
    {
        using var connection = DatabaseHelper.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO Venue (Name, Location, Capacity, IsAvailable)
            VALUES ($name, $location, $capacity, $isAvailable);
            SELECT last_insert_rowid();
            """;
        command.Parameters.AddWithValue("$name", venue.Name);
        command.Parameters.AddWithValue("$location", venue.Location);
        command.Parameters.AddWithValue("$capacity", venue.Capacity);
        command.Parameters.AddWithValue("$isAvailable", venue.IsAvailable);

        return Convert.ToInt32(command.ExecuteScalar());
    }

    public bool Update(int venueId, Venue venue)
    {
        using var connection = DatabaseHelper.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            UPDATE Venue
            SET Name = $name,
                Location = $location,
                Capacity = $capacity,
                IsAvailable = $isAvailable
            WHERE VenueId = $venueId;
            """;
        command.Parameters.AddWithValue("$venueId", venueId);
        command.Parameters.AddWithValue("$name", venue.Name);
        command.Parameters.AddWithValue("$location", venue.Location);
        command.Parameters.AddWithValue("$capacity", venue.Capacity);
        command.Parameters.AddWithValue("$isAvailable", venue.IsAvailable);

        return command.ExecuteNonQuery() > 0;
    }

    public bool Delete(int venueId)
    {
        using var connection = DatabaseHelper.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM Venue WHERE VenueId = $venueId;";
        command.Parameters.AddWithValue("$venueId", venueId);

        return command.ExecuteNonQuery() > 0;
    }

    public bool NameExists(string name, int? excludingVenueId = null)
    {
        using var connection = DatabaseHelper.GetConnection();
        using var command = connection.CreateCommand();

        if (excludingVenueId.HasValue)
        {
            command.CommandText = """
                SELECT 1 FROM Venue
                WHERE Name = $name COLLATE NOCASE
                  AND VenueId <> $venueId
                LIMIT 1;
                """;
            command.Parameters.AddWithValue("$venueId", excludingVenueId.Value);
        }
        else
        {
            command.CommandText = """
                SELECT 1 FROM Venue
                WHERE Name = $name COLLATE NOCASE
                LIMIT 1;
                """;
        }

        command.Parameters.AddWithValue("$name", name);
        return command.ExecuteScalar() is not null;
    }

    public bool HasEventBookings(int venueId)
    {
        using var connection = DatabaseHelper.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT EXISTS(
                SELECT 1 FROM EventBooking WHERE VenueId = $venueId
            );
            """;
        command.Parameters.AddWithValue("$venueId", venueId);

        return Convert.ToInt32(command.ExecuteScalar()) == 1;
    }

    private static Venue MapVenue(SqliteDataReader reader)
    {
        return new Venue
        {
            VenueId = reader.GetInt32(0),
            Name = reader.GetString(1),
            Location = reader.GetString(2),
            Capacity = reader.GetInt32(3),
            IsAvailable = reader.GetInt32(4) == 1
        };
    }
}

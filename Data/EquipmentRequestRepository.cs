using CampusVenueReservation.Models;
using Microsoft.Data.Sqlite;

namespace CampusVenueReservation.Data;

public sealed class EquipmentRequestRepository
{
    private const string SelectRequests = """
        SELECT er.RequestId,
               er.BookingId,
               b.EventTitle,
               v.Name AS VenueName,
               b.EventDate,
               er.EquipmentName,
               er.Quantity,
               er.Status
        FROM EquipmentRequest er
        INNER JOIN EventBooking b ON b.BookingId = er.BookingId
        INNER JOIN Venue v ON v.VenueId = b.VenueId
        """;

    public IReadOnlyList<EquipmentRequest> GetAll(string? search = null)
    {
        var requests = new List<EquipmentRequest>();
        var term = search?.Trim() ?? string.Empty;

        using var connection = DatabaseHelper.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = $"""
            {SelectRequests}
            WHERE $search = ''
               OR er.EquipmentName LIKE $pattern
               OR er.Status LIKE $pattern
               OR b.EventTitle LIKE $pattern
               OR v.Name LIKE $pattern
               OR b.EventDate LIKE $pattern
            ORDER BY b.EventDate, b.EventTitle, er.EquipmentName;
            """;
        command.Parameters.AddWithValue("$search", term);
        command.Parameters.AddWithValue("$pattern", $"%{term}%");

        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            requests.Add(MapRequest(reader));
        }

        return requests;
    }

    public EquipmentRequest? GetById(int requestId)
    {
        using var connection = DatabaseHelper.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = $"{SelectRequests} WHERE er.RequestId = $requestId;";
        command.Parameters.AddWithValue("$requestId", requestId);

        using var reader = command.ExecuteReader();
        return reader.Read() ? MapRequest(reader) : null;
    }

    public int Add(EquipmentRequest request)
    {
        using var connection = DatabaseHelper.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO EquipmentRequest (BookingId, EquipmentName, Quantity, Status)
            VALUES ($bookingId, $equipmentName, $quantity, $status);
            SELECT last_insert_rowid();
            """;
        AddEditableParameters(command, request);

        return Convert.ToInt32(command.ExecuteScalar());
    }

    public bool Update(int requestId, EquipmentRequest request)
    {
        using var connection = DatabaseHelper.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            UPDATE EquipmentRequest
            SET BookingId = $bookingId,
                EquipmentName = $equipmentName,
                Quantity = $quantity,
                Status = $status
            WHERE RequestId = $requestId;
            """;
        command.Parameters.AddWithValue("$requestId", requestId);
        AddEditableParameters(command, request);

        return command.ExecuteNonQuery() > 0;
    }

    public bool Delete(int requestId)
    {
        using var connection = DatabaseHelper.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM EquipmentRequest WHERE RequestId = $requestId;";
        command.Parameters.AddWithValue("$requestId", requestId);

        return command.ExecuteNonQuery() > 0;
    }

    private static void AddEditableParameters(SqliteCommand command, EquipmentRequest request)
    {
        command.Parameters.AddWithValue("$bookingId", request.BookingId);
        command.Parameters.AddWithValue("$equipmentName", request.EquipmentName);
        command.Parameters.AddWithValue("$quantity", request.Quantity);
        command.Parameters.AddWithValue("$status", request.Status);
    }

    private static EquipmentRequest MapRequest(SqliteDataReader reader)
    {
        return new EquipmentRequest
        {
            RequestId = reader.GetInt32(0),
            BookingId = reader.GetInt32(1),
            EventTitle = reader.GetString(2),
            VenueName = reader.GetString(3),
            EventDate = reader.GetString(4),
            EquipmentName = reader.GetString(5),
            Quantity = reader.GetInt32(6),
            Status = reader.GetString(7)
        };
    }
}

using CampusVenueReservation.Models;
using Microsoft.Data.Sqlite;

namespace CampusVenueReservation.Data;

public sealed class OrganizationRepository
{
    public IReadOnlyList<Organization> GetAll(string? search = null)
    {
        var organizations = new List<Organization>();
        var term = search?.Trim() ?? string.Empty;

        using var connection = DatabaseHelper.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT OrganizationId, Name, Adviser, ContactEmail, ContactNumber
            FROM Organization
            WHERE $search = ''
               OR Name LIKE $pattern
               OR Adviser LIKE $pattern
               OR ContactEmail LIKE $pattern
               OR ContactNumber LIKE $pattern
            ORDER BY Name COLLATE NOCASE;
            """;
        command.Parameters.AddWithValue("$search", term);
        command.Parameters.AddWithValue("$pattern", $"%{term}%");

        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            organizations.Add(MapOrganization(reader));
        }

        return organizations;
    }

    public Organization? GetById(int organizationId)
    {
        using var connection = DatabaseHelper.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT OrganizationId, Name, Adviser, ContactEmail, ContactNumber
            FROM Organization
            WHERE OrganizationId = $organizationId;
            """;
        command.Parameters.AddWithValue("$organizationId", organizationId);

        using var reader = command.ExecuteReader();
        return reader.Read() ? MapOrganization(reader) : null;
    }

    public int Add(Organization organization)
    {
        using var connection = DatabaseHelper.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO Organization (Name, Adviser, ContactEmail, ContactNumber)
            VALUES ($name, $adviser, $contactEmail, $contactNumber);
            SELECT last_insert_rowid();
            """;
        command.Parameters.AddWithValue("$name", organization.Name);
        command.Parameters.AddWithValue("$adviser", organization.Adviser);
        command.Parameters.AddWithValue("$contactEmail", organization.ContactEmail);
        command.Parameters.AddWithValue("$contactNumber", organization.ContactNumber);

        return Convert.ToInt32(command.ExecuteScalar());
    }

    public bool Update(int organizationId, Organization organization)
    {
        using var connection = DatabaseHelper.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            UPDATE Organization
            SET Name = $name,
                Adviser = $adviser,
                ContactEmail = $contactEmail,
                ContactNumber = $contactNumber
            WHERE OrganizationId = $organizationId;
            """;
        command.Parameters.AddWithValue("$organizationId", organizationId);
        command.Parameters.AddWithValue("$name", organization.Name);
        command.Parameters.AddWithValue("$adviser", organization.Adviser);
        command.Parameters.AddWithValue("$contactEmail", organization.ContactEmail);
        command.Parameters.AddWithValue("$contactNumber", organization.ContactNumber);

        return command.ExecuteNonQuery() > 0;
    }

    public bool Delete(int organizationId)
    {
        using var connection = DatabaseHelper.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM Organization WHERE OrganizationId = $organizationId;";
        command.Parameters.AddWithValue("$organizationId", organizationId);

        return command.ExecuteNonQuery() > 0;
    }

    public bool NameExists(string name, int? excludingOrganizationId = null)
    {
        using var connection = DatabaseHelper.GetConnection();
        using var command = connection.CreateCommand();

        if (excludingOrganizationId.HasValue)
        {
            command.CommandText = """
                SELECT 1 FROM Organization
                WHERE Name = $name COLLATE NOCASE
                  AND OrganizationId <> $organizationId
                LIMIT 1;
                """;
            command.Parameters.AddWithValue("$organizationId", excludingOrganizationId.Value);
        }
        else
        {
            command.CommandText = """
                SELECT 1 FROM Organization
                WHERE Name = $name COLLATE NOCASE
                LIMIT 1;
                """;
        }

        command.Parameters.AddWithValue("$name", name);
        return command.ExecuteScalar() is not null;
    }

    public bool HasEventBookings(int organizationId)
    {
        using var connection = DatabaseHelper.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT EXISTS(
                SELECT 1 FROM EventBooking WHERE OrganizationId = $organizationId
            );
            """;
        command.Parameters.AddWithValue("$organizationId", organizationId);

        return Convert.ToInt32(command.ExecuteScalar()) == 1;
    }

    private static Organization MapOrganization(SqliteDataReader reader)
    {
        return new Organization
        {
            OrganizationId = reader.GetInt32(0),
            Name = reader.GetString(1),
            Adviser = reader.GetString(2),
            ContactEmail = reader.GetString(3),
            ContactNumber = reader.GetString(4)
        };
    }
}

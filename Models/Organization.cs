namespace CampusVenueReservation.Models;

public sealed class Organization
{
    public int OrganizationId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Adviser { get; set; } = string.Empty;
    public string ContactEmail { get; set; } = string.Empty;
    public string ContactNumber { get; set; } = string.Empty;
}

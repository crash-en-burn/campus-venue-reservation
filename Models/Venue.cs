namespace CampusVenueReservation.Models;

public sealed class Venue
{
    public int VenueId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public bool IsAvailable { get; set; } = true;
}

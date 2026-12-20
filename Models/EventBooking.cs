namespace CampusVenueReservation.Models;

public sealed class EventBooking
{
    public int BookingId { get; set; }
    public int OrganizationId { get; set; }
    public int VenueId { get; set; }
    public string EventTitle { get; set; } = string.Empty;
    public string EventDate { get; set; } = string.Empty;
    public string StartTime { get; set; } = string.Empty;
    public string EndTime { get; set; } = string.Empty;
    public int ExpectedAttendees { get; set; }
    public string Status { get; set; } = "Pending";

    // Read-only display fields filled by the repository's JOIN queries.
    public string OrganizationName { get; set; } = string.Empty;
    public string VenueName { get; set; } = string.Empty;
}

namespace CampusVenueReservation.Models;

public sealed class EquipmentRequest
{
    public int RequestId { get; set; }
    public int BookingId { get; set; }
    public string EquipmentName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public string Status { get; set; } = "Pending";

    // Read-only display fields filled by the repository's JOIN query.
    public string EventTitle { get; set; } = string.Empty;
    public string VenueName { get; set; } = string.Empty;
    public string EventDate { get; set; } = string.Empty;
}

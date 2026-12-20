using System.Globalization;
using CampusVenueReservation.Data;
using CampusVenueReservation.Models;

namespace CampusVenueReservation.Services;

public sealed class BookingService
{
    private const int MaxTitleLength = 150;

    private static readonly string[] AllowedStatuses =
    {
        "Pending", "Approved", "Rejected", "Cancelled"
    };

    private readonly EventBookingRepository _bookingRepository;
    private readonly OrganizationRepository _organizationRepository;
    private readonly VenueRepository _venueRepository;

    public BookingService(
        EventBookingRepository bookingRepository,
        OrganizationRepository organizationRepository,
        VenueRepository venueRepository)
    {
        _bookingRepository = bookingRepository;
        _organizationRepository = organizationRepository;
        _venueRepository = venueRepository;
    }

    public IReadOnlyList<EventBooking> GetAll(string? search = null) => _bookingRepository.GetAll(search);

    public EventBooking GetById(int bookingId)
    {
        return _bookingRepository.GetById(bookingId)
            ?? throw new NotFoundException("Booking not found.");
    }

    public EventBooking Create(EventBooking booking)
    {
        Normalize(booking);
        Validate(booking);
        EnsureNoOverlap(booking);

        var newId = _bookingRepository.Add(booking);
        return GetById(newId);
    }

    public void Update(int bookingId, EventBooking booking)
    {
        _ = GetById(bookingId);

        Normalize(booking);
        Validate(booking);
        EnsureNoOverlap(booking, bookingId);

        if (!_bookingRepository.Update(bookingId, booking))
        {
            throw new NotFoundException("Booking not found.");
        }
    }

    public void Delete(int bookingId)
    {
        _ = GetById(bookingId);

        if (_bookingRepository.HasEquipmentRequests(bookingId))
        {
            throw new ConflictException(
                "This booking still has equipment requests. Delete those requests first.");
        }

        if (!_bookingRepository.Delete(bookingId))
        {
            throw new NotFoundException("Booking not found.");
        }
    }

    private void EnsureNoOverlap(EventBooking booking, int? excludingBookingId = null)
    {
        // Rejected and cancelled bookings do not reserve the venue, so only
        // active statuses participate in the overlap check.
        if (booking.Status is not ("Pending" or "Approved"))
        {
            return;
        }

        if (_bookingRepository.HasOverlappingBooking(
                booking.VenueId,
                booking.EventDate,
                booking.StartTime,
                booking.EndTime,
                excludingBookingId))
        {
            throw new ValidationException(
                "This venue already has a Pending or Approved booking that overlaps with the selected date and time.");
        }
    }

    private static void Normalize(EventBooking booking)
    {
        booking.EventTitle = (booking.EventTitle ?? string.Empty).Trim();
        booking.EventDate = (booking.EventDate ?? string.Empty).Trim();
        booking.StartTime = (booking.StartTime ?? string.Empty).Trim();
        booking.EndTime = (booking.EndTime ?? string.Empty).Trim();
        booking.Status = string.IsNullOrWhiteSpace(booking.Status) ? "Pending" : booking.Status.Trim();
    }

    private void Validate(EventBooking booking)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(booking.EventTitle))
        {
            errors.Add("Event title is required.");
        }
        else if (booking.EventTitle.Length > MaxTitleLength)
        {
            errors.Add($"Event title must be {MaxTitleLength} characters or fewer.");
        }

        if (booking.OrganizationId <= 0)
        {
            errors.Add("Organization is required.");
        }
        else if (_organizationRepository.GetById(booking.OrganizationId) is null)
        {
            errors.Add("The selected organization no longer exists.");
        }

        Venue? venue = null;
        if (booking.VenueId <= 0)
        {
            errors.Add("Venue is required.");
        }
        else
        {
            venue = _venueRepository.GetById(booking.VenueId);
            if (venue is null)
            {
                errors.Add("The selected venue no longer exists.");
            }
        }

        DateTime? eventDate = null;
        if (string.IsNullOrWhiteSpace(booking.EventDate))
        {
            errors.Add("Event date is required.");
        }
        else if (!DateTime.TryParseExact(
                     booking.EventDate,
                     "yyyy-MM-dd",
                     CultureInfo.InvariantCulture,
                     DateTimeStyles.None,
                     out var parsedDate))
        {
            errors.Add("Event date must be a valid date.");
        }
        else if (parsedDate.Date < DateTime.Today)
        {
            errors.Add("Event date cannot be in the past.");
        }
        else
        {
            eventDate = parsedDate.Date;
        }

        TimeSpan? startTime = null;
        if (string.IsNullOrWhiteSpace(booking.StartTime))
        {
            errors.Add("Start time is required.");
        }
        else if (!TryParseTime(booking.StartTime, out var parsedStart))
        {
            errors.Add("Start time must be a valid time.");
        }
        else
        {
            startTime = parsedStart;
        }

        TimeSpan? endTime = null;
        if (string.IsNullOrWhiteSpace(booking.EndTime))
        {
            errors.Add("End time is required.");
        }
        else if (!TryParseTime(booking.EndTime, out var parsedEnd))
        {
            errors.Add("End time must be a valid time.");
        }
        else
        {
            endTime = parsedEnd;
        }

        if (startTime.HasValue && endTime.HasValue && endTime.Value <= startTime.Value)
        {
            errors.Add("End time must be after start time.");
        }

        if (booking.ExpectedAttendees <= 0)
        {
            errors.Add("Expected attendees must be a positive whole number.");
        }
        else if (venue is not null && booking.ExpectedAttendees > venue.Capacity)
        {
            errors.Add($"Expected attendees cannot exceed the venue capacity of {venue.Capacity}.");
        }

        var matchedStatus = AllowedStatuses.FirstOrDefault(
            status => status.Equals(booking.Status, StringComparison.OrdinalIgnoreCase));

        if (matchedStatus is null)
        {
            errors.Add("Status must be Pending, Approved, Rejected, or Cancelled.");
        }
        else
        {
            booking.Status = matchedStatus;
        }

        if (errors.Count > 0)
        {
            throw new ValidationException(string.Join(" ", errors));
        }

        // Store canonical text so SQLite comparisons and overlap checks are reliable.
        booking.EventDate = eventDate!.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        booking.StartTime = startTime!.Value.ToString(@"hh\:mm", CultureInfo.InvariantCulture);
        booking.EndTime = endTime!.Value.ToString(@"hh\:mm", CultureInfo.InvariantCulture);
    }

    private static bool TryParseTime(string value, out TimeSpan time)
    {
        return TimeSpan.TryParse(value, CultureInfo.InvariantCulture, out time)
            && time >= TimeSpan.Zero
            && time < TimeSpan.FromDays(1);
    }
}

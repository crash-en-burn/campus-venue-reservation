using CampusVenueReservation.Data;
using CampusVenueReservation.Models;

namespace CampusVenueReservation.Services;

public sealed class VenueService
{
    private const int MaxNameLength = 100;
    private const int MaxLocationLength = 150;

    private readonly VenueRepository _repository;

    public VenueService(VenueRepository repository)
    {
        _repository = repository;
    }

    public IReadOnlyList<Venue> GetAll(string? search = null) => _repository.GetAll(search);

    public Venue GetById(int venueId)
    {
        return _repository.GetById(venueId)
            ?? throw new NotFoundException("Venue not found.");
    }

    public Venue Create(Venue venue)
    {
        Normalize(venue);
        Validate(venue);
        EnsureUniqueName(venue.Name);

        var newId = _repository.Add(venue);
        return GetById(newId);
    }

    public void Update(int venueId, Venue venue)
    {
        _ = GetById(venueId);

        Normalize(venue);
        Validate(venue);
        EnsureUniqueName(venue.Name, venueId);

        if (!_repository.Update(venueId, venue))
        {
            throw new NotFoundException("Venue not found.");
        }
    }

    public void Delete(int venueId)
    {
        _ = GetById(venueId);

        if (_repository.HasEventBookings(venueId))
        {
            throw new ConflictException(
                "This venue still has event bookings. Delete or reassign those bookings first.");
        }

        if (!_repository.Delete(venueId))
        {
            throw new NotFoundException("Venue not found.");
        }
    }

    private void EnsureUniqueName(string name, int? excludingVenueId = null)
    {
        if (_repository.NameExists(name, excludingVenueId))
        {
            throw new ValidationException("A venue with this name already exists.");
        }
    }

    private static void Normalize(Venue venue)
    {
        venue.Name = (venue.Name ?? string.Empty).Trim();
        venue.Location = (venue.Location ?? string.Empty).Trim();
    }

    private static void Validate(Venue venue)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(venue.Name))
        {
            errors.Add("Venue name is required.");
        }
        else if (venue.Name.Length > MaxNameLength)
        {
            errors.Add($"Venue name must be {MaxNameLength} characters or fewer.");
        }

        if (venue.Location.Length > MaxLocationLength)
        {
            errors.Add($"Location must be {MaxLocationLength} characters or fewer.");
        }

        if (venue.Capacity <= 0)
        {
            errors.Add("Capacity must be a positive whole number.");
        }

        if (errors.Count > 0)
        {
            throw new ValidationException(string.Join(" ", errors));
        }
    }
}

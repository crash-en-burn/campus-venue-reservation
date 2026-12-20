using CampusVenueReservation.Data;
using CampusVenueReservation.Models;

namespace CampusVenueReservation.Services;

public sealed class EquipmentRequestService
{
    private const int MaxEquipmentNameLength = 100;

    private static readonly string[] AllowedStatuses =
    {
        "Pending", "Approved", "Rejected"
    };

    private readonly EquipmentRequestRepository _requestRepository;
    private readonly EventBookingRepository _bookingRepository;

    public EquipmentRequestService(
        EquipmentRequestRepository requestRepository,
        EventBookingRepository bookingRepository)
    {
        _requestRepository = requestRepository;
        _bookingRepository = bookingRepository;
    }

    public IReadOnlyList<EquipmentRequest> GetAll(string? search = null) => _requestRepository.GetAll(search);

    public EquipmentRequest GetById(int requestId)
    {
        return _requestRepository.GetById(requestId)
            ?? throw new NotFoundException("Equipment request not found.");
    }

    public EquipmentRequest Create(EquipmentRequest request)
    {
        Normalize(request);
        Validate(request);

        var newId = _requestRepository.Add(request);
        return GetById(newId);
    }

    public void Update(int requestId, EquipmentRequest request)
    {
        _ = GetById(requestId);

        Normalize(request);
        Validate(request);

        if (!_requestRepository.Update(requestId, request))
        {
            throw new NotFoundException("Equipment request not found.");
        }
    }

    public void Delete(int requestId)
    {
        _ = GetById(requestId);

        if (!_requestRepository.Delete(requestId))
        {
            throw new NotFoundException("Equipment request not found.");
        }
    }

    private static void Normalize(EquipmentRequest request)
    {
        request.EquipmentName = (request.EquipmentName ?? string.Empty).Trim();
        request.Status = string.IsNullOrWhiteSpace(request.Status) ? "Pending" : request.Status.Trim();
    }

    private void Validate(EquipmentRequest request)
    {
        var errors = new List<string>();

        if (request.BookingId <= 0)
        {
            errors.Add("Booking is required.");
        }
        else if (_bookingRepository.GetById(request.BookingId) is null)
        {
            errors.Add("The selected booking no longer exists.");
        }

        if (string.IsNullOrWhiteSpace(request.EquipmentName))
        {
            errors.Add("Equipment name is required.");
        }
        else if (request.EquipmentName.Length > MaxEquipmentNameLength)
        {
            errors.Add($"Equipment name must be {MaxEquipmentNameLength} characters or fewer.");
        }

        if (request.Quantity <= 0)
        {
            errors.Add("Quantity must be a positive whole number.");
        }

        var matchedStatus = AllowedStatuses.FirstOrDefault(
            status => status.Equals(request.Status, StringComparison.OrdinalIgnoreCase));

        if (matchedStatus is null)
        {
            errors.Add("Status must be Pending, Approved, or Rejected.");
        }
        else
        {
            request.Status = matchedStatus;
        }

        if (errors.Count > 0)
        {
            throw new ValidationException(string.Join(" ", errors));
        }
    }
}

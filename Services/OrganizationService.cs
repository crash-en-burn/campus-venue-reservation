using System.Net.Mail;
using CampusVenueReservation.Data;
using CampusVenueReservation.Models;

namespace CampusVenueReservation.Services;

public sealed class OrganizationService
{
    private const int MaxNameLength = 100;
    private const int MaxAdviserLength = 100;
    private const int MaxEmailLength = 150;
    private const int MaxContactNumberLength = 30;

    private readonly OrganizationRepository _repository;

    public OrganizationService(OrganizationRepository repository)
    {
        _repository = repository;
    }

    public IReadOnlyList<Organization> GetAll(string? search = null) => _repository.GetAll(search);

    public Organization GetById(int organizationId)
    {
        return _repository.GetById(organizationId)
            ?? throw new NotFoundException("Organization not found.");
    }

    public Organization Create(Organization organization)
    {
        Normalize(organization);
        Validate(organization);
        EnsureUniqueName(organization.Name);

        var newId = _repository.Add(organization);
        return GetById(newId);
    }

    public void Update(int organizationId, Organization organization)
    {
        _ = GetById(organizationId);

        Normalize(organization);
        Validate(organization);
        EnsureUniqueName(organization.Name, organizationId);

        if (!_repository.Update(organizationId, organization))
        {
            throw new NotFoundException("Organization not found.");
        }
    }

    public void Delete(int organizationId)
    {
        _ = GetById(organizationId);

        if (_repository.HasEventBookings(organizationId))
        {
            throw new ConflictException(
                "This organization still has event bookings. Delete or reassign those bookings first.");
        }

        if (!_repository.Delete(organizationId))
        {
            throw new NotFoundException("Organization not found.");
        }
    }

    private void EnsureUniqueName(string name, int? excludingOrganizationId = null)
    {
        if (_repository.NameExists(name, excludingOrganizationId))
        {
            throw new ValidationException("An organization with this name already exists.");
        }
    }

    private static void Normalize(Organization organization)
    {
        organization.Name = (organization.Name ?? string.Empty).Trim();
        organization.Adviser = (organization.Adviser ?? string.Empty).Trim();
        organization.ContactEmail = (organization.ContactEmail ?? string.Empty).Trim();
        organization.ContactNumber = (organization.ContactNumber ?? string.Empty).Trim();
    }

    private static void Validate(Organization organization)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(organization.Name))
        {
            errors.Add("Organization name is required.");
        }
        else if (organization.Name.Length > MaxNameLength)
        {
            errors.Add($"Organization name must be {MaxNameLength} characters or fewer.");
        }

        if (organization.Adviser.Length > MaxAdviserLength)
        {
            errors.Add($"Adviser must be {MaxAdviserLength} characters or fewer.");
        }

        if (organization.ContactEmail.Length > MaxEmailLength)
        {
            errors.Add($"Contact email must be {MaxEmailLength} characters or fewer.");
        }
        else if (organization.ContactEmail.Length > 0 &&
                 !MailAddress.TryCreate(organization.ContactEmail, out _))
        {
            errors.Add("Enter a valid contact email address.");
        }

        if (organization.ContactNumber.Length > MaxContactNumberLength)
        {
            errors.Add($"Contact number must be {MaxContactNumberLength} characters or fewer.");
        }

        if (errors.Count > 0)
        {
            throw new ValidationException(string.Join(" ", errors));
        }
    }
}

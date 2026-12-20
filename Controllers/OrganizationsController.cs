using CampusVenueReservation.Models;
using CampusVenueReservation.Services;
using Microsoft.AspNetCore.Mvc;

namespace CampusVenueReservation.Controllers;

[ApiController]
[Route("api/organizations")]
public sealed class OrganizationsController : ApiControllerBase
{
    private readonly OrganizationService _organizationService;
    private readonly ILogger<OrganizationsController> _logger;

    public OrganizationsController(
        OrganizationService organizationService,
        ILogger<OrganizationsController> logger)
    {
        _organizationService = organizationService;
        _logger = logger;
    }

    [HttpGet]
    public IActionResult GetAll([FromQuery] string? search = null)
    {
        try
        {
            return Ok(_organizationService.GetAll(search));
        }
        catch (Exception ex)
        {
            return HandleError(ex, "load organizations", _logger);
        }
    }

    [HttpGet("{organizationId:int}")]
    public IActionResult GetById(int organizationId)
    {
        try
        {
            return Ok(_organizationService.GetById(organizationId));
        }
        catch (Exception ex)
        {
            return HandleError(ex, "load the organization", _logger);
        }
    }

    [HttpPost]
    public IActionResult Create([FromBody] Organization organization)
    {
        try
        {
            var created = _organizationService.Create(organization);
            return CreatedAtAction(nameof(GetById), new { organizationId = created.OrganizationId }, created);
        }
        catch (Exception ex)
        {
            return HandleError(ex, "create the organization", _logger);
        }
    }

    [HttpPut("{organizationId:int}")]
    public IActionResult Update(int organizationId, [FromBody] Organization organization)
    {
        try
        {
            _organizationService.Update(organizationId, organization);
            return NoContent();
        }
        catch (Exception ex)
        {
            return HandleError(ex, "update the organization", _logger);
        }
    }

    [HttpDelete("{organizationId:int}")]
    public IActionResult Delete(int organizationId)
    {
        try
        {
            _organizationService.Delete(organizationId);
            return NoContent();
        }
        catch (Exception ex)
        {
            return HandleError(ex, "delete the organization", _logger);
        }
    }
}

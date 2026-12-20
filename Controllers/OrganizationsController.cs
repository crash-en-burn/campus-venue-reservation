using CampusVenueReservation.Models;
using CampusVenueReservation.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;

namespace CampusVenueReservation.Controllers;

[ApiController]
[Route("api/organizations")]
public sealed class OrganizationsController : ControllerBase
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
    public IActionResult GetAll()
    {
        try
        {
            return Ok(_organizationService.GetAll());
        }
        catch (Exception ex)
        {
            return HandleError(ex, "load organizations");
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
            return HandleError(ex, "load the organization");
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
            return HandleError(ex, "create the organization");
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
            return HandleError(ex, "update the organization");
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
            return HandleError(ex, "delete the organization");
        }
    }

    private IActionResult HandleError(Exception exception, string operation)
    {
        switch (exception)
        {
            case ValidationException:
                return BadRequest(new { message = exception.Message });

            case NotFoundException:
                return NotFound(new { message = exception.Message });

            case ConflictException:
                return Conflict(new { message = exception.Message });

            case SqliteException sqliteException when sqliteException.SqliteErrorCode == 19:
                return Conflict(new
                {
                    message = "The organization could not be changed because the name is already used or related records still exist."
                });

            default:
                _logger.LogError(exception, "Failed to {Operation}.", operation);
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new { message = "Something went wrong while saving the organization. Please try again." });
        }
    }
}

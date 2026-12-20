using CampusVenueReservation.Models;
using CampusVenueReservation.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;

namespace CampusVenueReservation.Controllers;

[ApiController]
[Route("api/venues")]
public sealed class VenuesController : ControllerBase
{
    private readonly VenueService _venueService;
    private readonly ILogger<VenuesController> _logger;

    public VenuesController(VenueService venueService, ILogger<VenuesController> logger)
    {
        _venueService = venueService;
        _logger = logger;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        try
        {
            return Ok(_venueService.GetAll());
        }
        catch (Exception ex)
        {
            return HandleError(ex, "load venues");
        }
    }

    [HttpGet("{venueId:int}")]
    public IActionResult GetById(int venueId)
    {
        try
        {
            return Ok(_venueService.GetById(venueId));
        }
        catch (Exception ex)
        {
            return HandleError(ex, "load the venue");
        }
    }

    [HttpPost]
    public IActionResult Create([FromBody] Venue venue)
    {
        try
        {
            var created = _venueService.Create(venue);
            return CreatedAtAction(nameof(GetById), new { venueId = created.VenueId }, created);
        }
        catch (Exception ex)
        {
            return HandleError(ex, "create the venue");
        }
    }

    [HttpPut("{venueId:int}")]
    public IActionResult Update(int venueId, [FromBody] Venue venue)
    {
        try
        {
            _venueService.Update(venueId, venue);
            return NoContent();
        }
        catch (Exception ex)
        {
            return HandleError(ex, "update the venue");
        }
    }

    [HttpDelete("{venueId:int}")]
    public IActionResult Delete(int venueId)
    {
        try
        {
            _venueService.Delete(venueId);
            return NoContent();
        }
        catch (Exception ex)
        {
            return HandleError(ex, "delete the venue");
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
                    message = "The venue could not be changed because the name is already used or related records still exist."
                });

            default:
                _logger.LogError(exception, "Failed to {Operation}.", operation);
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new { message = "Something went wrong while saving the venue. Please try again." });
        }
    }
}

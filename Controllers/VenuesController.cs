using CampusVenueReservation.Models;
using CampusVenueReservation.Services;
using Microsoft.AspNetCore.Mvc;

namespace CampusVenueReservation.Controllers;

[ApiController]
[Route("api/venues")]
public sealed class VenuesController : ApiControllerBase
{
    private readonly VenueService _venueService;
    private readonly ILogger<VenuesController> _logger;

    public VenuesController(VenueService venueService, ILogger<VenuesController> logger)
    {
        _venueService = venueService;
        _logger = logger;
    }

    [HttpGet]
    public IActionResult GetAll([FromQuery] string? search = null)
    {
        try
        {
            return Ok(_venueService.GetAll(search));
        }
        catch (Exception ex)
        {
            return HandleError(ex, "load venues", _logger);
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
            return HandleError(ex, "load the venue", _logger);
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
            return HandleError(ex, "create the venue", _logger);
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
            return HandleError(ex, "update the venue", _logger);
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
            return HandleError(ex, "delete the venue", _logger);
        }
    }
}

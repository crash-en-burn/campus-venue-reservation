using CampusVenueReservation.Models;
using CampusVenueReservation.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;

namespace CampusVenueReservation.Controllers;

[ApiController]
[Route("api/equipment-requests")]
public sealed class EquipmentRequestsController : ControllerBase
{
    private readonly EquipmentRequestService _requestService;
    private readonly ILogger<EquipmentRequestsController> _logger;

    public EquipmentRequestsController(
        EquipmentRequestService requestService,
        ILogger<EquipmentRequestsController> logger)
    {
        _requestService = requestService;
        _logger = logger;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        try
        {
            return Ok(_requestService.GetAll());
        }
        catch (Exception ex)
        {
            return HandleError(ex, "load equipment requests");
        }
    }

    [HttpGet("{requestId:int}")]
    public IActionResult GetById(int requestId)
    {
        try
        {
            return Ok(_requestService.GetById(requestId));
        }
        catch (Exception ex)
        {
            return HandleError(ex, "load the equipment request");
        }
    }

    [HttpPost]
    public IActionResult Create([FromBody] EquipmentRequest request)
    {
        try
        {
            var created = _requestService.Create(request);
            return CreatedAtAction(nameof(GetById), new { requestId = created.RequestId }, created);
        }
        catch (Exception ex)
        {
            return HandleError(ex, "create the equipment request");
        }
    }

    [HttpPut("{requestId:int}")]
    public IActionResult Update(int requestId, [FromBody] EquipmentRequest request)
    {
        try
        {
            _requestService.Update(requestId, request);
            return NoContent();
        }
        catch (Exception ex)
        {
            return HandleError(ex, "update the equipment request");
        }
    }

    [HttpDelete("{requestId:int}")]
    public IActionResult Delete(int requestId)
    {
        try
        {
            _requestService.Delete(requestId);
            return NoContent();
        }
        catch (Exception ex)
        {
            return HandleError(ex, "delete the equipment request");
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

            case SqliteException sqliteException when sqliteException.SqliteErrorCode == 19:
                return Conflict(new
                {
                    message = "The equipment request could not be changed because its booking no longer exists."
                });

            default:
                _logger.LogError(exception, "Failed to {Operation}.", operation);
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new { message = "Something went wrong while saving the equipment request. Please try again." });
        }
    }
}

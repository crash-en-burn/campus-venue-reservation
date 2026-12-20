using CampusVenueReservation.Models;
using CampusVenueReservation.Services;
using Microsoft.AspNetCore.Mvc;

namespace CampusVenueReservation.Controllers;

[ApiController]
[Route("api/equipment-requests")]
public sealed class EquipmentRequestsController : ApiControllerBase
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
    public IActionResult GetAll([FromQuery] string? search = null)
    {
        try
        {
            return Ok(_requestService.GetAll(search));
        }
        catch (Exception ex)
        {
            return HandleError(ex, "load equipment requests", _logger);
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
            return HandleError(ex, "load the equipment request", _logger);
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
            return HandleError(ex, "create the equipment request", _logger);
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
            return HandleError(ex, "update the equipment request", _logger);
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
            return HandleError(ex, "delete the equipment request", _logger);
        }
    }
}

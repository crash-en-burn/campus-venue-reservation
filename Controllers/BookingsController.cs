using CampusVenueReservation.Models;
using CampusVenueReservation.Services;
using Microsoft.AspNetCore.Mvc;

namespace CampusVenueReservation.Controllers;

[ApiController]
[Route("api/bookings")]
public sealed class BookingsController : ApiControllerBase
{
    private readonly BookingService _bookingService;
    private readonly ILogger<BookingsController> _logger;

    public BookingsController(BookingService bookingService, ILogger<BookingsController> logger)
    {
        _bookingService = bookingService;
        _logger = logger;
    }

    [HttpGet]
    public IActionResult GetAll([FromQuery] string? search = null)
    {
        try
        {
            return Ok(_bookingService.GetAll(search));
        }
        catch (Exception ex)
        {
            return HandleError(ex, "load bookings", _logger);
        }
    }

    [HttpGet("{bookingId:int}")]
    public IActionResult GetById(int bookingId)
    {
        try
        {
            return Ok(_bookingService.GetById(bookingId));
        }
        catch (Exception ex)
        {
            return HandleError(ex, "load the booking", _logger);
        }
    }

    [HttpPost]
    public IActionResult Create([FromBody] EventBooking booking)
    {
        try
        {
            var created = _bookingService.Create(booking);
            return CreatedAtAction(nameof(GetById), new { bookingId = created.BookingId }, created);
        }
        catch (Exception ex)
        {
            return HandleError(ex, "create the booking", _logger);
        }
    }

    [HttpPut("{bookingId:int}")]
    public IActionResult Update(int bookingId, [FromBody] EventBooking booking)
    {
        try
        {
            _bookingService.Update(bookingId, booking);
            return NoContent();
        }
        catch (Exception ex)
        {
            return HandleError(ex, "update the booking", _logger);
        }
    }

    [HttpDelete("{bookingId:int}")]
    public IActionResult Delete(int bookingId)
    {
        try
        {
            _bookingService.Delete(bookingId);
            return NoContent();
        }
        catch (Exception ex)
        {
            return HandleError(ex, "delete the booking", _logger);
        }
    }
}

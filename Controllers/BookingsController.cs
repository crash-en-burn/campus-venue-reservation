using CampusVenueReservation.Models;
using CampusVenueReservation.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;

namespace CampusVenueReservation.Controllers;

[ApiController]
[Route("api/bookings")]
public sealed class BookingsController : ControllerBase
{
    private readonly BookingService _bookingService;
    private readonly ILogger<BookingsController> _logger;

    public BookingsController(BookingService bookingService, ILogger<BookingsController> logger)
    {
        _bookingService = bookingService;
        _logger = logger;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        try
        {
            return Ok(_bookingService.GetAll());
        }
        catch (Exception ex)
        {
            return HandleError(ex, "load bookings");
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
            return HandleError(ex, "load the booking");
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
            return HandleError(ex, "create the booking");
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
            return HandleError(ex, "update the booking");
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
            return HandleError(ex, "delete the booking");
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
                    message = "The booking could not be changed because related records still exist."
                });

            default:
                _logger.LogError(exception, "Failed to {Operation}.", operation);
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new { message = "Something went wrong while saving the booking. Please try again." });
        }
    }
}

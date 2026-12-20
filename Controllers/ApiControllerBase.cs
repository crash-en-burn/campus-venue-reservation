using CampusVenueReservation.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;

namespace CampusVenueReservation.Controllers;

/// <summary>
/// Keeps HTTP error responses consistent across every API controller.
/// </summary>
public abstract class ApiControllerBase : ControllerBase
{
    protected IActionResult HandleError(Exception exception, string operation, ILogger logger)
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
                    message = "This change conflicts with existing data. Check for duplicate names or records that are still in use."
                });

            default:
                logger.LogError(exception, "Failed to {Operation}.", operation);
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new { message = "Something went wrong. Please try again." });
        }
    }
}

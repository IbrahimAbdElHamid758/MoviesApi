using Microsoft.AspNetCore.Mvc;
using MoviesApi.Dtos;
using MoviesApi.Helpers;
using MoviesApi.Services;

namespace MoviesApi.Controllers;

/// <summary>
/// API controller that provides ticket information as rendered images
/// for mobile application consumption.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class CustomerTicketsController : ControllerBase
{
    private readonly ITicketService _ticketService;
    private readonly ILogger<CustomerTicketsController> _logger;

    public CustomerTicketsController(
        ITicketService ticketService,
        ILogger<CustomerTicketsController> logger)
    {
        _ticketService = ticketService;
        _logger = logger;
    }

    /// <summary>
    /// Gets all tickets for a customer rendered as PNG images.
    /// Returns a JSON array where each item contains ticket metadata and a base64-encoded PNG image.
    /// This endpoint is designed for mobile applications that need to display boarding passes.
    /// </summary>
    /// <param name="customerId">The customer/user identifier.</param>
    /// <param name="lang">Language code: ar, en, fr, id, ms, ur, tr. Defaults to "ar".</param>
    /// <returns>A list of ticket image responses.</returns>
    /// <response code="200">Returns the list of ticket images.</response>
    /// <response code="400">If customerId is invalid.</response>
    /// <response code="404">If no tickets are found for the customer.</response>
    /// <response code="500">If an internal error occurs.</response>
    [HttpGet("GetTicketImages")]
    [ProducesResponseType(typeof(ApiResult<List<CustomerTicketImageResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResult<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResult<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResult<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetTicketImages(
        [FromQuery] int customerId,
        [FromQuery] string lang = "ar")
    {
        if (customerId <= 0)
        {
            return BadRequest(ApiResult<object>.Fail("Invalid customerId. Must be a positive integer."));
        }

        // Validate language code
        var supportedLangs = new[] { "ar", "en", "fr", "id", "ms", "ur", "tr" };
        if (!supportedLangs.Contains(lang.ToLower()))
        {
            lang = "ar"; // Default to Arabic if unsupported language provided
        }

        try
        {
            _logger.LogInformation("GetTicketImages called for customerId={CustomerId}, lang={Lang}",
                customerId, lang);

            var tickets = await _ticketService.GetTicketsByCustomerIdAsync(customerId, lang);

            if (tickets == null || tickets.Count == 0)
            {
                return NotFound(ApiResult<object>.Fail("No tickets found for this customer."));
            }

            var ticketImages = new List<CustomerTicketImageResponse>();

            foreach (var ticket in tickets)
            {
                try
                {
                    var imageBytes = TicketImageGenerator.GenerateTicketImage(ticket, lang);
                    var base64Image = Convert.ToBase64String(imageBytes);

                    ticketImages.Add(new CustomerTicketImageResponse
                    {
                        ReservationId = ticket.RES_NO_ENCRYPT,
                        PassengerName = ticket.PASSENGER_NAME,
                        PassengerNo = ticket.PASSENGER_NO,
                        ServiceName = ticket.SERVICE_NAME,
                        TripDate = ticket.TRIP_DATE_G,
                        TripTime = ticket.TRIP_TIME,
                        TicketImageBase64 = base64Image,
                        ContentType = "image/png"
                    });
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex,
                        "Failed to generate image for ticket RES_NO={ResNo}", ticket.RES_NO);
                    // Continue with other tickets even if one fails
                }
            }

            if (ticketImages.Count == 0)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    ApiResult<object>.Fail("Failed to generate ticket images."));
            }

            _logger.LogInformation("Successfully generated {Count} ticket images for customerId={CustomerId}",
                ticketImages.Count, customerId);

            return Ok(ApiResult<List<CustomerTicketImageResponse>>.Ok(ticketImages));
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Failed to fetch tickets from backend for customerId={CustomerId}", customerId);
            return StatusCode(StatusCodes.Status502BadGateway,
                ApiResult<object>.Fail("Failed to connect to the ticket service."));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error in GetTicketImages for customerId={CustomerId}", customerId);
            return StatusCode(StatusCodes.Status500InternalServerError,
                ApiResult<object>.Fail($"Internal server error: {ex.Message}"));
        }
    }

    /// <summary>
    /// Gets a single ticket image as a direct PNG file download.
    /// This is useful when the mobile app needs to display or save a single ticket.
    /// </summary>
    /// <param name="customerId">The customer/user identifier.</param>
    /// <param name="ticketIndex">Zero-based index of the ticket to retrieve (default: 0 for the first ticket).</param>
    /// <param name="lang">Language code: ar, en, fr, id, ms, ur, tr. Defaults to "ar".</param>
    /// <returns>A PNG image file of the requested ticket.</returns>
    [HttpGet("GetTicketImage")]
    [Produces("image/png")]
    [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResult<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResult<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetTicketImage(
        [FromQuery] int customerId,
        [FromQuery] int ticketIndex = 0,
        [FromQuery] string lang = "ar")
    {
        if (customerId <= 0)
        {
            return BadRequest(ApiResult<object>.Fail("Invalid customerId. Must be a positive integer."));
        }

        var supportedLangs = new[] { "ar", "en", "fr", "id", "ms", "ur", "tr" };
        if (!supportedLangs.Contains(lang.ToLower()))
        {
            lang = "ar";
        }

        try
        {
            var tickets = await _ticketService.GetTicketsByCustomerIdAsync(customerId, lang);

            if (tickets == null || tickets.Count == 0)
            {
                return NotFound(ApiResult<object>.Fail("No tickets found for this customer."));
            }

            if (ticketIndex < 0 || ticketIndex >= tickets.Count)
            {
                return BadRequest(ApiResult<object>.Fail(
                    $"Invalid ticketIndex. Must be between 0 and {tickets.Count - 1}."));
            }

            var ticket = tickets[ticketIndex];
            var imageBytes = TicketImageGenerator.GenerateTicketImage(ticket, lang);

            return File(imageBytes, "image/png", $"ticket_{ticket.RES_NO}_{ticketIndex}.png");
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Failed to fetch tickets from backend for customerId={CustomerId}", customerId);
            return StatusCode(StatusCodes.Status502BadGateway,
                ApiResult<object>.Fail("Failed to connect to the ticket service."));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error in GetTicketImage for customerId={CustomerId}", customerId);
            return StatusCode(StatusCodes.Status500InternalServerError,
                ApiResult<object>.Fail($"Internal server error: {ex.Message}"));
        }
    }
}

/// <summary>
/// Standard API response wrapper for consistent response format.
/// </summary>
/// <typeparam name="T">The type of the response data.</typeparam>
public class ApiResult<T>
{
    public bool Status { get; set; }
    public string? Message { get; set; }
    public T? Data { get; set; }

    public static ApiResult<T> Ok(T data, string message = "Success")
    {
        return new ApiResult<T> { Status = true, Message = message, Data = data };
    }

    public static ApiResult<T> Fail(string message)
    {
        return new ApiResult<T> { Status = false, Message = message, Data = default };
    }
}

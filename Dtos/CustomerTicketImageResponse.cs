namespace MoviesApi.Dtos;

/// <summary>
/// Response DTO for a single ticket image.
/// Contains the ticket metadata along with its rendered image.
/// </summary>
public class CustomerTicketImageResponse
{
    /// <summary>
    /// Reservation number (encrypted).
    /// </summary>
    public string? ReservationId { get; set; }

    /// <summary>
    /// Passenger name on the ticket.
    /// </summary>
    public string? PassengerName { get; set; }

    /// <summary>
    /// Passenger number label (e.g., "Passenger 1").
    /// </summary>
    public string? PassengerNo { get; set; }

    /// <summary>
    /// Service name for this ticket.
    /// </summary>
    public string? ServiceName { get; set; }

    /// <summary>
    /// Trip date (Gregorian).
    /// </summary>
    public string? TripDate { get; set; }

    /// <summary>
    /// Trip time.
    /// </summary>
    public string? TripTime { get; set; }

    /// <summary>
    /// Base64-encoded PNG image of the rendered ticket.
    /// </summary>
    public string? TicketImageBase64 { get; set; }

    /// <summary>
    /// MIME type of the image (always "image/png").
    /// </summary>
    public string ContentType { get; set; } = "image/png";
}

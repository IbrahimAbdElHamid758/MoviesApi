using System.ComponentModel.DataAnnotations;

namespace MoviesApi.Dtos;

/// <summary>
/// Request DTO for retrieving all ticket images for a customer.
/// </summary>
public class CustomerTicketsRequest
{
    /// <summary>
    /// The unique customer/user identifier.
    /// </summary>
    [Required]
    public int CustomerId { get; set; }

    /// <summary>
    /// Language code for ticket rendering (ar, en, fr, id, ms, ur, tr).
    /// Defaults to "ar".
    /// </summary>
    public string Lang { get; set; } = "ar";
}

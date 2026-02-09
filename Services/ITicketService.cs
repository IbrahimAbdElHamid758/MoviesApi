using MoviesApi.Models;

namespace MoviesApi.Services;

/// <summary>
/// Service interface for retrieving ticket information from the CARTS backend.
/// </summary>
public interface ITicketService
{
    /// <summary>
    /// Retrieves all ticket information for a given customer by their user/customer ID.
    /// </summary>
    /// <param name="customerId">The customer/user identifier.</param>
    /// <param name="lang">Language code (ar, en, fr, id, ms, ur, tr).</param>
    /// <returns>A list of ticket information objects.</returns>
    Task<List<TicketInfo>> GetTicketsByCustomerIdAsync(int customerId, string lang = "ar");
}

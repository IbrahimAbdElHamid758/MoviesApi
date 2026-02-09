using System.Net.Http.Headers;
using System.Text.Json;
using MoviesApi.Models;

namespace MoviesApi.Services;

/// <summary>
/// Implementation of ITicketService that calls the CARTS backend API
/// to retrieve ticket information for a customer.
/// </summary>
public class TicketService : ITicketService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;
    private readonly ILogger<TicketService> _logger;

    public TicketService(
        HttpClient httpClient,
        IConfiguration configuration,
        ILogger<TicketService> logger)
    {
        _httpClient = httpClient;
        _configuration = configuration;
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task<List<TicketInfo>> GetTicketsByCustomerIdAsync(int customerId, string lang = "ar")
    {
        var baseUrl = _configuration["CartsService:BaseUrl"]
            ?? "https://carts.gph.gov.sa/CartsService";

        var requestUrl = $"{baseUrl}/MyBookings/loadTicketsByCustomerId?customerId={customerId}&lang={lang}";

        _logger.LogInformation("Fetching tickets for customer {CustomerId} from {Url}", customerId, requestUrl);

        try
        {
            var request = new HttpRequestMessage(HttpMethod.Get, requestUrl);
            request.Headers.Add("Lang", lang);

            var response = await _httpClient.SendAsync(request);
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            var apiResponse = JsonSerializer.Deserialize<ApiResponseWrapper<List<TicketInfo>>>(content, options);

            if (apiResponse is { Status: true, Data: not null })
            {
                _logger.LogInformation("Retrieved {Count} tickets for customer {CustomerId}",
                    apiResponse.Data.Count, customerId);
                return apiResponse.Data;
            }

            _logger.LogWarning("No tickets found for customer {CustomerId}. Message: {Message}",
                customerId, apiResponse?.Message);
            return new List<TicketInfo>();
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "HTTP error fetching tickets for customer {CustomerId}", customerId);
            throw;
        }
        catch (JsonException ex)
        {
            _logger.LogError(ex, "JSON deserialization error for customer {CustomerId}", customerId);
            throw;
        }
    }
}

using System.Text.Json.Serialization;

namespace MoviesApi.Models;

/// <summary>
/// Generic API response wrapper matching the structure returned by the CARTS backend.
/// </summary>
public class ApiResponseWrapper<T>
{
    [JsonPropertyName("status")]
    public bool Status { get; set; }

    [JsonPropertyName("message")]
    public string? Message { get; set; }

    [JsonPropertyName("data")]
    public T? Data { get; set; }
}

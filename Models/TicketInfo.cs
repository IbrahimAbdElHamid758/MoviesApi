using System.Text.Json.Serialization;

namespace MoviesApi.Models;

/// <summary>
/// Represents ticket information returned from the CARTS reservation system.
/// Maps to the response structure of loadTicketInfoFromReservation_V1.
/// </summary>
public class TicketInfo
{
    [JsonPropertyName("RES_NO")]
    public int RES_NO { get; set; }

    [JsonPropertyName("RES_NO_ENCRYPT")]
    public string? RES_NO_ENCRYPT { get; set; }

    [JsonPropertyName("SERVICE_TYPE_ID")]
    public int SERVICE_TYPE_ID { get; set; }

    [JsonPropertyName("SERVICE_TYPE_ID_ENCRYPT")]
    public string? SERVICE_TYPE_ID_ENCRYPT { get; set; }

    [JsonPropertyName("RES_TYPE")]
    public int RES_TYPE { get; set; }

    [JsonPropertyName("RES_TYPE_ENCRYPT")]
    public string? RES_TYPE_ENCRYPT { get; set; }

    [JsonPropertyName("USER_ID")]
    public int USER_ID { get; set; }

    [JsonPropertyName("USER_ID_ENCRYPT")]
    public string? USER_ID_ENCRYPT { get; set; }

    [JsonPropertyName("RES_STATUS_ID")]
    public int RES_STATUS_ID { get; set; }

    [JsonPropertyName("PASSENGER_NO")]
    public string? PASSENGER_NO { get; set; }

    [JsonPropertyName("PASSENGER_NAME")]
    public string? PASSENGER_NAME { get; set; }

    [JsonPropertyName("PASSENGER_PRICE")]
    public decimal PASSENGER_PRICE { get; set; }

    [JsonPropertyName("TRIP_DATE_G")]
    public string? TRIP_DATE_G { get; set; }

    [JsonPropertyName("TRIP_DATE_H")]
    public string? TRIP_DATE_H { get; set; }

    [JsonPropertyName("TRIP_TIME")]
    public string? TRIP_TIME { get; set; }

    [JsonPropertyName("TRIP_TYPE")]
    public string? TRIP_TYPE { get; set; }

    [JsonPropertyName("TRIP_TYPE_E")]
    public string? TRIP_TYPE_E { get; set; }

    [JsonPropertyName("SERVICE_NAME")]
    public string? SERVICE_NAME { get; set; }

    [JsonPropertyName("STATION_FROM")]
    public string? STATION_FROM { get; set; }

    [JsonPropertyName("STATION_TO")]
    public string? STATION_TO { get; set; }

    [JsonPropertyName("FLOOR_NAME")]
    public string? FLOOR_NAME { get; set; }

    [JsonPropertyName("FLOOR_NAME_JSON")]
    public string? FLOOR_NAME_JSON { get; set; }

    [JsonPropertyName("ASSEMBLY_POINT_DESC")]
    public string? ASSEMBLY_POINT_DESC { get; set; }

    [JsonPropertyName("ASSEMBLY_POINT_JSON")]
    public string? ASSEMBLY_POINT_JSON { get; set; }

    [JsonPropertyName("SEAT_NO")]
    public string? SEAT_NO { get; set; }

    [JsonPropertyName("GATE_NO")]
    public string? GATE_NO { get; set; }

    [JsonPropertyName("CART_NO")]
    public string? CART_NO { get; set; }

    [JsonPropertyName("QR_CODE")]
    public string? QR_CODE { get; set; }

    [JsonPropertyName("BARCODE")]
    public string? BARCODE { get; set; }

    [JsonPropertyName("ATTENDANCE_STATE")]
    public bool ATTENDANCE_STATE { get; set; }

    [JsonPropertyName("qrColor")]
    public string? qrColor { get; set; }

    [JsonPropertyName("priceAmountDesc")]
    public string? priceAmountDesc { get; set; }

    [JsonPropertyName("RESERVATION_DATE")]
    public string? RESERVATION_DATE { get; set; }

    [JsonPropertyName("NATIONALITY")]
    public string? NATIONALITY { get; set; }

    [JsonPropertyName("ID_NUMBER")]
    public string? ID_NUMBER { get; set; }

    [JsonPropertyName("PHONE_NO")]
    public string? PHONE_NO { get; set; }
}

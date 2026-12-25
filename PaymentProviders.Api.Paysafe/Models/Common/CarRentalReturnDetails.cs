using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>Contains return details information for car rental. Note: This object is only for Car Rental Merchants.</summary>
public class CarRentalReturnDetails
{
    /// <summary>The last date to return the car by. Date format YYYY-MM-DD, ISO 8601 expected. UTC Date Format. Required during authorization request with Visa for integration with TSYS processor. Required during settlement request for integration with TSYS processor</summary>
    [JsonProperty("date")]
    public string? Date { get; set; }

    /// <summary>The local date and time when the vehicle was rented and/or picked up. Date format YYYY-MM-DDTHH:MM:SSZ, ISO 8601 expected. Required during settlement request with Amex for integration with TSYS processor</summary>
    [JsonProperty("time")]
    public string? Time { get; set; }

    /// <summary>The agency code, phone number, or address abbreviation. Required during settlement request with Mastercard for integration with TSYS processor</summary>
    [JsonProperty("location")]
    public string? Location { get; set; }

    /// <summary>The country of the location where the vehicle must be returned. Required during settlement request with Mastercard or Amex for integration with TSYS processor</summary>
    [JsonProperty("country")]
    public string? Country { get; set; }

    /// <summary>The name of the city, town, or village where the vehicle must be returned. Required during settlement request with Mastercard or Amex for integration with TSYS processor</summary>
    [JsonProperty("city")]
    public string? City { get; set; }

    /// <summary>The region code that corresponds to the state, province, or other country subdivision where the vehicle must be returned. Required during settlement request with Amex for integration with TSYS processor</summary>
    [JsonProperty("state")]
    public string? State { get; set; }
}

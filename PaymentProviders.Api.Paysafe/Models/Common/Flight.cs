using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>Operating Carrier Code and the Number of the airline flight to be taken on Leg of the trip (excluding the carrier code).</summary>
public class Flight
{
    /// <summary>Operating Carrier Code; the standard abbreviation code indicating name of the operating carrier like United Airlines, Jet Blue, etc</summary>
    [JsonProperty("carrierCode")]
    public string? CarrierCode { get; set; }

    /// <summary>Number of the airline flight to be taken on Leg of the trip excluding the carrier code</summary>
    [JsonProperty("flightNumber")]
    public string? FlightNumber { get; set; }

    /// <summary>Airline full name. Required during settlement request</summary>
    [JsonProperty("airlineName")]
    public string? AirlineName { get; set; }

    /// <summary>Airline ICAO code</summary>
    [JsonProperty("airlineIcaoCode")]
    public string? AirlineIcaoCode { get; set; }
}

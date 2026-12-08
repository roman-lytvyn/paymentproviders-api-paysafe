using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>Travel-related details for the transaction</summary>
public class TravelDetails
{
    /// <summary>Whether the travel involves air travel</summary>
    [JsonProperty("isAirTravel")]
    public bool? IsAirTravel { get; set; }

    /// <summary>Airline carrier</summary>
    [JsonProperty("airlineCarrier")]
    public string? AirlineCarrier { get; set; }

    /// <summary>Date of departure in the time zone of the departure location. The ISO 8601 date format is expected, i.e., YYYY-MM-DD.</summary>
    [JsonProperty("departureDate")]
    public string? DepartureDate { get; set; }

    /// <summary>Travel destination Airport Code</summary>
    [JsonProperty("destination")]
    public string? Destination { get; set; }

    /// <summary>Travel origin Airport Code</summary>
    [JsonProperty("origin")]
    public string? Origin { get; set; }

    /// <summary>First name of the passenger</summary>
    [JsonProperty("passengerFirstName")]
    public string? PassengerFirstName { get; set; }

    /// <summary>Last name of the passenger</summary>
    [JsonProperty("passengerLastName")]
    public string? PassengerLastName { get; set; }
}

using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>Contains detailed itinerary information for one of the cruise line trip legs. Note: This object is only for Cruise line Merchants.</summary>
public class CruiselineLeg
{
    /// <summary>Indicates the total fare applied to a specific leg. Required during settlement request for integration with TSYS processor</summary>
    [JsonProperty("fare")]
    public long? Fare { get; set; }

    /// <summary>Indicates service class (first class, business class, etc.). Example values (not limited to) F - first class, J - business class, W - premium economy class, Y - economy class. Required during settlement request for integration with TSYS processor</summary>
    [JsonProperty("serviceClass")]
    public string? ServiceClass { get; set; }

    /// <summary>Departure City where the trip originates. UN/LOCODE expected. * Required during settlement request for integration with TSYS processor</summary>
    [JsonProperty("departureCity")]
    public string? DepartureCity { get; set; }

    /// <summary>Destination City where the trip ends. UN/LOCODE expected. * Required during authorization request with AMEX for integration with TSYS processor * Required during settlement request with Visa or Mastercard for integration with TSYS processor</summary>
    [JsonProperty("destinationCity")]
    public string? DestinationCity { get; set; }

    /// <summary>Date of passenger's departure for this leg. Date format YYYY-MM-DD, ISO 8601 expected. For example, 2014-01-26</summary>
    [JsonProperty("departureDate")]
    public string? DepartureDate { get; set; }
}

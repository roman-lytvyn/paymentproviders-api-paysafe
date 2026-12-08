using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>Contains detailed itinerary information for one of the trip legs.</summary>
public class AirlineLeg
{
    /// <summary>Indicates the total fare applied to a specific leg</summary>
    [JsonProperty("fare")]
    public string? Fare { get; set; }

    [JsonProperty("serviceClass")]
    public string? ServiceClass { get; set; }

    /// <summary>Fee applied to a specific leg</summary>
    [JsonProperty("serviceClassFee")]
    public string? ServiceClassFee { get; set; }

    /// <summary>Indicates whether a stopover is allowed on this ticket. false - not allowed, true - allowed</summary>
    [JsonProperty("isStopOverAllowed")]
    public bool? IsStopOverAllowed { get; set; }

    /// <summary>Departure airport</summary>
    [JsonProperty("departureAirport")]
    public string? DepartureAirport { get; set; }

    /// <summary>Destination Airport Code (IATA Airport Code)</summary>
    [JsonProperty("destination")]
    public string? Destination { get; set; }

    /// <summary>Contains a Fare Basis Code for Leg that carriers assign to a particular ticket type, such as business class or discounted/nonrefundable</summary>
    [JsonProperty("fareBasis")]
    public string? FareBasis { get; set; }

    /// <summary>Date of passenger's departure for this leg. Date format YYYY-MM-DD, ISO 8601 expected. For example, 2014-01-26</summary>
    [JsonProperty("departureDate")]
    public string? DepartureDate { get; set; }

    /// <summary>Departure time</summary>
    [JsonProperty("departureTime")]
    public string? DepartureTime { get; set; }

    /// <summary>Arrival time</summary>
    [JsonProperty("arrivalTime")]
    public string? ArrivalTime { get; set; }

    /// <summary>Conjunction ticket information</summary>
    [JsonProperty("conjunctionTicket")]
    public string? ConjunctionTicket { get; set; }

    /// <summary>Coupon number</summary>
    [JsonProperty("couponNumber")]
    public string? CouponNumber { get; set; }

    /// <summary>Notation information</summary>
    [JsonProperty("notation")]
    public string? Notation { get; set; }

    /// <summary>Taxes for this leg</summary>
    [JsonProperty("taxes")]
    public string? Taxes { get; set; }

    /// <summary>Operating Carrier Code and the Number of the airline flight to be taken on Leg of the trip (excluding the carrier code).</summary>
    [JsonProperty("flight")]
    public Flight? Flight { get; set; }
}

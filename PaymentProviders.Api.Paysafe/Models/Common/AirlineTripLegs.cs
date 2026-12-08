using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>A grouping of four separate trip segments. Each leg contains detailed itinerary information.</summary>
public class AirlineTripLegs
{
    /// <summary>Contains detailed itinerary information for one of the trip legs.</summary>
    [JsonProperty("leg1")]
    public AirlineLeg? Leg1 { get; set; }

    /// <summary>Contains detailed itinerary information for one of the trip legs.</summary>
    [JsonProperty("leg2")]
    public AirlineLeg? Leg2 { get; set; }

    /// <summary>Contains detailed itinerary information for one of the trip legs.</summary>
    [JsonProperty("leg3")]
    public AirlineLeg? Leg3 { get; set; }

    /// <summary>Contains detailed itinerary information for one of the trip legs.</summary>
    [JsonProperty("leg4")]
    public AirlineLeg? Leg4 { get; set; }
}

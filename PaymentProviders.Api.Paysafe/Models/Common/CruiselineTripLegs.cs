using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>A grouping of up to four cruise line legs. Each leg provides detailed itinerary data. Note: This object is only for Cruise line Merchants.</summary>
public class CruiselineTripLegs
{
    /// <summary>Contains detailed itinerary information for one of the cruise line trip legs. Note: This object is only for Cruise line Merchants.</summary>
    [JsonProperty("leg1")]
    public CruiselineLeg? Leg1 { get; set; }

    /// <summary>Contains detailed itinerary information for one of the cruise line trip legs. Note: This object is only for Cruise line Merchants.</summary>
    [JsonProperty("leg2")]
    public CruiselineLeg? Leg2 { get; set; }

    /// <summary>Contains detailed itinerary information for one of the cruise line trip legs. Note: This object is only for Cruise line Merchants.</summary>
    [JsonProperty("leg3")]
    public CruiselineLeg? Leg3 { get; set; }

    /// <summary>Contains detailed itinerary information for one of the cruise line trip legs. Note: This object is only for Cruise line Merchants.</summary>
    [JsonProperty("leg4")]
    public CruiselineLeg? Leg4 { get; set; }
}

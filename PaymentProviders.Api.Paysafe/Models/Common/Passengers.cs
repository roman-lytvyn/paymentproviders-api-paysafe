using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>A grouping of up to ten airline travel passengers.</summary>
public class Passengers
{
    /// <summary>Passenger information.</summary>
    [JsonProperty("passenger1")]
    public Passenger? Passenger1 { get; set; }

    /// <summary>Passenger information.</summary>
    [JsonProperty("passenger2")]
    public Passenger? Passenger2 { get; set; }

    /// <summary>Passenger information.</summary>
    [JsonProperty("passenger3")]
    public Passenger? Passenger3 { get; set; }

    /// <summary>Passenger information.</summary>
    [JsonProperty("passenger4")]
    public Passenger? Passenger4 { get; set; }

    /// <summary>Passenger information.</summary>
    [JsonProperty("passenger5")]
    public Passenger? Passenger5 { get; set; }

    /// <summary>Passenger information.</summary>
    [JsonProperty("passenger6")]
    public Passenger? Passenger6 { get; set; }

    /// <summary>Passenger information.</summary>
    [JsonProperty("passenger7")]
    public Passenger? Passenger7 { get; set; }

    /// <summary>Passenger information.</summary>
    [JsonProperty("passenger8")]
    public Passenger? Passenger8 { get; set; }

    /// <summary>Passenger information.</summary>
    [JsonProperty("passenger9")]
    public Passenger? Passenger9 { get; set; }

    /// <summary>Passenger information.</summary>
    [JsonProperty("passenger10")]
    public Passenger? Passenger10 { get; set; }
}

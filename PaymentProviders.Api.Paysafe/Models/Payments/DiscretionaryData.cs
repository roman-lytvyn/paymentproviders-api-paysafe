using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>Discretionary Data consists of three user-defined data fields containing additional information about your card acquirer.</summary>
public class DiscretionaryData
{
    /// <summary>Field 1 of the discretionary data</summary>
    [JsonProperty("field1")]
    public string? Field1 { get; set; }

    /// <summary>Field 2 of the discretionary data</summary>
    [JsonProperty("field2")]
    public string? Field2 { get; set; }

    /// <summary>Field 3 of the discretionary data</summary>
    [JsonProperty("field3")]
    public string? Field3 { get; set; }
}

using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>If applicable, this is a list of fields that have issues.</summary>
public class FieldError
{
    /// <summary>Identifies the JSON request field</summary>
    [JsonProperty("field")]
    public string? Field { get; set; }

    /// <summary>The problem associated with field</summary>
    [JsonProperty("error")]
    public string? Error { get; set; }
}

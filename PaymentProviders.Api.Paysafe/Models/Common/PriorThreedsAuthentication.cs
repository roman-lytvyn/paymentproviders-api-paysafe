using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>Previous authentication information used with current merchant, cardholder and card</summary>
public class PriorThreedsAuthentication
{
    /// <summary>Previous authentication ID for the cardholder. For recurring payments, this is the authenticationId of the first authentication</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Field reserved for future iterations of 3D Secure 2</summary>
    [JsonProperty("data")]
    public string? Data { get; set; }

    [JsonProperty("method")]
    public string? Method { get; set; }

    /// <summary>Date and time of the cardholder authentication in ISO 8601 format (YYYY-MM-DD-THH:MM:SSZ)</summary>
    [JsonProperty("time")]
    public string? Time { get; set; }
}

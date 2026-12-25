using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>Cardholder login information for 3DS authentication</summary>
public class UserLogin
{
    [JsonProperty("authenticationMethod")]
    public string? AuthenticationMethod { get; set; }

    /// <summary>Field reserved for future iterations of 3D Secure 2</summary>
    [JsonProperty("data")]
    public string? Data { get; set; }

    /// <summary>Date and time of the cardholder authentication in ISO 8601 format (YYYY-MM-DD-THH:MM:SSZ)</summary>
    [JsonProperty("time")]
    public string? Time { get; set; }
}

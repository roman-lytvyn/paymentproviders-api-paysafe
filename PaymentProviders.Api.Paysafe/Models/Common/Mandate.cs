using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>Customer bank's mandate details for recurring payments</summary>
public class Mandate
{
    /// <summary>The id of the mandate that got created</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The identifier of the mandate in the banking system</summary>
    [JsonProperty("reference")]
    public string? Reference { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("statusReason")]
    public string? StatusReason { get; set; }
}

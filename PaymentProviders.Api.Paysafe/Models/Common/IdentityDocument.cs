using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>Customer identity document information</summary>
public class IdentityDocument
{
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>The number associated with ID.</summary>
    [JsonProperty("documentNumber")]
    public string? DocumentNumber { get; set; }

    /// <summary>Value will always be \"US\".</summary>
    [JsonProperty("issuingCountry")]
    public string? IssuingCountry { get; set; }

    /// <summary>Card expiration details.</summary>
    [JsonProperty("expiryDate")]
    public CardExpiry? ExpiryDate { get; set; }

    /// <summary>Card expiration details.</summary>
    [JsonProperty("issueDate")]
    public CardExpiry? IssueDate { get; set; }
}

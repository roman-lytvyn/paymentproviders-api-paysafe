using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>This class contains the internal details required for processing a cancel request. This object represents the request body for following operations: - Cancel Payment - Cancel Settlement - Cancel Refund - Cancel Standalone Credit - Cancel Original Credit - Cancel Mandate Allowed value for status: CANCELLED</summary>
public class CancelRequest
{
    [JsonProperty("status")]
    public string? Status { get; set; }
}

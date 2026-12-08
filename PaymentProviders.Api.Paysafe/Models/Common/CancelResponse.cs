using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>This class represents the response of the following operations: - Cancel Payment - Cancel Settlement - Cancel Refund - Cancel Standalone Credit - Cancel Original Credit - Cancel Mandate Allowed value for status: CANCELLED</summary>
public class CancelResponse
{
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>This is the ID returned in the response. This ID can be used for future associated requests, for example, to look up the Payment.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>This is the date and time the transaction was processed.</summary>
    [JsonProperty("txnTime")]
    public string? TxnTime { get; set; }
}

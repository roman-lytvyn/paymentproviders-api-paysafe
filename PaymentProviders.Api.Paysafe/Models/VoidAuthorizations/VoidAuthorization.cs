using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>Represents the details of a Void Authorization. A Void Authorization allows you to cancel an authorization request, provided the authorization has not yet been settled. If the authorization has already been settled, voiding is not allowed.</summary>
public class VoidAuthorization
{
    /// <summary>Details of the error.</summary>
    [JsonProperty("error")]
    public PaysafePaysafeError? Error { get; set; }

    /// <summary>This is the ID returned in the response. This ID can be used for future associated requests.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>This is the merchant reference number created by the merchant and submitted as part of the request. It must be unique for each request.</summary>
    [JsonProperty("merchantRefNum")]
    public string? MerchantRefNum { get; set; }

    /// <summary>This is the amount of the request, in minor units. For example, to process US $10.99, this value should be 1099. Maximum: 99999999999</summary>
    [JsonProperty("amount")]
    public long? Amount { get; set; }

    /// <summary>This is the date and time the transaction was processed.</summary>
    [JsonProperty("txnTime")]
    public string? TxnTime { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }
}

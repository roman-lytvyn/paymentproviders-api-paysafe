using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>Authentication details for a payment.</summary>
public class Authentication
{
    /// <summary>This is the ID of authentication, returned in the response.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>This is the Electronic Commerce Indicator code, which gets returned by the card issuer indicating whether the cardholder was successfully authenticated. Note that in some cases the eci value includes a leading zero, e.g., 01 or 02. Visa - 5 - Identifies a successfully authenticated transaction. - 6 - Identifies an attempts authenticated transaction. - 7 - Identifies a non-authenticated transaction. Mastercard - 2 - Identifies a successfully authenticated transaction. - 1 - Identifies an attempts authenticated transaction. - 0 - Identifies a non-authenticated transaction.</summary>
    [JsonProperty("eci")]
    public long? Eci { get; set; }

    /// <summary>This is the Cardholder Authentication Verification Value, which gets returned by the card issuer, indicating that the transaction has been authenticated.</summary>
    [JsonProperty("cavv")]
    public string? Cavv { get; set; }

    /// <summary>This is the transaction identifier returned by the card issuer.</summary>
    [JsonProperty("xid")]
    public string? Xid { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>This is the merchant reference number created by the merchant and submitted as part of the request. It must be unique for each request.</summary>
    [JsonProperty("merchantRefNum")]
    public string? MerchantRefNum { get; set; }

    [JsonProperty("threeDEnrollment")]
    public string? ThreeDEnrollment { get; set; }

    /// <summary>This is the unique directory server transaction ID required for Mastercard. Note: This is field is required when the card brand is Mastercard. This exists only for 3D Secure 2.</summary>
    [JsonProperty("directoryServerTransactionId")]
    public string? DirectoryServerTransactionId { get; set; }

    /// <summary>This is the 3D secure protocol version.</summary>
    [JsonProperty("threeDSecureVersion")]
    public string? ThreeDSecureVersion { get; set; }

    [JsonProperty("threeDResult")]
    public string? ThreeDResult { get; set; }

    [JsonProperty("signatureStatus")]
    public string? SignatureStatus { get; set; }

    [JsonProperty("exemptionIndicator")]
    public string? ExemptionIndicator { get; set; }
}

using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>Represents the details of a refund.</summary>
public class Refund
{
    /// <summary>Details of the error.</summary>
    [JsonProperty("error")]
    public PaysafePaysafeError? Error { get; set; }

    /// <summary>The unique identifier for the refund transaction</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The merchant reference number created by the merchant and submitted as part of the request</summary>
    [JsonProperty("merchantRefNum")]
    public string? MerchantRefNum { get; set; }

    /// <summary>The amount of the request, in minor units</summary>
    [JsonProperty("amount")]
    public long? Amount { get; set; }

    /// <summary>Indicates whether duplicate transaction checking was applied</summary>
    [JsonProperty("dupCheck")]
    public bool? DupCheck { get; set; }

    /// <summary>Split payment details for the refund</summary>
    [JsonProperty("splitpay")]
    public List<Splitpay>? Splitpay { get; set; }

    [JsonProperty("paymentType")]
    public string? PaymentType { get; set; }

    [JsonProperty("currencyCode")]
    public string? CurrencyCode { get; set; }

    /// <summary>The date and time of the transaction</summary>
    [JsonProperty("txnTime")]
    public string? TxnTime { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>The reconciliation ID returned by the gateway</summary>
    [JsonProperty("gatewayReconciliationId")]
    public string? GatewayReconciliationId { get; set; }

    /// <summary>The date and time the refund response was last updated</summary>
    [JsonProperty("updatedTime")]
    public string? UpdatedTime { get; set; }

    /// <summary>The date and time of the last status change</summary>
    [JsonProperty("statusTime")]
    public string? StatusTime { get; set; }

    /// <summary>Indicates whether the refund was processed in live mode</summary>
    [JsonProperty("liveMode")]
    public bool? LiveMode { get; set; }

    /// <summary>Read only raw response from the acquirer or PSP.</summary>
    [JsonProperty("gatewayResponse")]
    public GatewayResponse? GatewayResponse { get; set; }

    /// <summary>The source of the refund</summary>
    [JsonProperty("source")]
    public string? Source { get; set; }

    /// <summary>The child account number if the transaction is processed via a master account</summary>
    [JsonProperty("childAccountNum")]
    public string? ChildAccountNum { get; set; }

    /// <summary>List of risk-related reason codes</summary>
    [JsonProperty("riskReasonCode")]
    public List<long>? RiskReasonCode { get; set; }
}

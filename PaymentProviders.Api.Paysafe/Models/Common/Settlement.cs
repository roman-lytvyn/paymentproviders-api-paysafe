using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>Represents the details of a settlement transaction, including payment type, amount available for refund, transaction time, status and other related fields.</summary>
public class Settlement
{
    /// <summary>This is the ID returned in the response. This ID can be used for future associated request.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>This is the merchant reference number created by the merchant and submitted as part of the request. It must be unique for each request.</summary>
    [JsonProperty("merchantRefNum")]
    public string? MerchantRefNum { get; set; }

    /// <summary>This is the amount of the request, in minor units.For example, to process US $10.99, this value should be 1099. Maximum: 99999999999</summary>
    [JsonProperty("amount")]
    public long? Amount { get; set; }

    /// <summary>This validates that this request is not a duplicate. A request is considered a duplicate if the merchantRefNum has already been used in a previous request within the past 90 days. Note: This value defaults to true</summary>
    [JsonProperty("dupCheck")]
    public bool? DupCheck { get; set; }

    /// <summary>Get splitpay</summary>
    [JsonProperty("splitpay")]
    public List<Splitpay>? Splitpay { get; set; }

    /// <summary>Contains information about your airline travel. Note: This object is only for Airline Merchants. Note: This field has to be passed only in case of card transactions.</summary>
    [JsonProperty("airlineTravelDetails")]
    public AirlineTravelDetails? AirlineTravelDetails { get; set; }

    /// <summary>Contains information about your cruise line travel. Note: This object is only for Cruise line Merchants. Note: This field has to be passed only in case of card transactions.</summary>
    [JsonProperty("cruiselineTravelDetails")]
    public CruiselineTravelDetails? CruiselineTravelDetails { get; set; }

    /// <summary>Contains information about lodging details. Note: This object is only for Lodging Merchants. Note: This field has to be passed only in case of card transactions.</summary>
    [JsonProperty("lodgingDetails")]
    public LodgingDetails? LodgingDetails { get; set; }

    /// <summary>Contains information about your car rental. Note: This object is only for Car rental Merchants. Note: This field has to be passed only in case of card transactions.</summary>
    [JsonProperty("carRentalDetails")]
    public CarRentalDetails? CarRentalDetails { get; set; }

    [JsonProperty("paymentType")]
    public string? PaymentType { get; set; }

    /// <summary>This is the remaining amount of the refund, in minor units.99. Maximum: 99999999999</summary>
    [JsonProperty("availableToRefund")]
    public long? AvailableToRefund { get; set; }

    /// <summary>This is the child merchant account number. It is returned only if the transaction was processed via a master account.</summary>
    [JsonProperty("childAccountNum")]
    public string? ChildAccountNum { get; set; }

    /// <summary>This is the date and time the request was processed. For example: 2014-01-26T10:32:28Z</summary>
    [JsonProperty("txnTime")]
    public string? TxnTime { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>An array of integers is returned, displaying the detailed Risk reason codes if your transaction was declined. It is returned only if your account is configured accordingly.</summary>
    [JsonProperty("riskReasonCode")]
    public List<long>? RiskReasonCode { get; set; }

    /// <summary>Read only raw response from the acquirer or PSP.</summary>
    [JsonProperty("gatewayResponse")]
    public GatewayResponse? GatewayResponse { get; set; }

    /// <summary>It is the id which is common between paysafe and payment serivce provider.</summary>
    [JsonProperty("gatewayReconciliationId")]
    public string? GatewayReconciliationId { get; set; }

    /// <summary>This flag indicates the envrionment. - true - Production - false - Non-Production</summary>
    [JsonProperty("liveMode")]
    public bool? LiveMode { get; set; }

    /// <summary>ISO 8601 format (UTC). This is the date and time the resource was last updated.</summary>
    [JsonProperty("updatedTime")]
    public string? UpdatedTime { get; set; }

    /// <summary>ISO 8601 format (UTC). This is the date and time the resource was last updated.</summary>
    [JsonProperty("statusTime")]
    public string? StatusTime { get; set; }

    /// <summary>Details of the error.</summary>
    [JsonProperty("error")]
    public PaysafePaysafeError? Error { get; set; }
}

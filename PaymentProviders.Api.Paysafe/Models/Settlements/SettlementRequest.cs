using System.Collections.Generic;
using Newtonsoft.Json;
using PaymentProviders.Api.Paysafe.Transport;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>A Settlement request allows you to settle a previous authorization that was not settled in the original Purchase request (i.e., where settleWithAuth was set to false). A regular Settlement, where the initial request was an Authorization that is to be settled. A Settlement that is split into multiple merchant accounts. This is applicable for those merchants whose accounts are configured to do so. A Settlement for the authorization with the full airline travel details for the AIRLINE Merchants.</summary>
public class SettlementRequest
{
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

    [JsonProperty("additionalParameters", ItemConverterType = typeof(FlexibleStringConverter))]
    public List<string>? AdditionalParameters { get; set; }
}

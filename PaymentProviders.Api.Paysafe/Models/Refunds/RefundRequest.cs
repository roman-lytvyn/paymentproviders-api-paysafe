using System.Collections.Generic;
using Newtonsoft.Json;
using PaymentProviders.Api.Paysafe.Transport;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>Represents a refund request.</summary>
public class RefundRequest
{
    /// <summary>The merchant reference number created by the merchant and submitted as part of the request. It must be unique for each request</summary>
    [JsonProperty("merchantRefNum")]
    public string? MerchantRefNum { get; set; }

    /// <summary>The amount to refund in minor units (e.g., $10.99 = 1099)</summary>
    [JsonProperty("amount")]
    public long? Amount { get; set; }

    /// <summary>Validates that this request is not a duplicate</summary>
    [JsonProperty("dupCheck")]
    public bool? DupCheck { get; set; }

    /// <summary>This is the account identifier to which the refund will be sent. It is only used today for PaysafeCard. The merchant may pass either the PaysafeCard Account ID of the account to which the refund should be made, or the email address that is registered against the customer’s PaysafeCard account.</summary>
    [JsonProperty("customerAccountId")]
    public string? CustomerAccountId { get; set; }

    /// <summary>Split payment details for the refund</summary>
    [JsonProperty("splitpay")]
    public List<Splitpay>? Splitpay { get; set; }

    [JsonProperty("additionalParameters", ItemConverterType = typeof(FlexibleStringConverter))]
    public List<string>? AdditionalParameters { get; set; }
}

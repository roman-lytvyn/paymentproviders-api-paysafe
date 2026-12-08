using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>SingleUseCustomerTokenRequest</summary>
public class SingleUseCustomerTokenRequest
{
    /// <summary>This is the merchant reference number created by the merchant and submitted as part of the request. It must be unique for each request.</summary>
    [JsonProperty("merchantRefNum")]
    public string? MerchantRefNum { get; set; }

    /// <summary>This specifies the payment type for which you are creating the single-use token.</summary>
    [JsonProperty("paymentType")]
    public List<string>? PaymentType { get; set; }

    [JsonProperty("additionalParameters")]
    public List<dynamic>? AdditionalParameters { get; set; }
}

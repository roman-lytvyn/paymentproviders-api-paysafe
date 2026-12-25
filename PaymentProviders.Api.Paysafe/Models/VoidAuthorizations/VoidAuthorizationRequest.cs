using System.Collections.Generic;
using Newtonsoft.Json;
using PaymentProviders.Api.Paysafe.Transport;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>These are internal details to be passed in the void authorization request.</summary>
public class VoidAuthorizationRequest
{
    /// <summary>This is the merchant reference number created by the merchant and submitted as part of the request. It must be unique for each request.</summary>
    [JsonProperty("merchantRefNum")]
    public string? MerchantRefNum { get; set; }

    /// <summary>This is the amount of the request, in minor units. For example, to process US $10.99, this value should be 1099. Maximum: 99999999999</summary>
    [JsonProperty("amount")]
    public long? Amount { get; set; }

    [JsonProperty("additionalParameters", ItemConverterType = typeof(FlexibleStringConverter))]
    public List<string>? AdditionalParameters { get; set; }
}

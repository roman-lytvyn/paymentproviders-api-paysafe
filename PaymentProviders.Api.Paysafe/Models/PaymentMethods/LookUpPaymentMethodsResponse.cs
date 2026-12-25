using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>The response returned by /v1/paymentmethods endpoint.</summary>
public class LookUpPaymentMethodsResponse
{
    [JsonProperty("paymentMethods")]
    public List<PaymentMethod>? PaymentMethods { get; set; }
}

using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>PaymentHandleList</summary>
public class PaymentHandleList
{
    [JsonProperty("paymentHandles")]
    public List<PaymentHandle>? PaymentHandles { get; set; }

    /// <summary>Contains meta info for the pagination APIs</summary>
    [JsonProperty("meta")]
    public Meta? Meta { get; set; }
}

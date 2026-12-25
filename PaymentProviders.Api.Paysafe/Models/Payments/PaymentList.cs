using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>PaymentList</summary>
public class PaymentList
{
    [JsonProperty("payments")]
    public List<Payment>? Payments { get; set; }

    /// <summary>Contains meta info for the pagination APIs</summary>
    [JsonProperty("meta")]
    public Meta? Meta { get; set; }
}

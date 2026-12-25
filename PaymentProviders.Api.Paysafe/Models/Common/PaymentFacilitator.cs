using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>Contains informaion regarding the Payment facilitator</summary>
public class PaymentFacilitator
{
    /// <summary>Contains information for Payment facilitator sub-merchant.</summary>
    [JsonProperty("subMerchant")]
    public SubMerchant? SubMerchant { get; set; }
}

using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>Acquirer data is additional information about your card acquirer. This is applicable only when you are using Worldpay (VAN) as your acquirer for authorizations. Contact your account manager for more information.</summary>
public class AcquirerData
{
    /// <summary>Code for your card acquirer</summary>
    [JsonProperty("code")]
    public string? Code { get; set; }

    /// <summary>Discretionary Data consists of three user-defined data fields containing additional information about your card acquirer.</summary>
    [JsonProperty("discretionaryData")]
    public DiscretionaryData? DiscretionaryData { get; set; }
}

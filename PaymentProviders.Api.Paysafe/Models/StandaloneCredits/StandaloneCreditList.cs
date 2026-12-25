using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>StandaloneCreditList</summary>
public class StandaloneCreditList
{
    [JsonProperty("standaloneCredits")]
    public List<StandaloneCredit>? StandaloneCredits { get; set; }

    /// <summary>Contains meta info for the pagination APIs</summary>
    [JsonProperty("meta")]
    public Meta? Meta { get; set; }
}

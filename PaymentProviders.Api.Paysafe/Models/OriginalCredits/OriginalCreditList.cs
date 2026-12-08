using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>OriginalCreditList</summary>
public class OriginalCreditList
{
    [JsonProperty("originalCredits")]
    public List<OriginalCredit>? OriginalCredits { get; set; }

    /// <summary>Contains meta info for the pagination APIs</summary>
    [JsonProperty("meta")]
    public Meta? Meta { get; set; }
}

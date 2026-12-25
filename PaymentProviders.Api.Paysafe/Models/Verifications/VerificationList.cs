using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>VerificationList</summary>
public class VerificationList
{
    [JsonProperty("verifications")]
    public List<Verification>? Verifications { get; set; }

    /// <summary>Contains meta info for the pagination APIs</summary>
    [JsonProperty("meta")]
    public Meta? Meta { get; set; }
}

using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>These are internal details of the void authorization response.</summary>
public class VoidAuthorizationsList
{
    [JsonProperty("voidAuths")]
    public List<VoidAuthorization>? VoidAuths { get; set; }

    /// <summary>Contains meta info for the pagination APIs</summary>
    [JsonProperty("meta")]
    public Meta? Meta { get; set; }
}

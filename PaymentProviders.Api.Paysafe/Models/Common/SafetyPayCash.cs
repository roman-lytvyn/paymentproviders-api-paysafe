using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>SafetyPayCash.</summary>
public class SafetyPayCash
{
    [JsonProperty("countryCode")]
    public string? CountryCode { get; set; }

    /// <summary>Get bankNameCodes</summary>
    [JsonProperty("bankNameCodes")]
    public List<string>? BankNameCodes { get; set; }
}

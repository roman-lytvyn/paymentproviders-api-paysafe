using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>Customer's date of birth information</summary>
public class DateOfBirth
{
    /// <summary>Day of birth</summary>
    [JsonProperty("day")]
    public long? Day { get; set; }

    /// <summary>Month of birth</summary>
    [JsonProperty("month")]
    public long? Month { get; set; }

    /// <summary>Year of birth</summary>
    [JsonProperty("year")]
    public long? Year { get; set; }
}

using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>Parameters for financing plans supported for certain merchant configurations. Include this element only when instructed to do so by your account manager. Note: Not all processing gateways support this parameter.</summary>
public class AccordD
{
    [JsonProperty("financingType")]
    public string? FinancingType { get; set; }

    /// <summary>This is the plan number for this financing transaction.</summary>
    [JsonProperty("plan")]
    public string? Plan { get; set; }

    /// <summary>This is the grace period, in months, associated with deferred payment transactions.</summary>
    [JsonProperty("gracePeriod")]
    public long? GracePeriod { get; set; }

    /// <summary>This is the number of payments, in months, for equal payment transactions.</summary>
    [JsonProperty("term")]
    public long? Term { get; set; }
}

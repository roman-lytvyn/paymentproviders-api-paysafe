using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>StandaloneCreditUpdateRequest</summary>
public class StandaloneCreditUpdateRequest
{
    /// <summary>This is the merchant reference number created by the merchant and submitted as part of the request.</summary>
    [JsonProperty("merchantRefNum")]
    public string? MerchantRefNum { get; set; }

    /// <summary>Details of the interac E-Transfer used for the transaction.</summary>
    [JsonProperty("interacEtransfer")]
    public Interac? InteracEtransfer { get; set; }
}

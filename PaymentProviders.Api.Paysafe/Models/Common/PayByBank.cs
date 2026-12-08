using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>This object should be used only for pay by bank transactions.</summary>
public class PayByBank
{
    /// <summary>This is your identifier for your consumer and must be unique per consumer</summary>
    [JsonProperty("consumerId")]
    public string? ConsumerId { get; set; }

    /// <summary>Paysafe's unique identifier for your consumer</summary>
    [JsonProperty("registrationId")]
    public string? RegistrationId { get; set; }

    [JsonProperty("scheme")]
    public string? Scheme { get; set; }

    /// <summary>This is an array containing a list of bank accounts that the consumer has linked in order to make Pay by Bank payments, along with additional information about those accounts</summary>
    [JsonProperty("ach")]
    public PayByBankAch? Ach { get; set; }
}

using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>Venmo.</summary>
public class Venmo
{
    /// <summary>This is your identifier for your consumer and must be unique per consumer. We store this after your first successful Venmo transaction for a given consumer (during this first transaction the consumer agrees to link their Venmo wallet for future transactions). When you subsequently send in the same consumerId, we debit the consumer's wallet directly without the consumer having to agree to each transaction</summary>
    [JsonProperty("consumerId")]
    public string? ConsumerId { get; set; }

    /// <summary>You can set up multiple accounts with Braintree, and each account can settle funds into a different bank account. This parameter therefore allows you to control which of your bank accounts is used to receive settlement. This only applies to pay-ins and not payouts. If you pass it for payouts the value will be ignored. If not supplied for pay-ins, your default Braintree account will be used</summary>
    [JsonProperty("merchantAccountId")]
    public string? MerchantAccountId { get; set; }

    /// <summary>You can set up multiple profiles with Braintree, where each profile shows the consumer a different logo and description during checkout on the Venmo app, and on the Venmo statement. This parameter therefore allows you to vary the consumer experience (for example, if you have multiple brands, you can display a different logo for each). This only applies to pay-ins and not payouts. If you pass it for payouts the value will be ignored. If not supplied for pay-ins, your default profile will be used</summary>
    [JsonProperty("profileId")]
    public string? ProfileId { get; set; }
}

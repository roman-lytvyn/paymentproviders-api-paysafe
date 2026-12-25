using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>Information about the Cruise line Ticket Number and if the ticket is restricted. Required during settlement. Note: This object is only for Cruise line Merchants.</summary>
public class CruiselineTicket
{
    /// <summary>Cruise ticket number. Required during settlement</summary>
    [JsonProperty("ticketNumber")]
    public string? TicketNumber { get; set; }

    /// <summary>Indicates whether this ticket is non-refundable. false - No restriction (default), true - Restricted (non-refundable) ticket. Required during settlement request for integration with TSYS processor</summary>
    [JsonProperty("isRestrictedTicket")]
    public bool? IsRestrictedTicket { get; set; }
}

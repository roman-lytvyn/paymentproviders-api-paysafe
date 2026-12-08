using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>Information about the Airline Ticket Number and if the ticket is restricted.</summary>
public class AirlineTicket
{
    /// <summary>Airline ticket number</summary>
    [JsonProperty("ticketNumber")]
    public string? TicketNumber { get; set; }

    /// <summary>Indicates whether this ticket is non-refundable. false - No restriction (default), true - Restricted (non-refundable) ticket</summary>
    [JsonProperty("isRestrictedTicket")]
    public bool? IsRestrictedTicket { get; set; }

    /// <summary>City where the ticket was issued</summary>
    [JsonProperty("cityOfTicketIssuing")]
    public string? CityOfTicketIssuing { get; set; }

    [JsonProperty("ticketDeliveryMethod")]
    public string? TicketDeliveryMethod { get; set; }

    /// <summary>Specifies whether the purchaser is the ticket holder or agency</summary>
    [JsonProperty("isAgencyCard")]
    public bool? IsAgencyCard { get; set; }

    /// <summary>Ticket's issue date. Date format YYYY-MM-DD, ISO 8601, e.g., 2021-01-26</summary>
    [JsonProperty("ticketIssueDate")]
    public string? TicketIssueDate { get; set; }

    /// <summary>Price for one ticket</summary>
    [JsonProperty("ticketPrice")]
    public decimal? TicketPrice { get; set; }

    /// <summary>The number of the passengers which tickets are with the same PNR. Required during settlement request with TSYS processor</summary>
    [JsonProperty("numberOfPax")]
    public long? NumberOfPax { get; set; }
}

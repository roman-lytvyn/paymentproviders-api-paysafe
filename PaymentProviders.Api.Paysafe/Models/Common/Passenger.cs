using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>Passenger information.</summary>
public class Passenger
{
    /// <summary>Identifies the ticket for this passenger only</summary>
    [JsonProperty("ticketNumber")]
    public string? TicketNumber { get; set; }

    /// <summary>Passenger's first name</summary>
    [JsonProperty("firstName")]
    public string? FirstName { get; set; }

    /// <summary>Passenger's last name</summary>
    [JsonProperty("lastName")]
    public string? LastName { get; set; }

    /// <summary>Passenger's phone number</summary>
    [JsonProperty("phoneNumber")]
    public string? PhoneNumber { get; set; }

    /// <summary>Code that identifies a type of passenger. For example 'INF' which indicates a child traveling on parent's lap</summary>
    [JsonProperty("passengerCode")]
    public string? PassengerCode { get; set; }

    [JsonProperty("gender")]
    public string? Gender { get; set; }
}

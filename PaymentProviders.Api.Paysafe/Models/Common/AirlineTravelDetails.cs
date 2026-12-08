using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>Contains information about your airline travel. Note: This object is only for Airline Merchants. Note: This field has to be passed only in case of card transactions.</summary>
public class AirlineTravelDetails
{
    /// <summary>The airline company uses the passengerNameRecord as a reservation number</summary>
    [JsonProperty("passengerNameRecord")]
    public string? PassengerNameRecord { get; set; }

    /// <summary>Name of the passenger to whom the ticket was issued</summary>
    [JsonProperty("passengerName")]
    public string? PassengerName { get; set; }

    /// <summary>Date of passenger's departure. Date format YYYY-MM-DD, ISO 8601 expected. For example 2022-12-20</summary>
    [JsonProperty("departureDate")]
    public string? DepartureDate { get; set; }

    /// <summary>Origin airport code (IATA Airport Code)</summary>
    [JsonProperty("origin")]
    public string? Origin { get; set; }

    [JsonProperty("computerizedReservationSystem")]
    public string? ComputerizedReservationSystem { get; set; }

    /// <summary>Additional booking reference information</summary>
    [JsonProperty("additionalBookingReference")]
    public string? AdditionalBookingReference { get; set; }

    /// <summary>Total fare amount in minor units</summary>
    [JsonProperty("totalFare")]
    public long? TotalFare { get; set; }

    /// <summary>Total fee amount in minor units</summary>
    [JsonProperty("totalFee")]
    public long? TotalFee { get; set; }

    /// <summary>Total taxes amount in minor units</summary>
    [JsonProperty("totalTaxes")]
    public long? TotalTaxes { get; set; }

    /// <summary>Information about the Airline Ticket Number and if the ticket is restricted.</summary>
    [JsonProperty("ticket")]
    public AirlineTicket? Ticket { get; set; }

    /// <summary>A grouping of up to ten airline travel passengers.</summary>
    [JsonProperty("passengers")]
    public Passengers? Passengers { get; set; }

    /// <summary>Contains the code that the cardholder supplied to the card acceptor</summary>
    [JsonProperty("customerReferenceNumber")]
    public string? CustomerReferenceNumber { get; set; }

    /// <summary>Information about the travel agency if the ticket was issued by a travel agency.</summary>
    [JsonProperty("travelAgency")]
    public TravelAgency? TravelAgency { get; set; }

    /// <summary>A grouping of four separate trip segments. Each leg contains detailed itinerary information.</summary>
    [JsonProperty("tripLegs")]
    public AirlineTripLegs? TripLegs { get; set; }
}

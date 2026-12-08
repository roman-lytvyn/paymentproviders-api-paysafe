using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>Contains information about your cruise line travel. Note: This object is only for Cruise line Merchants. Note: This field has to be passed only in case of card transactions.</summary>
public class CruiselineTravelDetails
{
    /// <summary>The ship name booked for the cruise. * Required during settlement request with AMEX for integration with TSYS processor</summary>
    [JsonProperty("cruiseShipName")]
    public string? CruiseShipName { get; set; }

    /// <summary>Name of the passenger to whom the ticket was issued. * Required during authorization request with AMEX for integration or TSYS processor * Required during settlement request with Visa or Mastercard for integration with TSYS processor</summary>
    [JsonProperty("passengerName")]
    public string? PassengerName { get; set; }

    /// <summary>Date of passenger's departure. Date format = YYYY-MM-DD, ISO 8601 expected. * Required during authorization request with AMEX for integration with TSYS processor * Required during settlement request for integration with TSYS processor _UTC Date Format_</summary>
    [JsonProperty("departureDate")]
    public string? DepartureDate { get; set; }

    /// <summary>Date of passenger's return. Date format = YYYY-MM-DD, ISO 8601 expected. * Required during settlement request with AMEX for integration with TSYS processor _UTC Date Format_</summary>
    [JsonProperty("returnDate")]
    public string? ReturnDate { get; set; }

    /// <summary>This field contains the country code of the cruise location. See Country Codes. * Required during settlement request with AMEX for integration with TSYS processor</summary>
    [JsonProperty("country")]
    public string? Country { get; set; }

    /// <summary>The region code that corresponds to the state, province, or other country subdivision of the cruise location. See Province Codes or State Codes for Canada or the United States. * Required during settlement request with AMEX for integration with TSYS processor</summary>
    [JsonProperty("state")]
    public string? State { get; set; }

    /// <summary>Departure City where the trip originates. * Required for AMEX in case of integration with TSYS processor</summary>
    [JsonProperty("originCity")]
    public string? OriginCity { get; set; }

    /// <summary>Total cost of the cruise. For onboard purchases or transactions occurring during cruise travel, this field must be zero filled. * Required during settlement request with AMEX for integration with TSYS processor</summary>
    [JsonProperty("roomRate")]
    public decimal? RoomRate { get; set; }

    [JsonProperty("travelPackageApplication")]
    public string? TravelPackageApplication { get; set; }

    /// <summary>Information about the Cruise line Ticket Number and if the ticket is restricted. Required during settlement. Note: This object is only for Cruise line Merchants.</summary>
    [JsonProperty("ticket")]
    public CruiselineTicket? Ticket { get; set; }

    /// <summary>A grouping of up to ten airline travel passengers.</summary>
    [JsonProperty("passengers")]
    public Passengers? Passengers { get; set; }

    /// <summary>A grouping of up to four cruise line legs. Each leg provides detailed itinerary data. Note: This object is only for Cruise line Merchants.</summary>
    [JsonProperty("tripLegs")]
    public CruiselineTripLegs? TripLegs { get; set; }
}

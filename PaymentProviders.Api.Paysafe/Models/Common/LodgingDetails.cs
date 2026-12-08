using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>Contains information about lodging details. Note: This object is only for Lodging Merchants. Note: This field has to be passed only in case of card transactions.</summary>
public class LodgingDetails
{
    /// <summary>The card acceptor’s internal invoice or billing ID reference number. Required during settlement</summary>
    [JsonProperty("hotelFolioNumber")]
    public string? HotelFolioNumber { get; set; }

    /// <summary>The arrival date. Date format = YYYY-MM-DD, ISO 8601 expected. For example 2023-12-20. * Required during settlement.</summary>
    [JsonProperty("checkInDate")]
    public string? CheckInDate { get; set; }

    /// <summary>The departure date. Date format = YYYY-MM-DD, ISO 8601 expected. For example 2023-12-20. * Required during settlement.</summary>
    [JsonProperty("checkOutDate")]
    public string? CheckOutDate { get; set; }

    /// <summary>Merchant phone number that the cardholder may call for service. Allowed numeric characters only. * Required during settlement request with Visa or Mastercard for integration with TSYS processor</summary>
    [JsonProperty("customerServicePhone")]
    public string? CustomerServicePhone { get; set; }

    /// <summary>The lodging property location's phone number. Allowed numeric characters only. * Required during settlement requests with Mastercard for integration with TSYS processor</summary>
    [JsonProperty("propertyLocalPhone")]
    public string? PropertyLocalPhone { get; set; }

    /// <summary>Indicates if the reservation includes additional ancillary charges.</summary>
    [JsonProperty("extraCharges")]
    public List<string>? ExtraCharges { get; set; }

    /// <summary>The nightly rate for one room at the lodging property. * Required during settlement request with Amex for integration with TSYS processor</summary>
    [JsonProperty("roomRate")]
    public long? RoomRate { get; set; }

    [JsonProperty("programCode")]
    public string? ProgramCode { get; set; }

    /// <summary>The total number of nights the room is booked for. * Required during authorization request with Visa for integration with TSYS processor * Required during settlement request with Amex for integration with TSYS processor</summary>
    [JsonProperty("numberOfNights")]
    public long? NumberOfNights { get; set; }

    /// <summary>Identifies that the facility complies with the Hotel and Motel Fire Safety Act of 1990. Possible values: - true - false</summary>
    [JsonProperty("isFireSafetyActCompliant")]
    public bool? IsFireSafetyActCompliant { get; set; }
}

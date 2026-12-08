using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>Contains information about your car rental. Note: This object is only for Car rental Merchants. Note: This field has to be passed only in case of card transactions.</summary>
public class CarRentalDetails
{
    /// <summary>The rental agreement number for the car rental. Required during settlement</summary>
    [JsonProperty("rentalAgreementNumber")]
    public string? RentalAgreementNumber { get; set; }

    /// <summary>The name of the person renting the car. Required during settlement request with Mastercard or Amex for integration with TSYS processor</summary>
    [JsonProperty("renterName")]
    public string? RenterName { get; set; }

    /// <summary>The total number of days the car is rented for. Required during authorization request for integration with TSYS processor</summary>
    [JsonProperty("rentalDays")]
    public long? RentalDays { get; set; }

    /// <summary>Indicates if the customer didn't check in for their booking. true if the customer didn't check in, false if the customer checked in</summary>
    [JsonProperty("noShow")]
    public bool? NoShow { get; set; }

    /// <summary>Indicates if the reservation includes additional ancillary charges</summary>
    [JsonProperty("extraCharges")]
    public List<string>? ExtraCharges { get; set; }

    /// <summary>Customer service phone number</summary>
    [JsonProperty("customerServicePhone")]
    public string? CustomerServicePhone { get; set; }

    /// <summary>Contains return details information for car rental. Note: This object is only for Car Rental Merchants.</summary>
    [JsonProperty("returnDetails")]
    public CarRentalReturnDetails? ReturnDetails { get; set; }

    /// <summary>Contains pickup details information for car rental. Note: This object is only for Car Rental Merchants.</summary>
    [JsonProperty("pickupDetails")]
    public CarRentalPickupDetails? PickupDetails { get; set; }

    [JsonProperty("vehicleClass")]
    public string? VehicleClass { get; set; }
}

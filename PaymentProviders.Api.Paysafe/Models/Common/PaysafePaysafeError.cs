using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>Details of the error.</summary>
public class PaysafePaysafeError
{
    /// <summary>The error code. Also shown in the X-Application-Status-Code response header.</summary>
    [JsonProperty("code")]
    public string? Code { get; set; }

    /// <summary>A description of the error.</summary>
    [JsonProperty("message")]
    public string? Message { get; set; }

    /// <summary>Details of any parameter value errors</summary>
    [JsonProperty("details")]
    public List<string>? Details { get; set; }

    /// <summary>If applicable, this is a list of fields that have issues</summary>
    [JsonProperty("fieldErrors")]
    public List<FieldError>? FieldErrors { get; set; }

    /// <summary>This is an optional field that provides additional data in case of a reject.</summary>
    [JsonProperty("additionalDetails")]
    public List<AdditionalDetail>? AdditionalDetails { get; set; }
}

using Newtonsoft.Json;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>Contains meta info for the pagination APIs</summary>
public class Meta
{
    /// <summary>This is the number of records returned in the lookup</summary>
    [JsonProperty("numberOfRecords")]
    public long? NumberOfRecords { get; set; }

    /// <summary>This is the number of records returned per page</summary>
    [JsonProperty("limit")]
    public long? Limit { get; set; }

    /// <summary>This is the page of records on which the lookup starts</summary>
    [JsonProperty("page")]
    public long? Page { get; set; }
}

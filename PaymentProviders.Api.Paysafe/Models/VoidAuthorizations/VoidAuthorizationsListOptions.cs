using System.Collections.Generic;
using PaymentProviders.Api.Paysafe.Transport;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>Optional query parameters of <c>VoidAuthorizations.ListAsync</c>.</summary>
public class VoidAuthorizationsListOptions
{
    public string? MerchantRefNum { get; set; }

    public string? StartDate { get; set; }

    public string? EndDate { get; set; }

    public long? Limit { get; set; }

    public long? Offset { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        PaysafeQuery.From(null)
            .Add("merchantRefNum", MerchantRefNum)
            .Add("startDate", StartDate)
            .Add("endDate", EndDate)
            .Add("limit", Limit)
            .Add("offset", Offset)
            .Values;
}

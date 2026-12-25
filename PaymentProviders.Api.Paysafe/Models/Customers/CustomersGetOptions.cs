using System.Collections.Generic;
using PaymentProviders.Api.Paysafe.Transport;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>Optional query parameters of <c>Customers.GetAsync</c>.</summary>
public class CustomersGetOptions
{
    public string? Fields { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        PaysafeQuery.From(null)
            .Add("fields", Fields)
            .Values;
}

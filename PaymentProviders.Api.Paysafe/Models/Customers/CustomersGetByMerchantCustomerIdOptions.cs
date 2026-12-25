using System.Collections.Generic;
using PaymentProviders.Api.Paysafe.Transport;

namespace PaymentProviders.Api.Paysafe.Models;

/// <summary>Optional query parameters of <c>Customers.GetByMerchantCustomerIdAsync</c>.</summary>
public class CustomersGetByMerchantCustomerIdOptions
{
    public string? MerchantCustomerId { get; set; }

    public string? Fields { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        PaysafeQuery.From(null)
            .Add("merchantCustomerId", MerchantCustomerId)
            .Add("fields", Fields)
            .Values;
}

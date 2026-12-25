using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Paysafe.Models;
using PaymentProviders.Api.Paysafe.Transport;

namespace PaymentProviders.Api.Paysafe.Services;

public sealed partial class PaymentMethodsService
{
    private readonly PaysafeTransport _transport;

    internal PaymentMethodsService(PaysafeTransport transport) => _transport = transport;

    /// <summary>Lookup (PaymentMethods).</summary>
    public Task<PaysafeResponse<LookUpPaymentMethodsResponse>> LookupAsync(string currencyCode, PaysafeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentMethodsApi.Lookup(PaysafeQuery.From(null).Add("currencyCode", currencyCode).Values, _transport.Headers(requestOptions), cancellationToken));
}

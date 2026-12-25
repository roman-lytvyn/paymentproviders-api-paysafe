using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Paysafe.Models;
using PaymentProviders.Api.Paysafe.Transport;

namespace PaymentProviders.Api.Paysafe.Services;

public sealed partial class MandatesService
{
    private readonly PaysafeTransport _transport;

    internal MandatesService(PaysafeTransport transport) => _transport = transport;

    /// <summary>Create (Mandates).</summary>
    public Task<PaysafeResponse<Mandate>> CreateAsync(string customerId, string paymentHandleId, Mandate request, PaysafeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.MandatesApi.Create(customerId, paymentHandleId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Get (Mandates).</summary>
    public Task<PaysafeResponse<Mandate>> GetAsync(string customerId, string paymentHandleId, string mandateId, PaysafeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.MandatesApi.Get(customerId, paymentHandleId, mandateId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Cancel (Mandates).</summary>
    public Task<PaysafeResponse<Mandate>> CancelAsync(string customerId, string paymentHandleId, string mandateId, Mandate request, PaysafeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.MandatesApi.Cancel(customerId, paymentHandleId, mandateId, request, _transport.Headers(requestOptions), cancellationToken));
}

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Paysafe.Models;
using PaymentProviders.Api.Paysafe.Transport;

namespace PaymentProviders.Api.Paysafe.Services;

public sealed partial class PaymentHandlesService
{
    private readonly PaysafeTransport _transport;

    internal PaymentHandlesService(PaysafeTransport transport) => _transport = transport;

    /// <summary>List (PaymentHandles).</summary>
    public Task<PaysafeResponse<PaymentHandleList>> ListAsync(PaymentHandlesListOptions? options = null, PaysafeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentHandlesApi.List(PaysafeQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Create (PaymentHandles).</summary>
    public Task<PaysafeResponse<PaymentHandle>> CreateAsync(PaymentHandleRequest request, PaysafeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentHandlesApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Get (PaymentHandles).</summary>
    public Task<PaysafeResponse<PaymentHandle>> GetAsync(string paymentHandleId, PaysafeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentHandlesApi.Get(paymentHandleId, _transport.Headers(requestOptions), cancellationToken));
}

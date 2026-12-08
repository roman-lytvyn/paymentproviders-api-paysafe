using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Paysafe.Models;
using PaymentProviders.Api.Paysafe.Transport;

namespace PaymentProviders.Api.Paysafe.Services;

public sealed partial class PaymentsService
{
    private readonly PaysafeTransport _transport;

    internal PaymentsService(PaysafeTransport transport) => _transport = transport;

    /// <summary>List (Payments).</summary>
    public Task<PaysafeResponse<PaymentList>> ListAsync(PaymentsListOptions? options = null, PaysafeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentsApi.List(PaysafeQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Create (Payments).</summary>
    public Task<PaysafeResponse<Payment>> CreateAsync(PaymentRequest request, PaysafeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentsApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Get (Payments).</summary>
    public Task<PaysafeResponse<Payment>> GetAsync(string paymentId, PaysafeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentsApi.Get(paymentId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Cancel (Payments).</summary>
    public Task<PaysafeResponse<CancelResponse>> CancelAsync(string paymentId, CancelRequest request, PaysafeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentsApi.Cancel(paymentId, request, _transport.Headers(requestOptions), cancellationToken));
}

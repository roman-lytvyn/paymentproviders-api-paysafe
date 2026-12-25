using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Paysafe.Models;
using PaymentProviders.Api.Paysafe.Transport;

namespace PaymentProviders.Api.Paysafe.Services;

public sealed partial class RefundsService
{
    private readonly PaysafeTransport _transport;

    internal RefundsService(PaysafeTransport transport) => _transport = transport;

    /// <summary>Create (Refunds).</summary>
    public Task<PaysafeResponse<Refund>> CreateAsync(string settlementId, RefundRequest request, PaysafeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.RefundsApi.Create(settlementId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Get (Refunds).</summary>
    public Task<PaysafeResponse<Refund>> GetAsync(string refundId, PaysafeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.RefundsApi.Get(refundId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Cancel (Refunds).</summary>
    public Task<PaysafeResponse<CancelResponse>> CancelAsync(string refundId, CancelRequest request, PaysafeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.RefundsApi.Cancel(refundId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>List (Refunds).</summary>
    public Task<PaysafeResponse<RefundList>> ListAsync(RefundsListOptions? options = null, PaysafeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.RefundsApi.List(PaysafeQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));
}

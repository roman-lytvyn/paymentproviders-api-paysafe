using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Paysafe.Models;
using PaymentProviders.Api.Paysafe.Transport;

namespace PaymentProviders.Api.Paysafe.Services;

public sealed partial class SettlementsService
{
    private readonly PaysafeTransport _transport;

    internal SettlementsService(PaysafeTransport transport) => _transport = transport;

    /// <summary>Create (Settlements).</summary>
    public Task<PaysafeResponse<Settlement>> CreateAsync(string paymentId, SettlementRequest request, PaysafeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SettlementsApi.Create(paymentId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Get (Settlements).</summary>
    public Task<PaysafeResponse<Settlement>> GetAsync(string settlementId, PaysafeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SettlementsApi.Get(settlementId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Cancel (Settlements).</summary>
    public Task<PaysafeResponse<CancelResponse>> CancelAsync(string settlementId, CancelRequest request, PaysafeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SettlementsApi.Cancel(settlementId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>List (Settlements).</summary>
    public Task<PaysafeResponse<SettlementList>> ListAsync(SettlementsListOptions? options = null, PaysafeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SettlementsApi.List(PaysafeQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));
}

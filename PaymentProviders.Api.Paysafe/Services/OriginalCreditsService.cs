using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Paysafe.Models;
using PaymentProviders.Api.Paysafe.Transport;

namespace PaymentProviders.Api.Paysafe.Services;

public sealed partial class OriginalCreditsService
{
    private readonly PaysafeTransport _transport;

    internal OriginalCreditsService(PaysafeTransport transport) => _transport = transport;

    /// <summary>List (OriginalCredits).</summary>
    public Task<PaysafeResponse<OriginalCreditList>> ListAsync(OriginalCreditsListOptions? options = null, PaysafeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.OriginalCreditsApi.List(PaysafeQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Create (OriginalCredits).</summary>
    public Task<PaysafeResponse<OriginalCredit>> CreateAsync(OriginalCreditRequest request, PaysafeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.OriginalCreditsApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Get (OriginalCredits).</summary>
    public Task<PaysafeResponse<OriginalCredit>> GetAsync(string originalCreditId, PaysafeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.OriginalCreditsApi.Get(originalCreditId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Cancel (OriginalCredits).</summary>
    public Task<PaysafeResponse<CancelResponse>> CancelAsync(string originalCreditId, CancelRequest request, PaysafeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.OriginalCreditsApi.Cancel(originalCreditId, request, _transport.Headers(requestOptions), cancellationToken));
}

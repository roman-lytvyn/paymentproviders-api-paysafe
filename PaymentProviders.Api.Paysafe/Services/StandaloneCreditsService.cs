using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Paysafe.Models;
using PaymentProviders.Api.Paysafe.Transport;

namespace PaymentProviders.Api.Paysafe.Services;

public sealed partial class StandaloneCreditsService
{
    private readonly PaysafeTransport _transport;

    internal StandaloneCreditsService(PaysafeTransport transport) => _transport = transport;

    /// <summary>List (StandaloneCredits).</summary>
    public Task<PaysafeResponse<StandaloneCreditList>> ListAsync(StandaloneCreditsListOptions? options = null, PaysafeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.StandaloneCreditsApi.List(PaysafeQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Create (StandaloneCredits).</summary>
    public Task<PaysafeResponse<StandaloneCredit>> CreateAsync(StandaloneCreditRequest request, PaysafeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.StandaloneCreditsApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Get (StandaloneCredits).</summary>
    public Task<PaysafeResponse<StandaloneCredit>> GetAsync(string standaloneCreditId, PaysafeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.StandaloneCreditsApi.Get(standaloneCreditId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Cancel (StandaloneCredits).</summary>
    public Task<PaysafeResponse<CancelResponse>> CancelAsync(string standaloneCreditId, CancelRequest request, PaysafeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.StandaloneCreditsApi.Cancel(standaloneCreditId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Update (StandaloneCredits).</summary>
    public Task<PaysafeResponse<StandaloneCredit>> UpdateAsync(string standaloneCreditId, StandaloneCreditUpdateRequest request, PaysafeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.StandaloneCreditsApi.Update(standaloneCreditId, request, _transport.Headers(requestOptions), cancellationToken));
}

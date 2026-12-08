using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Paysafe.Models;
using PaymentProviders.Api.Paysafe.Transport;

namespace PaymentProviders.Api.Paysafe.Services;

public sealed partial class VerificationsService
{
    private readonly PaysafeTransport _transport;

    internal VerificationsService(PaysafeTransport transport) => _transport = transport;

    /// <summary>List (Verifications).</summary>
    public Task<PaysafeResponse<VerificationList>> ListAsync(VerificationsListOptions? options = null, PaysafeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.VerificationsApi.List(PaysafeQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Create (Verifications).</summary>
    public Task<PaysafeResponse<Verification>> CreateAsync(VerificationRequest request, PaysafeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.VerificationsApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Get (Verifications).</summary>
    public Task<PaysafeResponse<Verification>> GetAsync(string verificationId, PaysafeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.VerificationsApi.Get(verificationId, _transport.Headers(requestOptions), cancellationToken));
}

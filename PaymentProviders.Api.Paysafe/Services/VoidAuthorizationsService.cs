using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Paysafe.Models;
using PaymentProviders.Api.Paysafe.Transport;

namespace PaymentProviders.Api.Paysafe.Services;

public sealed partial class VoidAuthorizationsService
{
    private readonly PaysafeTransport _transport;

    internal VoidAuthorizationsService(PaysafeTransport transport) => _transport = transport;

    /// <summary>Create (VoidAuthorizations).</summary>
    public Task<PaysafeResponse<VoidAuthorization>> CreateAsync(string paymentId, VoidAuthorizationRequest request, PaysafeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.VoidAuthorizationsApi.Create(paymentId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Get (VoidAuthorizations).</summary>
    public Task<PaysafeResponse<VoidAuthorization>> GetAsync(string voidAuthId, PaysafeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.VoidAuthorizationsApi.Get(voidAuthId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>List (VoidAuthorizations).</summary>
    public Task<PaysafeResponse<VoidAuthorizationsList>> ListAsync(VoidAuthorizationsListOptions? options = null, PaysafeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.VoidAuthorizationsApi.List(PaysafeQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));
}

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Paysafe.Models;
using PaymentProviders.Api.Paysafe.Transport;

namespace PaymentProviders.Api.Paysafe.Services;

public sealed partial class SingleUseCustomerTokensService
{
    private readonly PaysafeTransport _transport;

    internal SingleUseCustomerTokensService(PaysafeTransport transport) => _transport = transport;

    /// <summary>Create (SingleUseCustomerTokens).</summary>
    public Task<PaysafeResponse<SingleUseCustomerToken>> CreateAsync(string customerId, SingleUseCustomerTokenRequest request, PaysafeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SingleUseCustomerTokensApi.Create(customerId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Get (SingleUseCustomerTokens).</summary>
    public Task<PaysafeResponse<SingleUseCustomerToken>> GetAsync(string singleUseCustomerTokenId, PaysafeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SingleUseCustomerTokensApi.Get(singleUseCustomerTokenId, _transport.Headers(requestOptions), cancellationToken));
}

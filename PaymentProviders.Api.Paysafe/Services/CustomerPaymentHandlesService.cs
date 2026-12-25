using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Paysafe.Models;
using PaymentProviders.Api.Paysafe.Transport;

namespace PaymentProviders.Api.Paysafe.Services;

public sealed partial class CustomerPaymentHandlesService
{
    private readonly PaysafeTransport _transport;

    internal CustomerPaymentHandlesService(PaysafeTransport transport) => _transport = transport;

    /// <summary>Create (CustomerPaymentHandles).</summary>
    public Task<PaysafeResponse<CustomerPaymentHandle>> CreateAsync(string customerId, CustomerPaymentHandleRequest request, PaysafeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomerPaymentHandlesApi.Create(customerId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Get (CustomerPaymentHandles).</summary>
    public Task<PaysafeResponse<CustomerPaymentHandle>> GetAsync(string customerId, string paymentHandleId, PaysafeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomerPaymentHandlesApi.Get(customerId, paymentHandleId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Update (CustomerPaymentHandles).</summary>
    public Task<PaysafeResponse<CustomerPaymentHandle>> UpdateAsync(string customerId, string paymentHandleId, CustomerPaymentHandleRequest request, PaysafeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomerPaymentHandlesApi.Update(customerId, paymentHandleId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Delete (CustomerPaymentHandles).</summary>
    public Task<PaysafeResponse> DeleteAsync(string customerId, string paymentHandleId, PaysafeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.CustomerPaymentHandlesApi.Delete(customerId, paymentHandleId, _transport.Headers(requestOptions), cancellationToken));
}

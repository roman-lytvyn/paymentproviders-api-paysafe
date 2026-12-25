using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Paysafe.Models;
using PaymentProviders.Api.Paysafe.Transport;

namespace PaymentProviders.Api.Paysafe.Services;

public sealed partial class CustomersService
{
    private readonly PaysafeTransport _transport;

    internal CustomersService(PaysafeTransport transport) => _transport = transport;

    /// <summary>GetByMerchantCustomerId (Customers).</summary>
    public Task<PaysafeResponse<Customer>> GetByMerchantCustomerIdAsync(CustomersGetByMerchantCustomerIdOptions? options = null, PaysafeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomersApi.GetByMerchantCustomerId(PaysafeQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Create (Customers).</summary>
    public Task<PaysafeResponse<Customer>> CreateAsync(CustomerRequest request, PaysafeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomersApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Get (Customers).</summary>
    public Task<PaysafeResponse<Customer>> GetAsync(string customerId, CustomersGetOptions? options = null, PaysafeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomersApi.Get(customerId, PaysafeQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Update (Customers).</summary>
    public Task<PaysafeResponse<Customer>> UpdateAsync(string customerId, CustomerRequest request, PaysafeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomersApi.Update(customerId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Delete (Customers).</summary>
    public Task<PaysafeResponse> DeleteAsync(string customerId, PaysafeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.CustomersApi.Delete(customerId, _transport.Headers(requestOptions), cancellationToken));
}

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Paysafe.Models;
using PaymentProviders.Api.Paysafe.Transport;

namespace PaymentProviders.Api.Paysafe.Services;

public sealed partial class CustomerAddressesService
{
    private readonly PaysafeTransport _transport;

    internal CustomerAddressesService(PaysafeTransport transport) => _transport = transport;

    /// <summary>Create (CustomerAddresses).</summary>
    public Task<PaysafeResponse<Address>> CreateAsync(string customerId, Address request, PaysafeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomerAddressesApi.Create(customerId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Get (CustomerAddresses).</summary>
    public Task<PaysafeResponse<Address>> GetAsync(string customerId, string addressId, PaysafeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomerAddressesApi.Get(customerId, addressId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Update (CustomerAddresses).</summary>
    public Task<PaysafeResponse<Address>> UpdateAsync(string customerId, string addressId, Address request, PaysafeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomerAddressesApi.Update(customerId, addressId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Delete (CustomerAddresses).</summary>
    public Task<PaysafeResponse> DeleteAsync(string customerId, string addressId, PaysafeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.CustomerAddressesApi.Delete(customerId, addressId, _transport.Headers(requestOptions), cancellationToken));
}

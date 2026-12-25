using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Paysafe.Models;
using Refit;

namespace PaymentProviders.Api.Paysafe.Services.Api;

internal interface IPaysafeCustomerAddressesApi
{
    [Post("/v1/customers/{customerId}/addresses")]
    Task<ApiResponse<Address>> Create(string customerId, [Body] Address request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v1/customers/{customerId}/addresses/{addressId}")]
    Task<ApiResponse<Address>> Get(string customerId, string addressId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/v1/customers/{customerId}/addresses/{addressId}")]
    Task<ApiResponse<Address>> Update(string customerId, string addressId, [Body] Address request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Delete("/v1/customers/{customerId}/addresses/{addressId}")]
    Task<ApiResponse<string>> Delete(string customerId, string addressId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}

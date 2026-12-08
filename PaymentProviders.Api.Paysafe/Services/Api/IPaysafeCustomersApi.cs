using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Paysafe.Models;
using Refit;

namespace PaymentProviders.Api.Paysafe.Services.Api;

internal interface IPaysafeCustomersApi
{
    [Get("/v1/customers")]
    Task<ApiResponse<Customer>> GetByMerchantCustomerId([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v1/customers")]
    Task<ApiResponse<Customer>> Create([Body] CustomerRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v1/customers/{customerId}")]
    Task<ApiResponse<Customer>> Get(string customerId, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/v1/customers/{customerId}")]
    Task<ApiResponse<Customer>> Update(string customerId, [Body] CustomerRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Delete("/v1/customers/{customerId}")]
    Task<ApiResponse<string>> Delete(string customerId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}

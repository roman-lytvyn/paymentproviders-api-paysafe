using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Paysafe.Models;
using Refit;

namespace PaymentProviders.Api.Paysafe.Services.Api;

internal interface IPaysafeCustomerPaymentHandlesApi
{
    [Post("/v1/customers/{customerId}/paymenthandles")]
    Task<ApiResponse<CustomerPaymentHandle>> Create(string customerId, [Body] CustomerPaymentHandleRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v1/customers/{customerId}/paymenthandles/{paymentHandleId}")]
    Task<ApiResponse<CustomerPaymentHandle>> Get(string customerId, string paymentHandleId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/v1/customers/{customerId}/paymenthandles/{paymentHandleId}")]
    Task<ApiResponse<CustomerPaymentHandle>> Update(string customerId, string paymentHandleId, [Body] CustomerPaymentHandleRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Delete("/v1/customers/{customerId}/paymenthandles/{paymentHandleId}")]
    Task<ApiResponse<string>> Delete(string customerId, string paymentHandleId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}

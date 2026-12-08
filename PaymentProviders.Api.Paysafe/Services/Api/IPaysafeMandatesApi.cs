using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Paysafe.Models;
using Refit;

namespace PaymentProviders.Api.Paysafe.Services.Api;

internal interface IPaysafeMandatesApi
{
    [Post("/v1/customers/{customerId}/paymenthandles/{paymentHandleId}/mandates")]
    Task<ApiResponse<Mandate>> Create(string customerId, string paymentHandleId, [Body] Mandate request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v1/customers/{customerId}/paymenthandles/{paymentHandleId}/mandates/{mandateId}")]
    Task<ApiResponse<Mandate>> Get(string customerId, string paymentHandleId, string mandateId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/v1/customers/{customerId}/paymenthandles/{paymentHandleId}/mandates/{mandateId}")]
    Task<ApiResponse<Mandate>> Cancel(string customerId, string paymentHandleId, string mandateId, [Body] Mandate request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}

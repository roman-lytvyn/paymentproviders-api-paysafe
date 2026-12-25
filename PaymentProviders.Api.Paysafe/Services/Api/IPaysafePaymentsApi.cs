using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Paysafe.Models;
using Refit;

namespace PaymentProviders.Api.Paysafe.Services.Api;

internal interface IPaysafePaymentsApi
{
    [Get("/v1/payments")]
    Task<ApiResponse<PaymentList>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v1/payments")]
    Task<ApiResponse<Payment>> Create([Body] PaymentRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v1/payments/{paymentId}")]
    Task<ApiResponse<Payment>> Get(string paymentId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/v1/payments/{paymentId}")]
    Task<ApiResponse<CancelResponse>> Cancel(string paymentId, [Body] CancelRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}

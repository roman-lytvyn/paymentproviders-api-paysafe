using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Paysafe.Models;
using Refit;

namespace PaymentProviders.Api.Paysafe.Services.Api;

internal interface IPaysafePaymentHandlesApi
{
    [Get("/v1/paymenthandles")]
    Task<ApiResponse<PaymentHandleList>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v1/paymenthandles")]
    Task<ApiResponse<PaymentHandle>> Create([Body] PaymentHandleRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v1/paymenthandles/{paymentHandleId}")]
    Task<ApiResponse<PaymentHandle>> Get(string paymentHandleId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}

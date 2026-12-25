using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Paysafe.Models;
using Refit;

namespace PaymentProviders.Api.Paysafe.Services.Api;

internal interface IPaysafeRefundsApi
{
    [Post("/v1/settlements/{settlementId}/refunds")]
    Task<ApiResponse<Refund>> Create(string settlementId, [Body] RefundRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v1/refunds/{refundId}")]
    Task<ApiResponse<Refund>> Get(string refundId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/v1/refunds/{refundId}")]
    Task<ApiResponse<CancelResponse>> Cancel(string refundId, [Body] CancelRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v1/refunds")]
    Task<ApiResponse<RefundList>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}

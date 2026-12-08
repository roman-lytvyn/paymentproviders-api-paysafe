using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Paysafe.Models;
using Refit;

namespace PaymentProviders.Api.Paysafe.Services.Api;

internal interface IPaysafeSettlementsApi
{
    [Post("/v1/payments/{paymentId}/settlements")]
    Task<ApiResponse<Settlement>> Create(string paymentId, [Body] SettlementRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v1/settlements/{settlementId}")]
    Task<ApiResponse<Settlement>> Get(string settlementId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/v1/settlements/{settlementId}")]
    Task<ApiResponse<CancelResponse>> Cancel(string settlementId, [Body] CancelRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v1/settlements")]
    Task<ApiResponse<SettlementList>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}

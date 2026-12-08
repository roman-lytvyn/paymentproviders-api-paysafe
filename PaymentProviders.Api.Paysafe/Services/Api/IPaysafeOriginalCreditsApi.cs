using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Paysafe.Models;
using Refit;

namespace PaymentProviders.Api.Paysafe.Services.Api;

internal interface IPaysafeOriginalCreditsApi
{
    [Get("/v1/originalcredits")]
    Task<ApiResponse<OriginalCreditList>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v1/originalcredits")]
    Task<ApiResponse<OriginalCredit>> Create([Body] OriginalCreditRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v1/originalcredits/{originalCreditId}")]
    Task<ApiResponse<OriginalCredit>> Get(string originalCreditId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/v1/originalcredits/{originalCreditId}")]
    Task<ApiResponse<CancelResponse>> Cancel(string originalCreditId, [Body] CancelRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Paysafe.Models;
using Refit;

namespace PaymentProviders.Api.Paysafe.Services.Api;

internal interface IPaysafeStandaloneCreditsApi
{
    [Get("/v1/standalonecredits")]
    Task<ApiResponse<StandaloneCreditList>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v1/standalonecredits")]
    Task<ApiResponse<StandaloneCredit>> Create([Body] StandaloneCreditRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v1/standalonecredits/{standaloneCreditId}")]
    Task<ApiResponse<StandaloneCredit>> Get(string standaloneCreditId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/v1/standalonecredits/{standaloneCreditId}")]
    Task<ApiResponse<CancelResponse>> Cancel(string standaloneCreditId, [Body] CancelRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Patch("/v1/standalonecredits/{standaloneCreditId}")]
    Task<ApiResponse<StandaloneCredit>> Update(string standaloneCreditId, [Body] StandaloneCreditUpdateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}

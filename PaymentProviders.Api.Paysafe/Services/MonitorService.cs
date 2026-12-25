using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Paysafe.Models;
using PaymentProviders.Api.Paysafe.Transport;

namespace PaymentProviders.Api.Paysafe.Services;

public sealed partial class MonitorService
{
    private readonly PaysafeTransport _transport;

    internal MonitorService(PaysafeTransport transport) => _transport = transport;

    /// <summary>Get (Monitor).</summary>
    public Task<PaysafeResponse<MonitorResponse>> GetAsync(PaysafeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.MonitorApi.Get(_transport.Headers(requestOptions), cancellationToken));
}

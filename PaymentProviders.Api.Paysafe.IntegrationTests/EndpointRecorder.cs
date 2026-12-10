using System.Collections.Concurrent;

namespace PaymentProviders.Api.Paysafe.IntegrationTests;

/// <summary>Remembers every request the tests send and the status Paysafe answered with.</summary>
public sealed class EndpointRecorder : DelegatingHandler
{
	public static ConcurrentQueue<(string Method, string Path, int Status)> Calls { get; } = new();

	public EndpointRecorder() : base(new PacedHandler(new HttpClientHandler()))
	{
	}

	protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
	{
		var response = await base.SendAsync(request, cancellationToken);
		// The client addresses every endpoint below /paymenthub; the report lists them without it.
		var path = request.RequestUri!.AbsolutePath;
		if (path.StartsWith("/paymenthub/", StringComparison.Ordinal))
			path = path["/paymenthub".Length..];
		Calls.Enqueue((request.Method.Method, path, (int)response.StatusCode));
		return response;
	}
}

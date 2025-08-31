namespace Al_Furat.ImageServiceClient;

public class ApiKeyHandler(string? apiKey) : DelegatingHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        request.Headers.Add("X-API-KEY", apiKey);
        return base.SendAsync(request, cancellationToken);
    }
}

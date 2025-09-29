namespace OtelRuntimeExporter.BackgroundServices;

public class MultiHostPollingService : BackgroundService
{
    private readonly ILogger<MultiHostPollingService> _logger;
    private readonly IServiceScopeFactory _scopeFactory;

    private readonly string[] _urls = new[]
    {
        "https://jsonplaceholder.typicode.com/posts/1",
        "https://httpbin.org/get",
        "https://api.agify.io?name=michael",
        // "http://localhost:5037/metrics-text"
    };

    public MultiHostPollingService(ILogger<MultiHostPollingService> logger, IServiceScopeFactory scopeFactory)
    {
        _logger = logger;
        _scopeFactory = scopeFactory;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("MultiHostPollingService started.");

        await using var scope = _scopeFactory.CreateAsyncScope();
        var httpClientFactory = scope.ServiceProvider.GetRequiredService<IHttpClientFactory>();
        using var client = httpClientFactory.CreateClient("sample");
        
        while (!stoppingToken.IsCancellationRequested)
        {
            foreach (var url in _urls)
            {
                try
                {
                    
                    _ = client.SendAsync(new HttpRequestMessage()
                    {
                        RequestUri = new(url),
                        Headers =
                        {
                            {"Connection", "keep-alive"},
                        }
                    },stoppingToken);
                    //response.EnsureSuccessStatusCode();
                    // var content = await response.Content.ReadAsStringAsync(stoppingToken);

                    // _logger.LogInformation("Response from {Url}: {Content}", url, content.Substring(0, Math.Min(content.Length, 100)));
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error calling {Url}", url);
                }
            }

            await Task.Delay(TimeSpan.FromSeconds(1), stoppingToken);
        }

        _logger.LogInformation("MultiHostPollingService stopped.");
    }
}
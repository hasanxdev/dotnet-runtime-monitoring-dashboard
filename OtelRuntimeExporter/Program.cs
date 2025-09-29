using System.Diagnostics.Metrics;
using Grafana.OpenTelemetry;
using GrpcDemo;
using OpenTelemetry;
using OpenTelemetry.Exporter;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using OtelRuntimeExporter.BackgroundServices;
using OtelRuntimeExporter.Models;
using OtelRuntimeExporter.Protos;

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenLocalhost(5037, o =>
    {
        o.Protocols = Microsoft.AspNetCore.Server.Kestrel.Core.HttpProtocols.Http1;
    });
    
    options.ListenLocalhost(5038, o =>
    {
        o.Protocols = Microsoft.AspNetCore.Server.Kestrel.Core.HttpProtocols.Http2;
    });

    options.Limits.KeepAliveTimeout = TimeSpan.FromSeconds(2);
});

builder.Services.AddHttpClient("sample", cfg =>
{
}).UseSocketsHttpHandler((socket, sp) =>
{
    socket.MaxConnectionsPerServer = 200000;
    socket.PooledConnectionLifetime = TimeSpan.FromMinutes(3);
    socket.PooledConnectionIdleTimeout = TimeSpan.FromMinutes(2);
    socket.EnableMultipleHttp2Connections = true;
    socket.EnableMultipleHttp3Connections = true;
    socket.UseProxy = false;
    socket.PreAuthenticate = false;
    socket.UseCookies = false;
    socket.AllowAutoRedirect = false;
});

builder.Services.AddGrpc();

builder.Services.AddHostedService<MultiHostPollingService>();
builder.Services.AddHostedService<SampleBackgroundService>();
builder.Services.AddHostedService<GrpcBackgroundService>();

builder.Services.AddDbContext<ApplicationDbContext>();

builder.Host.ConfigureHostOptions(ho =>
{
    ho.ServicesStopConcurrently = true;
    ho.ServicesStartConcurrently = true;
});

builder.Services.AddOpenTelemetry()
    .ConfigureResource(resourceBuilder =>
    {
        resourceBuilder.AddService("OtelRuntimeExporter")
            .AddAttributes(new Dictionary<string, object>
            {
                ["deployment.environment"] = builder.Environment.EnvironmentName.ToLower()
            });
    })
    .WithMetrics(meterProviderBuilder =>
    {
        meterProviderBuilder.AddAspNetCoreInstrumentation();
        meterProviderBuilder.AddHttpClientInstrumentation();
        meterProviderBuilder.AddRuntimeInstrumentation();
        meterProviderBuilder.AddSqlClientInstrumentation();
        meterProviderBuilder.AddProcessInstrumentation();
        
        string[] diagnosticsMetrics =
        [
            "System.Net.Http",
            "System.Net.NameResolution",
            "System.Threading",
            "System.Runtime",
            "Microsoft.EntityFrameworkCore"
        ];
        
        meterProviderBuilder.AddMeter(diagnosticsMetrics);

        meterProviderBuilder.AddPrometheusExporter(options =>
        {
            options.ScrapeEndpointPath = "/metrics";
            options.ScrapeResponseCacheDurationMilliseconds = 1000;
        });
        
        meterProviderBuilder.AddOtlpExporter((cfg, reader) =>
        {
            cfg.Endpoint = new Uri(builder.Configuration["OTEL_EXPORTER_OTLP_ENDPOINT"]);
            cfg.Headers = builder.Configuration["OTEL_EXPORTER_OTLP_HEADERS"];
            cfg.Protocol = OtlpExportProtocol.HttpProtobuf;
            reader.PeriodicExportingMetricReaderOptions.ExportIntervalMilliseconds = (int?)TimeSpan.FromSeconds(5).TotalMilliseconds;
        });
    });

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.EnsureCreated();
}

app.MapPrometheusScrapingEndpoint();
app.MapGrpcService<SampleMyGrpcService>();

app.MapGet("/", () =>
{
    // Thread.Sleep(5000);
    return "Hello World!";
});

app.Run();
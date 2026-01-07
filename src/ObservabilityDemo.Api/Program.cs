using System.Diagnostics;
using OpenTelemetry.Logs;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

var builder = WebApplication.CreateBuilder(args);

var serviceName = Environment.GetEnvironmentVariable("OTEL_SERVICE_NAME") ?? "observabilitydemo-api";
var serviceVersion = "1.0.0";
var otlpEndpoint = Environment.GetEnvironmentVariable("OTEL_EXPORTER_OTLP_ENDPOINT") ?? "http://otel-collector:4317";

var resourceAttributes = ParseResourceAttributes(Environment.GetEnvironmentVariable("OTEL_RESOURCE_ATTRIBUTES"));
var hasDeploymentEnv = resourceAttributes.Any(a => a.Key == "deployment.environment");

var resourceBuilder = ResourceBuilder.CreateDefault()
    .AddService(serviceName: serviceName, serviceVersion: serviceVersion)
    .AddAttributes(resourceAttributes);

if (!hasDeploymentEnv)
{
    resourceBuilder = resourceBuilder.AddAttributes(new Dictionary<string, object>
    {
        ["deployment.environment"] = "dev"
    });
}

builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddOpenTelemetry(options =>
{
    options.SetResourceBuilder(resourceBuilder);
    options.IncludeFormattedMessage = true;
    options.IncludeScopes = true;
    options.ParseStateValues = true;
    options.AddOtlpExporter(otlpOptions => otlpOptions.Endpoint = new Uri(otlpEndpoint));
});

builder.Services.AddControllers();

builder.Services.AddOpenTelemetry()
    .ConfigureResource(rb =>
    {
        rb.AddService(serviceName: serviceName, serviceVersion: serviceVersion)
            .AddAttributes(resourceAttributes);

        if (!hasDeploymentEnv)
        {
            rb.AddAttributes(new Dictionary<string, object>
            {
                ["deployment.environment"] = "dev"
            });
        }
    })
    .WithTracing(tracing =>
    {
        tracing.AddAspNetCoreInstrumentation();
        tracing.AddHttpClientInstrumentation();
        tracing.AddOtlpExporter(otlpOptions => otlpOptions.Endpoint = new Uri(otlpEndpoint));
    })
    .WithMetrics(metrics =>
    {
        metrics.AddAspNetCoreInstrumentation();
        metrics.AddRuntimeInstrumentation();
        metrics.AddProcessInstrumentation();
        metrics.AddOtlpExporter(otlpOptions => otlpOptions.Endpoint = new Uri(otlpEndpoint));
    });

var app = builder.Build();

app.MapGet("/healthz", () => Results.Ok(new { status = "ok" }));
app.MapControllers();

app.Run();

static IEnumerable<KeyValuePair<string, object>> ParseResourceAttributes(string? attributes)
{
    var result = new List<KeyValuePair<string, object>>();
    if (string.IsNullOrWhiteSpace(attributes))
    {
        return result;
    }

    var pairs = attributes.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
    foreach (var pair in pairs)
    {
        var kv = pair.Split('=', 2, StringSplitOptions.TrimEntries);
        if (kv.Length == 2 && !string.IsNullOrWhiteSpace(kv[0]))
        {
            result.Add(new KeyValuePair<string, object>(kv[0], kv[1]));
        }
    }

    return result;
}

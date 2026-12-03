using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using OpenTelemetry.Exporter;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using WebApplication1.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenTelemetry()
.ConfigureResource(resource =>
    resource.AddService(serviceName: "WebApplication1"))

    .WithTracing(tracing =>
    {
        tracing.AddAspNetCoreInstrumentation();
        tracing.AddHttpClientInstrumentation();
        tracing.AddOtlpExporter(options =>
        {
            options.Endpoint = new Uri("http://localhost:4318/v1/traces");
            options.Protocol = OpenTelemetry.Exporter.OtlpExportProtocol.HttpProtobuf;
        });
    })
     .WithMetrics(metrics =>
     {
         metrics.AddAspNetCoreInstrumentation();
         metrics.AddHttpClientInstrumentation();

         metrics.AddOtlpExporter(options =>
         {
             options.Endpoint =
                 new Uri("http://localhost:4318");

             options.Protocol = OtlpExportProtocol.HttpProtobuf;
         });
     });


builder.Services.AddHttpClient("MyExternalApi", (serviceProvider, client) =>
{
    var config = serviceProvider.GetRequiredService<IConfiguration>();

    var apiUrl = config["ExternalApis:PaymentApi:BaseUrl"];

    client.BaseAddress = new Uri(apiUrl!);
});

// Add services to the container.
int a = 2342;
builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddHttpClient("PaymentApi", client =>
{
    client.BaseAddress = new Uri("http://payment-api-service/");
    client.Timeout = TimeSpan.FromSeconds(30);
});


builder.Services.AddHealthChecks();

//builder.Services.AddDbContext<AppDbContext>(options =>
//    options.UseSqlServer(
//        builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseInMemoryDatabase("ProductDb"));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider
        .GetRequiredService<AppDbContext>();

    dbContext.Database.EnsureCreated();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseSwagger();
app.UseSwaggerUI();

app.MapHealthChecks("/health/live");

// Readiness endpoint
app.MapHealthChecks("/health/ready");

app.MapGet("/health", async (HealthCheckService healthCheckService) =>
{
    var result = await healthCheckService.CheckHealthAsync();

    return result.Status == HealthStatus.Healthy
        ? Results.Ok(result.Status.ToString())
        : Results.StatusCode(503);
})
.WithName("HealthCheck");
//.WithOpenApi();

app.MapGet("/config-test", (IConfiguration configuration) =>
{
    var modelName = configuration["MODEL_NAME"];
    var apiKey = configuration["API_KEY"];
    var keyVault = configuration["APIKEY"];

    return Results.Ok(new
    {
        ModelName = modelName,
        ApiKeyConfigured = !string.IsNullOrEmpty(apiKey),
        keyVault = keyVault
    });
});

app.MapGet("/test-payment-call", async (IHttpClientFactory factory) =>
{
    var client = factory.CreateClient("PaymentApi");

    var response = await client.GetAsync("api/payments/test");

    var result = await response.Content.ReadAsStringAsync();

    return Results.Content(
        result,
        "application/json",
        statusCode: (int)response.StatusCode
    );
});

    app.MapGet("/configmap-test", (IConfiguration configuration) =>
    {
        var featureEnabled = configuration["FEATURE_X_ENABLED"];
        var serviceEndpoint = configuration["SERVICE_ENDPOINT"];
        var appConfig = configuration["app.config"];

        var settings = appConfig?
            .Split('\n', StringSplitOptions.RemoveEmptyEntries)
            .Select(line => line.Split('=', 2))
            .Where(parts => parts.Length == 2)
            .ToDictionary(
                parts => parts[0].Trim(),
                parts => parts[1].Trim());

        var logLevel = settings?["log_level"];
        var timeout = settings?["timeout_seconds"];

        return Results.Ok(new
        {
            FeatureXEnabled = featureEnabled,
            ServiceEndpoint = serviceEndpoint,
            AppConfig = appConfig,
            LogLevel = logLevel,
            TimeoutSeconds = timeout
        });
    });

//app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

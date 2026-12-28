using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;
using MQTTPlus.Server.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddOptions<MqttPlusOptions>()
    .Bind(builder.Configuration.GetSection(MqttPlusOptions.SectionName))
    .Validate(options => options.MqttPort is > 0 and <= 65535, "MqttPort must be between 1 and 65535.")
    .ValidateOnStart();

builder.Services.AddSingleton(sp =>
    sp.GetRequiredService<IOptions<MqttPlusOptions>>().Value);
builder.Services.AddSingleton<MqttBrokerRuntime>();
builder.Services.AddHostedService<MqttBrokerHostedService>();

var app = builder.Build();

app.UseStaticFiles();

app.Use(async (context, next) =>
{
    if (!context.Request.Path.StartsWithSegments("/api"))
    {
        await next();
        return;
    }

    var options = context.RequestServices
        .GetRequiredService<IOptions<MqttPlusOptions>>()
        .Value;

    if (string.IsNullOrWhiteSpace(options.AdminToken))
    {
        context.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
        await context.Response.WriteAsJsonAsync(new
        {
            error = "admin_token_not_configured",
            message = "Set MqttPlus__AdminToken before using the management API."
        });
        return;
    }

    var supplied = context.Request.Headers.Authorization.ToString();
    if (supplied.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
    {
        supplied = supplied["Bearer ".Length..].Trim();
    }
    else
    {
        supplied = context.Request.Headers["X-MqttPlus-Admin-Token"].ToString();
    }

    var expectedBytes = Encoding.UTF8.GetBytes(options.AdminToken);
    var suppliedBytes = Encoding.UTF8.GetBytes(supplied);

    if (expectedBytes.Length == 0 ||
        expectedBytes.Length != suppliedBytes.Length ||
        !CryptographicOperations.FixedTimeEquals(expectedBytes, suppliedBytes))
    {
        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        return;
    }

    await next();
});

app.MapGet("/healthz", (MqttBrokerRuntime runtime) =>
    Results.Ok(runtime.GetHealth()));

app.MapGet("/api/overview", async (
    MqttBrokerRuntime runtime,
    CancellationToken cancellationToken) =>
    Results.Ok(await runtime.GetOverviewAsync(cancellationToken)));

app.MapGet("/api/clients", async (
    MqttBrokerRuntime runtime,
    CancellationToken cancellationToken) =>
    Results.Ok(await runtime.GetClientsAsync(cancellationToken)));

app.MapPost("/api/clients/{clientId}/disconnect", async (
    string clientId,
    MqttBrokerRuntime runtime,
    CancellationToken cancellationToken) =>
    Results.Ok(await runtime.DisconnectClientAsync(clientId, cancellationToken)));

app.MapGet("/api/retained", async (
    MqttBrokerRuntime runtime,
    CancellationToken cancellationToken) =>
    Results.Ok(await runtime.GetRetainedMessagesAsync(cancellationToken)));

app.MapPost("/api/messages/publish", async (
    PublishMessageRequest request,
    MqttBrokerRuntime runtime,
    CancellationToken cancellationToken) =>
    Results.Ok(await runtime.PublishAsync(request, cancellationToken)));

app.MapFallbackToFile("index.html");

app.Run();

public partial class Program;

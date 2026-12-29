using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Options;
using MQTTPlus.Broker;
using MQTTPlus.Identity;

namespace MQTTPlus.Management;

public static class MqttPlusManagementExtensions
{
    public static IServiceCollection AddMqttPlusManagement(
        this IServiceCollection services,
        Action<MqttPlusOptions>? configure = null)
    {
        if (configure is not null)
        {
            services.Configure(configure);
        }
        else
        {
            services.AddOptions<MqttPlusOptions>();
        }

        services.AddSingleton(sp => sp.GetRequiredService<IOptions<MqttPlusOptions>>().Value);
        services.AddHttpContextAccessor();
        services.AddSingleton<MqttPlusBroker>();
        services.AddSingleton<MqttPlusTopicCatalog>();
        services.AddSingleton<MqttPlusTrafficQuota>();
        services.AddSingleton<MqttPlusBrokerRegistry>();
        services.AddHostedService<MqttPlusBrokerHostedService>();

        services.AddAuthentication(IdentityConstants.ApplicationScheme)
            .AddIdentityCookies();

        services.Configure<CookieAuthenticationOptions>(
            IdentityConstants.ApplicationScheme,
            options =>
            {
                options.Events.OnRedirectToLogin = context =>
                {
                    if (context.Request.Path.StartsWithSegments("/api"))
                    {
                        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                        return Task.CompletedTask;
                    }

                    context.Response.Redirect(context.RedirectUri);
                    return Task.CompletedTask;
                };
                options.Events.OnRedirectToAccessDenied = context =>
                {
                    if (context.Request.Path.StartsWithSegments("/api"))
                    {
                        context.Response.StatusCode = StatusCodes.Status403Forbidden;
                        return Task.CompletedTask;
                    }

                    context.Response.Redirect(context.RedirectUri);
                    return Task.CompletedTask;
                };
            });

        services.AddIdentityCore<MqttPlusUser>(options =>
            {
                options.User.RequireUniqueEmail = true;
                options.Password.RequiredLength = 12;
                options.Password.RequireDigit = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireNonAlphanumeric = true;
            })
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<MqttPlusDbContext>()
            .AddSignInManager<SignInManager<MqttPlusUser>>()
            .AddDefaultTokenProviders();

        services.AddAuthorization();
        return services;
    }

    public static IServiceCollection AddMqttPlusManagement(
        this IServiceCollection services,
        string sqliteConnectionString,
        Action<MqttPlusOptions>? configure = null)
    {
        services.AddDbContext<MqttPlusDbContext>(options =>
            options.UseSqlite(sqliteConnectionString));

        return services.AddMqttPlusManagement(configure);
    }

    public static IApplicationBuilder UseMqttPlusManagement(this IApplicationBuilder app)
    {
        var options = app.ApplicationServices
            .GetRequiredService<Microsoft.Extensions.Options.IOptions<MqttPlusOptions>>()
            .Value;
        var provider = new ManifestEmbeddedFileProvider(
            typeof(MqttPlusManagementExtensions).Assembly,
            "wwwroot");
        var path = NormalizePath(options.ManagementPath);

        app.Use(async (context, next) =>
        {
            var requestPath = context.Request.Path.Value ?? string.Empty;
            var relativePath = path.Length == 0
                ? requestPath.TrimStart('/')
                : requestPath.StartsWith(path + "/", StringComparison.OrdinalIgnoreCase)
                    ? requestPath[(path.Length + 1)..]
                    : string.Empty;

            if (relativePath.Length > 0 && !relativePath.EndsWith('/'))
            {
                var file = provider.GetFileInfo(relativePath);
                if (file.Exists && !file.IsDirectory)
                {
                    context.Response.ContentType = GetContentType(relativePath);
                    if (file.Length >= 0)
                    {
                        context.Response.ContentLength = file.Length;
                    }

                    await using var stream = file.CreateReadStream();
                    await stream.CopyToAsync(context.Response.Body, context.RequestAborted);
                    return;
                }
            }

            await next();
        });

        app.UseDefaultFiles(new DefaultFilesOptions
        {
            FileProvider = provider,
            RequestPath = new PathString(path)
        });

        app.UseStaticFiles(new StaticFileOptions
        {
            FileProvider = provider,
            RequestPath = new PathString(path)
        });

        return app;
    }

    public static IEndpointRouteBuilder MapMqttPlusManagement(this IEndpointRouteBuilder endpoints)
    {
        var options = endpoints.ServiceProvider
            .GetRequiredService<Microsoft.Extensions.Options.IOptions<MqttPlusOptions>>()
            .Value;
        var path = NormalizePath(options.ManagementPath);
        var api = endpoints.MapGroup(path + "/api").RequireAuthorization();

        endpoints.MapGet("/healthz", (MqttPlusBroker broker) =>
            Results.Ok(broker.GetHealth())).AllowAnonymous();

        if (path.Length > 0)
        {
            endpoints.MapGet(path, () => Results.Redirect(path + "/")).AllowAnonymous();
            endpoints.MapGet(path + "/", () => ReadEmbeddedIndex()).AllowAnonymous();
        }

        var fallbackPattern = path.Length == 0 ? "{*path}" : path + "/{*path}";
        endpoints.MapFallback(fallbackPattern, async context =>
        {
            var apiPrefix = path.Length == 0 ? "/api" : path + "/api";
            if (context.Request.Path.StartsWithSegments(apiPrefix) ||
                context.Request.Path.Equals("/healthz", StringComparison.OrdinalIgnoreCase))
            {
                context.Response.StatusCode = StatusCodes.Status404NotFound;
                return;
            }

            await ReadEmbeddedIndex().ExecuteAsync(context);
        });

        api.MapPost("/auth/login", async (
            LoginRequest request,
            UserManager<MqttPlusUser> users,
            SignInManager<MqttPlusUser> signInManager) =>
        {
            var user = await users.FindByNameAsync(request.UserName);
            if (user is null)
            {
                return Results.Unauthorized();
            }

            var result = await signInManager.CheckPasswordSignInAsync(user, request.Password, lockoutOnFailure: true);
            if (!result.Succeeded)
            {
                return Results.Unauthorized();
            }

            await signInManager.SignInAsync(user, isPersistent: false);
            return Results.Ok(new
            {
                user.Id,
                user.UserName,
                user.Email,
                user.DisplayName
            });
        }).AllowAnonymous();

        api.MapPost("/auth/register", async (
            RegisterRequest request,
            UserManager<MqttPlusUser> users,
            SignInManager<MqttPlusUser> signInManager) =>
        {
            if (string.IsNullOrWhiteSpace(request.UserName) ||
                string.IsNullOrWhiteSpace(request.Email) ||
                string.IsNullOrWhiteSpace(request.Password))
            {
                return Results.BadRequest(new { error = "registration_fields_required" });
            }

            if (await users.FindByNameAsync(request.UserName) is not null)
            {
                return Results.Conflict(new { error = "user_exists" });
            }

            var user = new MqttPlusUser
            {
                UserName = request.UserName,
                Email = request.Email,
                DisplayName = request.DisplayName
            };
            var result = await users.CreateAsync(user, request.Password);
            if (!result.Succeeded)
            {
                return Results.ValidationProblem(result.Errors
                    .GroupBy(error => error.Code)
                    .ToDictionary(group => group.Key, group => group.Select(error => error.Description).ToArray()));
            }

            await signInManager.SignInAsync(user, isPersistent: false);
            return Results.Created($"/api/users/{user.Id}", new
            {
                user.Id,
                user.UserName,
                user.Email,
                user.DisplayName,
                user.TrafficQuotaBytes,
                user.TrafficUsedBytes
            });
        }).AllowAnonymous();

        api.MapPost("/auth/logout", async (SignInManager<MqttPlusUser> signInManager) =>
        {
            await signInManager.SignOutAsync();
            return Results.NoContent();
        });

        api.MapGet("/auth/me", async (
            ClaimsPrincipal principal,
            UserManager<MqttPlusUser> users) =>
        {
            var id = users.GetUserId(principal);
            var user = id is null ? null : await users.FindByIdAsync(id);
            return user is null
                ? Results.Unauthorized()
                : Results.Ok(new
                {
                    user.Id,
                    user.UserName,
                    user.Email,
                    user.DisplayName
                });
        });

        api.MapGet("/account/quota", async (
            ClaimsPrincipal principal,
            UserManager<MqttPlusUser> users,
            MqttPlusTrafficQuota quota) =>
        {
            var id = users.GetUserId(principal);
            var result = id is null ? null : await quota.GetAsync(id);
            return result is null
                ? Results.Unauthorized()
                : Results.Ok(result);
        });

        api.MapGet("/overview", async (
            MqttPlusBroker broker,
            CancellationToken cancellationToken) =>
            Results.Ok(await broker.GetOverviewAsync(cancellationToken)));

        api.MapGet("/clients", async (
            MqttPlusBroker broker,
            CancellationToken cancellationToken) =>
            Results.Ok(await broker.GetClientsAsync(cancellationToken)));

        api.MapPost("/clients/{clientId}/disconnect", async (
            string clientId,
            MqttPlusBroker broker,
            CancellationToken cancellationToken) =>
            Results.Ok(await broker.DisconnectClientAsync(clientId, cancellationToken)));

        api.MapGet("/retained", async (
            MqttPlusBroker broker,
            CancellationToken cancellationToken) =>
            Results.Ok(await broker.GetRetainedMessagesAsync(cancellationToken)));

        api.MapGet("/topics", (
            string? query,
            int? limit,
            MqttPlusTopicCatalog catalog) =>
            Results.Ok(catalog.GetTopics(query, limit ?? 100)));

        api.MapGet("/topic", (
            string? topic,
            MqttPlusTopicCatalog catalog) =>
        {
            if (string.IsNullOrWhiteSpace(topic))
            {
                return Results.BadRequest(new { error = "topic_required" });
            }

            var result = catalog.GetTopic(topic);
            return result is null ? Results.NotFound() : Results.Ok(result);
        });

        api.MapGet("/topic/messages", (
            string? topic,
            int? limit,
            MqttPlusTopicCatalog catalog) =>
        {
            if (string.IsNullOrWhiteSpace(topic))
            {
                return Results.BadRequest(new { error = "topic_required" });
            }

            return Results.Ok(catalog.GetMessages(topic, limit ?? 100));
        });

        api.MapGet("/trace/state", (MqttPlusTopicCatalog catalog) =>
            Results.Ok(catalog.GetTraceState()));

        api.MapGet("/trace/events", (
            int? limit,
            MqttPlusTopicCatalog catalog) =>
            Results.Ok(catalog.GetTraceEvents(limit ?? 100)));

        api.MapPost("/trace/start", (
            TraceStartRequest request,
            MqttPlusTopicCatalog catalog) =>
            Results.Ok(catalog.StartTrace(request)));

        api.MapPost("/trace/stop", (MqttPlusTopicCatalog catalog) =>
            Results.Ok(catalog.StopTrace()));

        api.MapPost("/messages/publish", async (
            PublishMessageRequest request,
            MqttPlusBroker broker,
            ClaimsPrincipal principal,
            UserManager<MqttPlusUser> users,
            MqttPlusTrafficQuota quota,
            CancellationToken cancellationToken) =>
        {
            var id = users.GetUserId(principal);
            if (id is null)
            {
                return Results.Unauthorized();
            }

            var bytes = Encoding.UTF8.GetByteCount(request.Payload ?? string.Empty);
            if (!await quota.TryConsumeAsync(id, bytes, cancellationToken))
            {
                var current = await quota.GetAsync(id);
                return Results.Json(new
                {
                    error = "traffic_quota_exhausted",
                    quotaBytes = current?.QuotaBytes ?? 0,
                    usedBytes = current?.UsedBytes ?? 0,
                    remainingBytes = current?.RemainingBytes ?? 0,
                    purchaseStatus = "coming_soon"
                }, statusCode: StatusCodes.Status429TooManyRequests);
            }

            var result = await broker.PublishAsync(request, cancellationToken);
            if (!result.Succeeded)
            {
                await quota.RefundAsync(id, bytes, cancellationToken);
            }

            return Results.Ok(result);
        });

        api.MapGet("/users", async (UserManager<MqttPlusUser> users) =>
            Results.Ok(await users.Users
                .AsNoTracking()
                .OrderBy(user => user.UserName)
                .Select(user => new
                {
                    user.Id,
                    user.UserName,
                    user.Email,
                    user.DisplayName,
                    user.CreatedAtUtc
                })
                .ToListAsync()));

        api.MapPost("/users", async (
            CreateUserRequest request,
            UserManager<MqttPlusUser> users) =>
        {
            var user = new MqttPlusUser
            {
                UserName = request.UserName,
                Email = request.Email,
                DisplayName = request.DisplayName
            };

            var result = await users.CreateAsync(user, request.Password);
            if (!result.Succeeded)
            {
                return Results.ValidationProblem(result.Errors
                    .GroupBy(error => error.Code)
                    .ToDictionary(group => group.Key, group => group.Select(error => error.Description).ToArray()));
            }

            return Results.Created($"/api/users/{user.Id}", new
            {
                user.Id,
                user.UserName,
                user.Email,
                user.DisplayName
            });
        });

        api.MapGet("/brokers", async (
            MqttPlusDbContext db,
            MqttPlusBrokerRegistry registry) =>
        {
            var rows = await db.BrokerRegistrations
                .AsNoTracking()
                .OrderBy(row => row.GroupId)
                .ThenBy(row => row.Name)
                .ToListAsync();

            registry.Replace(rows.Select(row => new MqttPlusBrokerNode(
                row.Id,
                row.GroupId,
                row.Weight,
                row.Enabled,
                row.Kind)));

            return Results.Ok(rows.Select(ToBrokerResponse));
        });

        api.MapPost("/brokers", async (
            BrokerRegistrationRequest request,
            MqttPlusDbContext db,
            MqttPlusBrokerRegistry registry) =>
        {
            if (string.IsNullOrWhiteSpace(request.Id) ||
                string.IsNullOrWhiteSpace(request.Name) ||
                request.Weight < 1)
            {
                return Results.BadRequest(new
                {
                    error = "invalid_broker_registration",
                    message = "Id, name and a positive weight are required."
                });
            }

            if (await db.BrokerRegistrations.AnyAsync(row => row.Id == request.Id))
            {
                return Results.Conflict(new { error = "broker_exists" });
            }

            var row = new MqttPlusBrokerRegistration
            {
                Id = request.Id,
                Name = request.Name,
                Kind = request.Kind,
                ManagementEndpoint = request.ManagementEndpoint,
                CredentialReference = request.CredentialReference,
                GroupId = string.IsNullOrWhiteSpace(request.GroupId) ? "default" : request.GroupId,
                Weight = request.Weight,
                Enabled = request.Enabled
            };

            db.BrokerRegistrations.Add(row);
            await db.SaveChangesAsync();
            await SyncRegistryAsync(db, registry);
            return Results.Created($"/api/brokers/{row.Id}", ToBrokerResponse(row));
        });

        api.MapGet("/brokers/{groupId}/select", async (
            string groupId,
            MqttPlusDbContext db,
            MqttPlusBrokerRegistry registry) =>
        {
            await SyncRegistryAsync(db, registry);
            var node = registry.Select(groupId);
            return node is null
                ? Results.NotFound(new { error = "no_healthy_broker", groupId })
                : Results.Ok(new BrokerSelectionResponse(
                    groupId,
                    node.Id,
                    "weighted-round-robin",
                    node.Weight));
        });

        api.MapGet("/credentials", async (MqttPlusDbContext db) =>
            Results.Ok(await db.Credentials
                .AsNoTracking()
                .OrderBy(row => row.Name)
                .Select(row => ToCredentialResponse(row))
                .ToListAsync()));

        api.MapPost("/credentials", async (
            CredentialRequest request,
            MqttPlusDbContext db) =>
        {
            if (string.IsNullOrWhiteSpace(request.Name) ||
                string.IsNullOrWhiteSpace(request.SecretReference))
            {
                return Results.BadRequest(new
                {
                    error = "invalid_credential",
                    message = "Name and secret reference are required."
                });
            }

            if (await db.Credentials.AnyAsync(row => row.Name == request.Name))
            {
                return Results.Conflict(new { error = "credential_exists" });
            }

            var row = new MqttPlusCredential
            {
                Name = request.Name,
                Scheme = request.Scheme,
                UserName = request.UserName,
                SecretReference = request.SecretReference
            };

            db.Credentials.Add(row);
            await db.SaveChangesAsync();
            return Results.Created($"/api/credentials/{row.Id}", ToCredentialResponse(row));
        });

        api.MapDelete("/credentials/{id}", async (
            string id,
            MqttPlusDbContext db) =>
        {
            var row = await db.Credentials.FirstOrDefaultAsync(item => item.Id == id);
            if (row is null)
            {
                return Results.NotFound();
            }

            db.Credentials.Remove(row);
            await db.SaveChangesAsync();
            return Results.NoContent();
        });

        return endpoints;
    }

    private static IResult ReadEmbeddedIndex()
    {
        var provider = new ManifestEmbeddedFileProvider(
            typeof(MqttPlusManagementExtensions).Assembly,
            "wwwroot");
        var file = provider.GetFileInfo("index.html");
        return !file.Exists
            ? Results.NotFound()
            : Results.File(file.CreateReadStream(), "text/html; charset=utf-8");
    }

    private static string NormalizePath(string value)
    {
        if (string.IsNullOrWhiteSpace(value) || value == "/")
        {
            return string.Empty;
        }

        return "/" + value.Trim('/');
    }

    private static string GetContentType(string path)
    {
        return Path.GetExtension(path).ToLowerInvariant() switch
        {
            ".html" => "text/html; charset=utf-8",
            ".css" => "text/css; charset=utf-8",
            ".js" => "text/javascript; charset=utf-8",
            ".map" => "application/json; charset=utf-8",
            ".json" => "application/json; charset=utf-8",
            ".svg" => "image/svg+xml",
            ".png" => "image/png",
            ".ico" => "image/x-icon",
            _ => "application/octet-stream"
        };
    }

    private static BrokerRegistrationResponse ToBrokerResponse(MqttPlusBrokerRegistration row) =>
        new(
            row.Id,
            row.Name,
            row.Kind,
            row.ManagementEndpoint,
            row.CredentialReference,
            row.GroupId,
            row.Weight,
            row.Enabled,
            row.CreatedAtUtc);

    private static CredentialResponse ToCredentialResponse(MqttPlusCredential row) =>
        new(
            row.Id,
            row.Name,
            row.Scheme,
            row.UserName,
            row.SecretReference,
            row.Enabled,
            row.CreatedAtUtc);

    private static async Task SyncRegistryAsync(
        MqttPlusDbContext db,
        MqttPlusBrokerRegistry registry)
    {
        var rows = await db.BrokerRegistrations
            .AsNoTracking()
            .ToListAsync();

        registry.Replace(rows.Select(row => new MqttPlusBrokerNode(
            row.Id,
            row.GroupId,
            row.Weight,
            row.Enabled,
            row.Kind)));
    }
}

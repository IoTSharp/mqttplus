using System.Collections.Concurrent;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using MQTTPlus.Identity;
using MQTTPlus.Management;

namespace MQTTPlus.Broker;

public sealed class MqttPlusTrafficQuota
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ConcurrentDictionary<string, SemaphoreSlim> _locks = new(StringComparer.Ordinal);

    public MqttPlusTrafficQuota(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    public async Task<MqttPlusUser?> AuthenticateAsync(string userName, string password)
    {
        using var scope = _scopeFactory.CreateScope();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<MqttPlusUser>>();
        var user = await users.FindByNameAsync(userName);
        if (user is null || !await users.CheckPasswordAsync(user, password))
        {
            return null;
        }

        return user.TrafficUsedBytes < user.TrafficQuotaBytes ? user : null;
    }

    public async Task<TrafficQuotaResponse?> GetAsync(string userId)
    {
        using var scope = _scopeFactory.CreateScope();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<MqttPlusUser>>();
        var user = await users.FindByIdAsync(userId);
        return user is null ? null : ToResponse(user);
    }

    public async Task<bool> TryConsumeAsync(string userId, long bytes, CancellationToken cancellationToken = default)
    {
        if (bytes <= 0)
        {
            return true;
        }

        var gate = _locks.GetOrAdd(userId, _ => new SemaphoreSlim(1, 1));
        await gate.WaitAsync(cancellationToken);
        try
        {
            using var scope = _scopeFactory.CreateScope();
            var users = scope.ServiceProvider.GetRequiredService<UserManager<MqttPlusUser>>();
            var user = await users.FindByIdAsync(userId);
            if (user is null || user.TrafficUsedBytes + bytes > user.TrafficQuotaBytes)
            {
                return false;
            }

            user.TrafficUsedBytes += bytes;
            user.TrafficUpdatedAtUtc = DateTimeOffset.UtcNow;
            var result = await users.UpdateAsync(user);
            return result.Succeeded;
        }
        finally
        {
            gate.Release();
        }
    }

    public async Task RefundAsync(string userId, long bytes, CancellationToken cancellationToken = default)
    {
        if (bytes <= 0)
        {
            return;
        }

        var gate = _locks.GetOrAdd(userId, _ => new SemaphoreSlim(1, 1));
        await gate.WaitAsync(cancellationToken);
        try
        {
            using var scope = _scopeFactory.CreateScope();
            var users = scope.ServiceProvider.GetRequiredService<UserManager<MqttPlusUser>>();
            var user = await users.FindByIdAsync(userId);
            if (user is null)
            {
                return;
            }

            user.TrafficUsedBytes = Math.Max(0, user.TrafficUsedBytes - bytes);
            user.TrafficUpdatedAtUtc = DateTimeOffset.UtcNow;
            await users.UpdateAsync(user);
        }
        finally
        {
            gate.Release();
        }
    }

    public static TrafficQuotaResponse ToResponse(MqttPlusUser user)
    {
        var remaining = Math.Max(0, user.TrafficQuotaBytes - user.TrafficUsedBytes);
        return new(
            user.TrafficQuotaBytes,
            user.TrafficUsedBytes,
            remaining,
            remaining > 0,
            "coming_soon");
    }
}

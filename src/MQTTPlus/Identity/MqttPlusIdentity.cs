using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace MQTTPlus.Identity;

public sealed class MqttPlusUser : IdentityUser
{
    public const long DefaultTrafficQuotaBytes = 10 * 1024 * 1024;

    public string? DisplayName { get; set; }

    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;

    public long TrafficQuotaBytes { get; set; } = DefaultTrafficQuotaBytes;

    public long TrafficUsedBytes { get; set; }

    public DateTimeOffset TrafficUpdatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
}

public sealed class MqttPlusBrokerRegistration
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");

    public string Name { get; set; } = string.Empty;

    public string Kind { get; set; } = "remote";

    public string? ManagementEndpoint { get; set; }

    public string? CredentialReference { get; set; }

    public string GroupId { get; set; } = "default";

    public int Weight { get; set; } = 1;

    public bool Enabled { get; set; } = true;

    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
}

public sealed class MqttPlusCredential
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");

    public string Name { get; set; } = string.Empty;

    public string Scheme { get; set; } = "basic";

    public string? UserName { get; set; }

    public string SecretReference { get; set; } = string.Empty;

    public bool Enabled { get; set; } = true;

    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
}

public sealed class MqttPlusDbContext : IdentityDbContext<MqttPlusUser>
{
    public MqttPlusDbContext(DbContextOptions<MqttPlusDbContext> options)
        : base(options)
    {
    }

    public DbSet<MqttPlusBrokerRegistration> BrokerRegistrations => Set<MqttPlusBrokerRegistration>();

    public DbSet<MqttPlusCredential> Credentials => Set<MqttPlusCredential>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<MqttPlusBrokerRegistration>(entity =>
        {
            entity.HasKey(item => item.Id);
            entity.Property(item => item.Name).HasMaxLength(160).IsRequired();
            entity.Property(item => item.Kind).HasMaxLength(32).IsRequired();
            entity.Property(item => item.ManagementEndpoint).HasMaxLength(500);
            entity.Property(item => item.CredentialReference).HasMaxLength(160);
            entity.Property(item => item.GroupId).HasMaxLength(120).IsRequired();
            entity.HasIndex(item => new { item.GroupId, item.Enabled });
        });

        builder.Entity<MqttPlusCredential>(entity =>
        {
            entity.HasKey(item => item.Id);
            entity.Property(item => item.Name).HasMaxLength(160).IsRequired();
            entity.Property(item => item.Scheme).HasMaxLength(32).IsRequired();
            entity.Property(item => item.UserName).HasMaxLength(160);
            entity.Property(item => item.SecretReference).HasMaxLength(500).IsRequired();
            entity.HasIndex(item => item.Name).IsUnique();
        });
    }
}

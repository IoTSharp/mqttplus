using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using MQTTPlus.Identity;
using MQTTPlus.Management;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddOptions<MqttPlusOptions>()
    .Bind(builder.Configuration.GetSection(MqttPlusOptions.SectionName))
    .Validate(options => options.MqttPort is > 0 and <= 65535, "MqttPort must be between 1 and 65535.")
    .ValidateOnStart();

var configuredDatabasePath = builder.Configuration.GetValue<string>(
    "MqttPlus:DatabasePath") ?? "data/mqttplus.db";
var databasePath = Path.GetFullPath(configuredDatabasePath, builder.Environment.ContentRootPath);
var databaseDirectory = Path.GetDirectoryName(databasePath);
if (!string.IsNullOrWhiteSpace(databaseDirectory))
{
    Directory.CreateDirectory(databaseDirectory);
}

builder.Services.AddDbContext<MqttPlusDbContext>(options =>
    options.UseSqlite($"Data Source={databasePath}"));
builder.Services.AddMqttPlusManagement();

var app = builder.Build();

await InitializeIdentityAsync(app.Services);

app.UseAuthentication();
app.UseAuthorization();
app.UseMqttPlusManagement();
app.MapMqttPlusManagement();

app.Run();

static async Task InitializeIdentityAsync(IServiceProvider services)
{
    await using var scope = services.CreateAsyncScope();
    var database = scope.ServiceProvider.GetRequiredService<MqttPlusDbContext>();
    await database.Database.EnsureCreatedAsync();

    var options = scope.ServiceProvider.GetRequiredService<IOptions<MqttPlusOptions>>().Value;
    if (string.IsNullOrWhiteSpace(options.BootstrapAdminUserName) ||
        string.IsNullOrWhiteSpace(options.BootstrapAdminPassword))
    {
        return;
    }

    var users = scope.ServiceProvider.GetRequiredService<Microsoft.AspNetCore.Identity.UserManager<MqttPlusUser>>();
    if (await users.FindByNameAsync(options.BootstrapAdminUserName) is not null)
    {
        return;
    }

    var user = new MqttPlusUser
    {
        UserName = options.BootstrapAdminUserName,
        Email = options.BootstrapAdminUserName
    };
    var result = await users.CreateAsync(user, options.BootstrapAdminPassword);
    if (!result.Succeeded)
    {
        throw new InvalidOperationException(string.Join(", ", result.Errors.Select(error => error.Description)));
    }
}

public partial class Program;

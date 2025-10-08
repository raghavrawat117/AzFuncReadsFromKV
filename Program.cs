using Azure.Identity;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using StackExchange.Redis;

var builder = FunctionsApplication.CreateBuilder(args);

builder.ConfigureFunctionsWebApplication();

builder.Services
    .AddApplicationInsightsTelemetryWorkerService()
    .ConfigureFunctionsApplicationInsights();

// Directly Bind Configuration Section to AzureConfig.
// Purpose: Directly reads and binds the configuration section to a AzureConfig instance.
// Usage: Used when you need the config immediately in Program.cs or outside of DI.

AzureConfig azureConfig = builder.Configuration.GetSection(AzureConfig.SectionName).Get<AzureConfig>() 
?? throw new InvalidOperationException("AzureConfig section is missing in configuration.");

// builder.Configuration.AddAzureKeyVault(
//     new Uri(builder.Configuration["AzureConfig:KeyVaultUrl"]),
//     new ClientSecretCredential(
//         builder.Configuration["AzureConfig:TenantId"],
//         builder.Configuration["AzureConfig:ClientId"],
//         builder.Configuration["AzureConfig:ClientSecret"]
//     )
// );

// Configure Azure Key Vault as a configuration source,
// so that secrets can be accessed via Option_1: Configured Service or Option_2: IOptions<T>.
// Use DefaultAzureCredential() when using Managed Identity.
builder.Configuration.AddAzureKeyVault(
    new Uri(azureConfig.KeyVaultUrl),
    new ClientSecretCredential(
        azureConfig.TenantId,
        azureConfig.ClientId,
        azureConfig.ClientSecret
    )
);

// Option_1 First Register RedisConfig using Options pattern
builder.Services.Configure<RedisConfig>(builder.Configuration.GetSection(RedisConfig.SectionName));

// Ignored for now as this is hard binding and not using DI.
// RedisConfig redisConfig = builder.Configuration.GetSection(RedisConfig.SectionName).Get<RedisConfig>();

builder.Services.AddSingleton<IConnectionMultiplexer>(sp =>
{
    // Option_1
    // Best Practice as Connection is made only once.
    // sp, the Service resolves dependencies from the DI container.
    // Retrieving the IOptions<RedisConfig> that was registered earlier 
    // and .Value gets the actual RedisConfig instance.
    var redisOptions = sp.GetRequiredService<IOptions<RedisConfig>>().Value;
    return ConnectionMultiplexer.Connect(new ConfigurationOptions
    {
        EndPoints = { { redisOptions.Endpoint, redisOptions.Port } },
        User = redisOptions.User,
        Password = redisOptions.Password
    });
});

/* Template for Connection
ConnectionMultiplexer.Connect(new ConfigurationOptions{
EndPoints= { endpoint, port },
User=username,
Password=password
*/

builder.Build().Run();

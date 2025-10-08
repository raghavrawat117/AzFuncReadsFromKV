### Scenario : To Safeguard the connection info to connect to Redis. <br>
### V1 : Basic Pickup of config
Initially : localsettings.json contains: <br>
```
{
    "IsEncrypted": false,
    "Values": {
        "AzureWebJobsStorage": "UseDevelopmentStorage=true",
        "FUNCTIONS_WORKER_RUNTIME": "dotnet-isolated",
        "RedisConfig:Endpoint": "<redis-endpoint>",
        "RedisConfig:Port": 12345,
        "RedisConfig:User": "<username>",
        "RedisConfig:Password": "<password>"
    }
}
```
These Configurations are picked-up in Program.cs file through code as: <br>
```
builder.Services.AddSingleton<IConnectionMultiplexer>(sp =>
    ConnectionMultiplexer.Connect(new ConfigurationOptions{
                EndPoints= { {builder.Configuration["RedisConfig:Endpoint"] ?? string.Empty,
                Int32.Parse(builder.Configuration["RedisConfig:Port"] ?? "0")} },
                User=builder.Configuration["RedisConfig:User"],
                Password=builder.Configuration["RedisConfig:Password"]
            }) 
    );
```
The problem is code is less cohesive and binding is a problem.

### V2 : Binding the configuration using IOptions Pattern
Using the NuGet package `Microsoft.Extensions.Options` <br> 
```
builder.Services.Configure<RedisConfig>(builder.Configuration.GetSection("RedisConfig"));

builder.Services.AddSingleton<IConnectionMultiplexer>(sp =>
{
    var redisOptions = sp.GetRequiredService<IOptions<RedisConfig>>().Value;
    return ConnectionMultiplexer.Connect(new ConfigurationOptions
    {
        EndPoints = { { redisOptions.Endpoint, redisOptions.Port } } ,
        User = redisOptions.User,
        Password = redisOptions.Password
    });})
``` 
The Configuration is binded to the strongly typed class.

### V3 : Accessing KeyVault from Azure Function through Service Principal / Managed Identity
After setting-up of Key-Vault with `RedisConfig--Endpoint` notation.
1. Fetch the Service Principal details of `TenantId` `ClientId` and `ClientSecret` 
2. With Packages `Azure.Extensions.AspNetCore.Configuration.Secrets` and `Azure.Identity`
```
builder.Configuration.AddAzureKeyVault(
    new Uri(azureConfig.KeyVaultUrl),
    new ClientSecretCredential(
        azureConfig.TenantId,
        azureConfig.ClientId,
        azureConfig.ClientSecret
    )
);
```
Key Vault is connected and application details are fetched.

_Note: In case of Managed Identity turned on and granted access to KeyVault the ClientSecretCredentials() would be replaced by Default Credentials()._
3. The fetched configuration needs to binded.
This can be done in 2 ways:

**Option_1** : The Connection is established in `Program.cs` and the configured service is injected.
This needs the Values in `IOptions<>` need to be fetched from in `Program.cs` itself.
```
builder.Services.Configure<RedisConfig>(builder.Configuration.GetSection(RedisConfig.SectionName));
```
Followed by:
```
builder.Services.AddSingleton<IConnectionMultiplexer>(sp =>
{
    var redisOptions = sp.GetRequiredService<IOptions<RedisConfig>>().Value;
    return ConnectionMultiplexer.Connect(new ConfigurationOptions
    { ... } )})
```

**Option_2** : Instead of fetching the values in `Program.cs`, the configuration is passed in the DI.
Values are fetched in the constructor of the service.
```
Service(
    IOptions<RedisConfig> redisConfig
)
{ _redisConfig = redisConfig.Value(); }
```
_Note: Option1 is superior to Option2 as Redis Connection is made once and can be injected into other services._

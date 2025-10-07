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
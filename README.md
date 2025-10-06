Scenario : To Safeguard the connection info to connect to Redis.
Initially : localsettings.json contains:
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
These Configurations are picked-up in Program.cs file through code as:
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

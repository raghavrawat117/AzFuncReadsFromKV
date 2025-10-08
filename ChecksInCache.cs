using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using StackExchange.Redis;

namespace CacheChecker;

public class ChecksInCache
{
    private readonly ILogger<ChecksInCache> _logger;
    // // For Option_2
    // private readonly IConnectionMultiplexer redis;
    // private readonly RedisConfig _redisConfig;
    private readonly IDatabase _db;

    public ChecksInCache(ILogger<ChecksInCache> logger
    // // Option_1 Inject the IConnectionMultiplexer | More beneficial as Connection is made only once
    , IConnectionMultiplexer redisConnection
    // // Option_2 Inject the IOptions<RedisConfig> to get RedisConfig | Less beneficial as Connection is made every time
    //, IOptions<RedisConfig> redisConfig
    )
    {
        _logger = logger;
        // // Option_2
        //_redisConfig = redisConfig.Value;
        // redis = ConnectionMultiplexer.Connect(new ConfigurationOptions
        // {
        //     EndPoints = { { _redisConfig.Endpoint, _redisConfig.Port } },
        //     User = _redisConfig.User,
        //     Password = _redisConfig.Password
        // });

        // Option_1
        _db = redisConnection.GetDatabase();
    }

    [Function("ChecksInCache")]
    public async Task<IActionResult> Run([HttpTrigger(AuthorizationLevel.Function, "get")] HttpRequest req)
    {
        _logger.LogInformation("C# HTTP trigger function processed a request.");
        RedisValue ans = await _db.StringGetAsync("testString_RedisGet_ByConfig");

        return new OkObjectResult($"The Value is {ans} at {DateTime.Now} in env:={Environment.GetEnvironmentVariable("AZURE_FUNCTIONS_ENVIRONMENT")}");
    }
}
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;

namespace CacheChecker;

public class ChecksInCache
{
    private readonly ILogger<ChecksInCache> _logger;
    private readonly IDatabase _db;

    public ChecksInCache(ILogger<ChecksInCache> logger
    , IConnectionMultiplexer redis
    )
    {
        _logger = logger;
        _db = redis.GetDatabase();
    }

    [Function("ChecksInCache")]
    public async Task<IActionResult> Run([HttpTrigger(AuthorizationLevel.Function, "get", "post")] HttpRequest req)
    {
        _logger.LogInformation("C# HTTP trigger function processed a request.");
        RedisValue ans = await _db.StringGetAsync("testString_RedisGet_ByConfig");

        return new OkObjectResult($"The Value is {ans} at {DateTime.Now}");
    }
}
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using StackExchange.Redis;

var builder = FunctionsApplication.CreateBuilder(args);

builder.ConfigureFunctionsWebApplication();

builder.Services
    .AddApplicationInsightsTelemetryWorkerService()
    .ConfigureFunctionsApplicationInsights();


// Register RedisConfig using Options pattern
builder.Services.Configure<RedisConfig>(builder.Configuration.GetSection("RedisConfig"));

builder.Services.AddSingleton<IConnectionMultiplexer>(sp =>
{
    var redisOptions = sp.GetRequiredService<IOptions<RedisConfig>>().Value;
    return ConnectionMultiplexer.Connect(new ConfigurationOptions
    {
        EndPoints = { { redisOptions.Endpoint, redisOptions.Port } } ,
        User = redisOptions.User,
        Password = redisOptions.Password
    });
            /*
            ConnectionMultiplexer.Connect(new ConfigurationOptions{
                EndPoints= { endpoint, port },
                User=username,
                Password=password
            */
});

builder.Build().Run();

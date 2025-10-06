using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using StackExchange.Redis;

var builder = FunctionsApplication.CreateBuilder(args);

builder.ConfigureFunctionsWebApplication();

builder.Services
    .AddApplicationInsightsTelemetryWorkerService()
    .ConfigureFunctionsApplicationInsights();


builder.Services.AddSingleton<IConnectionMultiplexer>(sp =>
    ConnectionMultiplexer.Connect(new ConfigurationOptions{
                EndPoints= { {builder.Configuration["RedisConfig:Endpoint"] ?? string.Empty,
                Int32.Parse(builder.Configuration["RedisConfig:Port"] ?? "0")} },
                User=builder.Configuration["RedisConfig:User"],
                Password=builder.Configuration["RedisConfig:Password"]
            })    
            /*
            ConnectionMultiplexer.Connect(new ConfigurationOptions{
                EndPoints= { endpoint, port },
                User=username,
                Password=password
            */
    );
builder.Build().Run();


using Basket.Core.Repositories;
using Basket.Infrastructure;
using Basket.Application;
using Basket.API.Basket.Core.Settings;

var builder = WebApplication.CreateBuilder(args);

builder.Services.RegisterBasketServices();

builder.Services.AddControllers();

//Reading Connectionstring of RedisCache

builder.Services.Configure<CacheSettings>
    (builder.Configuration.GetSection("ConnectionString"));

//object for Basket Repository

builder.Services.AddScoped<IBasketRepository, BasketRepository>();

//object for IDistributeCache

builder.Services.AddStackExchangeRedisCache(options => 
{
    options.Configuration =
    builder.Configuration.GetSection("CacheSettings").GetValue<string>("ConnectionString");
});

var app = builder.Build();

app.UseRouting();

app.MapControllers();

app.MapGet("/", () => "Hello World!");

app.Run();

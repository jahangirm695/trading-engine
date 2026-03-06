using System.Reflection;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Serilog;
using TradingEngine.Api.Hubs;
using TradingEngine.Api.Middleware;
using TradingEngine.Application.Handlers;
using TradingEngine.Application.Interfaces;
using TradingEngine.Application.Mappings;
using TradingEngine.Application.Services;
using TradingEngine.Application.Validators;
using TradingEngine.Infrastructure.BackgroundServices;
using TradingEngine.Infrastructure.Cache;
using TradingEngine.Infrastructure.Persistence;
using TradingEngine.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Configure Serilog
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.File("logs/trading-engine-.log", rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Trading Engine API",
        Version = "v1",
        Description = "High-performance order matching engine for financial trading",
        Contact = new Microsoft.OpenApi.Models.OpenApiContact
        {
            Name = "Jahangir Mustafa",
            Email = "jahangirmustafa695@gmail.com"
        }
    });

    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        options.IncludeXmlComments(xmlPath);
    }
});

// Database
builder.Services.AddDbContext<TradingDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        b => b.MigrationsAssembly("TradingEngine.Infrastructure")));

// Redis Cache
builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = builder.Configuration.GetConnectionString("Redis");
    options.InstanceName = "TradingEngine:";
});

// MediatR
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(PlaceOrderCommandHandler).Assembly));

// AutoMapper
builder.Services.AddAutoMapper(typeof(MappingProfile));

// FluentValidation
builder.Services.AddValidatorsFromAssemblyContaining<PlaceOrderCommandValidator>();

// Application Services
builder.Services.AddSingleton<IOrderMatchingEngine, OrderMatchingEngine>();
builder.Services.AddScoped<ITradeRepository, TradeRepository>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<ICacheService, RedisCacheService>();

// SignalR
builder.Services.AddSignalR();
builder.Services.AddScoped<IMarketHubService, MarketHubService>();

// Background Services
builder.Services.AddHostedService<MarketMaintenanceService>();

// CORS
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Trading Engine API v1");
        options.RoutePrefix = string.Empty; // Serve Swagger UI at root
    });
}

app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseHttpsRedirection();

app.UseCors();

app.UseAuthorization();

app.MapControllers();
app.MapHub<MarketHub>("/hubs/market");

// Database migration on startup (for development only)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<TradingDbContext>();
    if (app.Environment.IsDevelopment())
    {
        db.Database.Migrate();
    }
}

Log.Information("Trading Engine API starting...");

app.Run();

Log.Information("Trading Engine API stopped");

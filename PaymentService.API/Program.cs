using Microsoft.EntityFrameworkCore;
using PaymentService.API.Middleware;
using PaymentService.Application.Common.FraudCheck;
using PaymentService.Domain.Interfaces;
using PaymentService.Infrastructure.Cache;
using PaymentService.Infrastructure.Messaging;
using PaymentService.Infrastructure.Persistence;
using RabbitMQ.Client;
using StackExchange.Redis;

var builder = WebApplication.CreateBuilder(args);

// ── PostgreSQL ───────────────────────────────────────────
builder.Services.AddDbContext<PaymentDbContext>(opt =>
    opt.UseNpgsql(builder.Configuration
        .GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IPaymentRepository, PaymentRepository>();

// ── Redis ────────────────────────────────────────────────
builder.Services.AddSingleton<IConnectionMultiplexer>(_ =>
    ConnectionMultiplexer.Connect(
        builder.Configuration["Redis:ConnectionString"]!));
builder.Services.AddScoped<ICacheService, RedisCacheService>();

// ── RabbitMQ ─────────────────────────────────────────────
var rabbitFactory = new ConnectionFactory
{
    HostName = builder.Configuration["RabbitMQ:Host"],
    UserName = builder.Configuration["RabbitMQ:Username"],
    Password = builder.Configuration["RabbitMQ:Password"]
};

var rabbitConnection = await rabbitFactory.CreateConnectionAsync();
builder.Services.AddSingleton<IConnection>(rabbitConnection);
builder.Services.AddSingleton<IIntegrationEventBus, RabbitMqEventBus>();

// ── Chain of Responsibility ───────────────────────────────
builder.Services.AddScoped<BlacklistHandler>();
builder.Services.AddScoped<LimitHandler>();
builder.Services.AddScoped<VelocityHandler>();
builder.Services.AddScoped<IFraudCheckService, FraudCheckService>();

// ── MediatR ──────────────────────────────────────────────
builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(
        typeof(PaymentService.Application.Commands
            .InitiatePaymentCommand).Assembly));

// ── Controllers + Swagger ────────────────────────────────
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ─────────────────────────────────────────────────────────
var app = builder.Build();

// ── Middleware ───────────────────────────────────────────
app.UseMiddleware<GlobalExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();

// ── Migration ────────────────────────────────────────────
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider
        .GetRequiredService<PaymentDbContext>();
    await db.Database.MigrateAsync();
}

app.Run();
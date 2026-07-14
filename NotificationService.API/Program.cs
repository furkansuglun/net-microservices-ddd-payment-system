using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;
using MongoDB.Driver;
using NotificationService.Application.Consumers;
using NotificationService.Application.Services;
using NotificationService.Domain.Interfaces;
using NotificationService.Infrastructure.Email;
using NotificationService.Infrastructure.Persistence;
using RabbitMQ.Client;


// 📌 MongoDB Guid ayarı — tüm Guid'ler string olarak saklanır
BsonSerializer.RegisterSerializer(new GuidSerializer(GuidRepresentation.Standard));
 
var builder = WebApplication.CreateBuilder(args);

// ── MongoDB ───────────────────────────────────────────
builder.Services.AddSingleton<IMongoClient>(sp =>
    new MongoClient(
        builder.Configuration["MongoDB:ConnectionString"]));

builder.Services.AddScoped<INotificationRepository,
    MongoNotificationRepository>();

// ── Email Service ─────────────────────────────────────────
// Gerçek projede SendGrid veya SMTP olur
builder.Services.AddScoped<IEmailService, MockEmailService>();

// ── Notification App Service ──────────────────────────────
builder.Services.AddScoped<INotificationService,
    NotificationAppService>();

// ── RabbitMQ ─────────────────────────────────────────────
var rabbitFactory = new ConnectionFactory
{
    HostName = builder.Configuration["RabbitMQ:Host"],
    UserName = builder.Configuration["RabbitMQ:Username"],
    Password = builder.Configuration["RabbitMQ:Password"]
};
var rabbitConnection = await rabbitFactory.CreateConnectionAsync();
builder.Services.AddSingleton<IConnection>(rabbitConnection); 

// 📌 CONSUMER — BackgroundService olarak kayıt
// Uygulama başladığında otomatik başlar, RabbitMQ'yu dinler
builder.Services.AddHostedService<PaymentCompletedConsumer>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{ app.UseSwagger(); app.UseSwaggerUI(); }

app.MapControllers();
app.Run();


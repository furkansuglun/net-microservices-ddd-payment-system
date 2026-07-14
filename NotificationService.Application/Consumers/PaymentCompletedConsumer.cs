using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using NotificationService.Domain.Interfaces;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using Shared.Contracts.Events;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace NotificationService.Application.Consumers;

/// <summary>
/// // 📌 RABBITMQ CONSUMER — BackgroundService olarak çalışır
// Uygulama başladığında otomatik başlar
// PaymentService'in yayınladığı PaymentCompletedEvent'i dinler
// ACK/NACK ile mesaj güvenliği sağlanır
/// </summary>
public class PaymentCompletedConsumer : BackgroundService
{
    private readonly IConnection _connection;
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<PaymentCompletedConsumer> _logger;
    private IChannel? _channel;

    // Exchange ve Queue isimleri — PaymentService ile aynı olmalı
    private const string ExchangeName = "paymentcompletedevent";
    private const string QueueName = "notification-payment-completed";
     
    public PaymentCompletedConsumer(
        IConnection connection,
        IServiceProvider serviceProvider,
        ILogger<PaymentCompletedConsumer> logger)
    {
        _connection = connection;
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        // 📌 7.x — CreateChannelAsync
        _channel = await _connection.CreateChannelAsync();

        // 📌 DEAD LETTER QUEUE — başarısız mesajlar buraya düşer
        // 3 kez başarısız olursa DLQ'ya gider, kaybolmaz
        var queueArgs = new Dictionary<string, object>
        {
            ["x-dead-letter-exchange"] = "notification.dlq",
            ["x-message-ttl"] = 30_000  // 30 saniye sonra DLQ'ya
        };

        // 📌 EXCHANGE — PaymentService burada yayınlıyor
        // Biz de aynı exchange'e bağlanıyoruz
        await _channel.ExchangeDeclareAsync(
            ExchangeName,
            ExchangeType.Fanout,
            durable: true,
            autoDelete: false);

        // 📌 QUEUE — sadece NotificationService'in kuyruğu
        // Farklı servisler farklı queue'lara bağlanır
        // Aynı exchange → birden fazla queue → birden fazla consumer
        await _channel.QueueDeclareAsync(
            QueueName,
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: queueArgs);

        // Exchange ile Queue'yu bağla
        await _channel.QueueBindAsync(QueueName, ExchangeName, string.Empty);

        // 📌 PREFETCH — aynı anda kaç mesaj işlensin
        // 1: güvenli ama yavaş / 10: hızlı ama dikkatli ol
        await _channel.BasicQosAsync(0, prefetchCount: 10, global: false);

        var consumer = new AsyncEventingBasicConsumer(_channel);
        consumer.ReceivedAsync += HandleMessageAsync;

        // 📌 autoAck: false — manuel ACK/NACK kullanıyoruz
        await _channel.BasicConsumeAsync(QueueName, autoAck: false, consumer);

        _logger.LogInformation(
            "PaymentCompletedConsumer başladı, mesajlar bekleniyor...");

        // Uygulama kapanana kadar bekle
        await Task.Delay(Timeout.Infinite, ct);
    }

    private async Task HandleMessageAsync(
        object sender, BasicDeliverEventArgs basicDeliverEventArgs)
    {
        try
        {
            var body = basicDeliverEventArgs.Body.ToArray();
            var paymentEvent = JsonSerializer
                .Deserialize<PaymentCompletedEvent>(body);

            if (paymentEvent == null)
            {
                _logger.LogWarning("Deserialize hatası, mesaj atlanıyor");
                // 📌 NACK + requeue:false → DLQ'ya gönder
                await _channel!.BasicNackAsync(
                    basicDeliverEventArgs.DeliveryTag, false, requeue: false);
                return;
            }

            _logger.LogInformation(
                "PaymentCompleted event alındı: PaymentId={PaymentId}",
                paymentEvent.PaymentId);

            using var scope = _serviceProvider.CreateScope();
            var notificationService = scope.ServiceProvider
                .GetRequiredService<INotificationService>();

            await notificationService.SendPaymentCompletedAsync(
                paymentEvent, CancellationToken.None);

            // 📌 ACK — başarıyla işlendi, RabbitMQ mesajı silebilir
            await _channel!.BasicAckAsync(basicDeliverEventArgs.DeliveryTag, multiple: false);

            _logger.LogInformation(
             "Bildirim gönderildi: PaymentId={PaymentId}",
             paymentEvent.PaymentId);


        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Consumer hatası: DeliveryTag={Tag}", basicDeliverEventArgs.DeliveryTag);

            // 📌 NACK — hata aldı
            // requeue: true → ilk kez başarısız, tekrar dene
            // requeue: false → zaten retry edilmiş, DLQ'ya gönder
            var requeue = !basicDeliverEventArgs.Redelivered;
            await _channel!.BasicNackAsync(
                basicDeliverEventArgs.DeliveryTag, false, requeue);
        }
    }

    public override async Task StopAsync(CancellationToken ct)
    {
        if (_channel != null)
            await _channel.DisposeAsync();
        await base.StopAsync(ct);
    }
}

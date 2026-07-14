using PaymentService.Domain.Interfaces;
using RabbitMQ.Client;
using System.Text.Json;

namespace PaymentService.Infrastructure.Messaging;

/// <summary>
/// 📌 INTEGRATION EVENT BUS — RabbitMQ implementasyonu
/// ADAPTER PATTERN: IIntegrationEventBus → RabbitMQ
/// 7.x'te IModel → IChannel, CreateModel() → CreateChannelAsync()
/// </summary>
public class RabbitMqEventBus: IIntegrationEventBus, IAsyncDisposable
{
    private readonly IConnection _connection;
    private IChannel? _channel;

    public RabbitMqEventBus(IConnection connection)
    {
        _connection = connection;
    }

    // 📌 Channel'ı lazy initialize ediyoruz
    // Constructor'da async çağrı yapılamaz
    private async Task<IChannel> GetChannelAsync()
    {
        if (_channel == null)
            _channel = await _connection.CreateChannelAsync();
        return _channel;
    }

    public async Task PublishAsync<T>(T integrationEvent, CancellationToken ct = default)
    {
        var channel = await GetChannelAsync();
        var exchangeName = typeof(T).Name.ToLowerInvariant();

        // 📌 FANOUT EXCHANGE — herkese gönder
        await channel.ExchangeDeclareAsync(
            exchange: exchangeName,
            type: ExchangeType.Fanout,
            durable: true,
            autoDelete: false,
            cancellationToken: ct);

        var body = JsonSerializer.SerializeToUtf8Bytes(integrationEvent);
        var props = new BasicProperties
        {
            Persistent = true  // 📌 Disk'e yaz, kaybolmasın
        };

        await channel.BasicPublishAsync(
           exchange: exchangeName,
           routingKey: string.Empty,
           mandatory: false,
           basicProperties: props,
           body: body,
           cancellationToken: ct);
    }

    public async ValueTask DisposeAsync()
    {
        if (_channel != null)
            await _channel.DisposeAsync();
        await _connection.DisposeAsync();
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentService.Domain.Interfaces;

/// <summary>
/// 📌 EVENT BUS — Domain event'leri dış dünyaya ilet
/// RabbitMQ veya Kafka ile implemente 
/// </summary>
public interface IIntegrationEventBus
{
    Task PublishAsync<T>(T integrationEvent, CancellationToken cancellationToken = default);
}

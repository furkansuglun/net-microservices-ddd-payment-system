using Shared.Contracts.Events;

namespace NotificationService.Domain.Interfaces;

public interface INotificationService
{
    Task SendPaymentCompletedAsync(
        PaymentCompletedEvent paymentEvent, CancellationToken ct);
    Task SendPaymentFailedAsync(
        PaymentFailedEvent paymentEvent, CancellationToken ct);
}

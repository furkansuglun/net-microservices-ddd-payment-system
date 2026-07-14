using Microsoft.Extensions.Logging;
using NotificationService.Domain.Entities;
using NotificationService.Domain.Enums;
using NotificationService.Domain.Interfaces;
using Shared.Contracts.Events;
using System;
using System.Collections.Generic;
using System.Text;

namespace NotificationService.Application.Services;

/// <summary>
/// // 📌 NOTIFICATION SERVICE — iş mantığı burada
// Email gönder, MongoDB'ye kaydet
/// </summary>
public class NotificationAppService : INotificationService
{
    private readonly INotificationRepository _repo;
    private readonly IEmailService _emailService;
    private readonly ILogger<NotificationAppService> _logger;

    public NotificationAppService(
       INotificationRepository repo,
       IEmailService emailService,
       ILogger<NotificationAppService> logger)
    {
        _repo = repo;
        _emailService = emailService;
        _logger = logger;
    }

    public async Task SendPaymentCompletedAsync(PaymentCompletedEvent paymentEvent, CancellationToken ct)
    {
        // 📌 BİLDİRİM MESAJI OLUŞTUR
        var message = $"Ödemeniz tamamlandı. " +
            $"Tutar: {paymentEvent.Amount} {paymentEvent.Currency}." +
            $"Referans: {paymentEvent.TransactionReference}";

        // 📌 DOMAIN ENTITY OLUŞTUR — iş kuralları domain'de
        var notification = Notification.Create(
            paymentId: paymentEvent.PaymentId,
            merchantId: paymentEvent.MerchantId,
            recipientEmail: GetMerchantEmail(paymentEvent.MerchantId),
            message: message,
            type: NotificationType.PaymentCompleted
        );

        // MongoDB'ye kaydet
        await _repo.SaveAsync(notification, ct);

        try
        {
            // Email gönder
            await _emailService.SendAsync(
                to: notification.RecipientEmail,
                subject: "Ödeme Tamamlandı",
                body: message,
                ct: ct);

            // Başarılı — durumu güncelle
            notification.MarkAsSent();
            await _repo.UpdateAsync(notification, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Email gönderilemedi");
            notification.MarkAsFailed(ex.Message);
            await _repo.UpdateAsync(notification, ct);
            throw; // Consumer'a fırlat → NACK yapılacak
        }
    }

    public async Task SendPaymentFailedAsync(PaymentFailedEvent paymentEvent, CancellationToken ct)
    {
        var message = $"Ödeme başarısız. " +
            $"Neden: {paymentEvent.FailureReason}";

        var notification = Notification.Create(
            paymentEvent.PaymentId,
            paymentEvent.MerchantId,
            GetMerchantEmail(paymentEvent.MerchantId),
            message,
            NotificationType.PaymentFailed);

        await _repo.SaveAsync(notification, ct);

        await _emailService.SendAsync(
            notification.RecipientEmail,
            "Ödeme Başarısız",
            message, ct);

        notification.MarkAsSent();
        await _repo.UpdateAsync(notification, ct);
    }

    // Gerçekte MerchantService'den çekilir
    private string GetMerchantEmail(string merchantId)
        => $"{merchantId}@example.com";
}

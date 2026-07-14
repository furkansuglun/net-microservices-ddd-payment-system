using NotificationService.Domain.Enums;
namespace NotificationService.Domain.Entities;

  
/// <summary>
/// 
// 📌 NOTIFICATION ENTITY
// Her gönderilen bildirimin kaydı MongoDB'de tutulur
// Hangi ödeme için, kime, ne zaman, başarılı mı?
/// </summary>
public class Notification
{

    //[BsonId]
    //[BsonRepresentation(BsonType.String)]   //yerine Program.cs'de global ayar yap
    public Guid Id { get; private set; }
    //[BsonRepresentation(BsonType.String)] 
    public Guid PaymentId { get; private set; }
    public string MerchantId { get; private set; } = default!;
    public string RecipientEmail { get; private set; } = default!;
    public string Message { get; private set; } = default!;
    public NotificationType Type { get; private set; }
    public NotificationStatus Status { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? SentAt { get; private set; }
    public string? ErrorMessage { get; private set; }
    public int RetryCount { get; private set; }

    private Notification() { }

    public static Notification Create(
        Guid paymentId,
        string merchantId,
        string recipientEmail,
        string message,
        NotificationType type)
    {
        return new Notification
        {
            Id = Guid.NewGuid(),
            PaymentId = paymentId,
            MerchantId = merchantId,
            RecipientEmail = recipientEmail,
            Message = message,
            Type = type,
            Status = NotificationStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };
    }

    // 📌 STATE MACHINE — domain içinde durum geçişleri
    public void MarkAsSent()
    {
        Status = NotificationStatus.Sent;
        SentAt = DateTime.UtcNow;
    }

    public void MarkAsFailed(string errorMessage)
    {
        Status = NotificationStatus.Failed;
        ErrorMessage = errorMessage;
        RetryCount++;
    }

    public bool CanRetry() => RetryCount < 3;
}


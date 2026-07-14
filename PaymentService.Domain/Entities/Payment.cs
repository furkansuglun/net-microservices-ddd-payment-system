using PaymentService.Domain.Common;
using PaymentService.Domain.Events;
using PaymentService.Domain.Exceptions;
using PaymentService.Domain.ValueObjects;

namespace PaymentService.Domain.Entities;

public enum PaymentStatus
{ Pending, Processing, Completed, Failed, Refunded }

/// <summary>
/// 📌 AGGREGATE ROOT — ödeme domain'inin merkezi
/// TÜm iş kuralları burada yaşar
/// SOLID-SRP: Sadece ödeme iş mantığı
/// DDD: state geçişleri domain içinde kontrol edilir
/// </summary>
/// // Bu sınıf hem iş mantığını taşır (DDD) ,
/// hem de EF Core tarafından DB'ye map edilir
public class Payment : AggregateRoot
{
    public Guid Id { get; private set; }
    public Money Amount { get; private set; } = default!;
    public CardNumber CardNumber { get; private set; } = default!;
    public PaymentStatus Status { get; private set; }
    public string MerchantId { get; private set; } = default!;
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }
    public string? FailureReason { get; private set; }
    public string? TransactionReference { get; private set; }


    private Payment() { } // EF Core için

    /// <summary>
    /// 📌 FACTORY METHOD — dışarıdan new Payment() yapılamaz
    /// </summary>
    /// <param name="money"></param>
    /// <param name="cardNumber"></param>
    /// <param name="merchantId"></param>
    /// <returns></returns>
    public static Payment Create(Money amount, CardNumber cardNumber, string merchantId)
    {
        if (string.IsNullOrWhiteSpace(merchantId))
        {
            throw new DomainException("Merchant Id boş olamaz");
        }

        var payment = new Payment
        {
            Id = Guid.NewGuid(),
            Amount = amount,
            CardNumber = cardNumber,
            MerchantId = merchantId,
            Status = PaymentStatus.Pending,
            CreatedAt = DateTime.UtcNow

        };

        // 📌 DOMAIN EVENT — dinleyenler tetiklenece, liste eklendi, handler işleyecek
        payment.AddDomainEvent(
            new PaymentCreatedDomainEvent(payment.Id, amount, merchantId
        ));

        return payment;
    }

    // 📌 STATE MACHINE — geçersiz geçişler engellenir
    public void StartProcessing()
    {
        if (Status != PaymentStatus.Pending)
            throw new DomainException(
                $"Sadece Pending ödeme işleme alınabilir. Mevcut: {Status}");

        Status = PaymentStatus.Processing;
        UpdatedAt = DateTime.UtcNow;
    }
    public void Complete(string transactionReference)
    {
        if (Status != PaymentStatus.Processing)
        {
            throw new DomainException(
              $"Sadece Processing ödeme tamamlanabilir. Mevcut: {Status}");
        }

        if (string.IsNullOrWhiteSpace(transactionReference))
            throw new DomainException("Transaction referansı boş olamaz");

        Status = PaymentStatus.Completed;
        TransactionReference = transactionReference;
        UpdatedAt = DateTime.UtcNow;
        AddDomainEvent(new PaymentCompletedDomainEvent(
            Id, Amount, MerchantId, transactionReference));

    }

    public void Fail(string reason)
    {
        if (Status is PaymentStatus.Completed or PaymentStatus.Refunded)
            throw new DomainException("Bu durumdan başarısız yapılamaz");

        FailureReason = reason;
        UpdatedAt = DateTime.UtcNow;
        AddDomainEvent(new PaymentFailedDomainEvent(Id, reason, MerchantId));
    }

    public void Refund()
    {
        if (Status != PaymentStatus.Completed)
            throw new DomainException("Sadece tamamlanan ödeme iade edilebilir");
        Status = PaymentStatus.Refunded;
        UpdatedAt = DateTime.UtcNow;
        AddDomainEvent(new PaymentRefundedDomainEvent(Id, Amount, MerchantId));

    }
}

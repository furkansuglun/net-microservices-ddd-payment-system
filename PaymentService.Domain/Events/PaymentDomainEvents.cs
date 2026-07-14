using PaymentService.Domain.Common;
using PaymentService.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentService.Domain.Events;

/// <summary>
/// 📌 DOMAIN EVENTS — servis içi eventler
/// Integration Event'ten farkı: sadece bu servis içinde kullanılır
/// </summary>
/// 

public class PaymentCreatedDomainEvent : DomainEvent
{
    public Guid PaymentId { get; }
    public Money Amount { get; }
    public string MerchantId { get; }
    public PaymentCreatedDomainEvent(Guid id, Money amount, string merchantId)
    { PaymentId = id; Amount = amount; MerchantId = merchantId; }
}

public class PaymentCompletedDomainEvent : DomainEvent
{
    public Guid PaymentId { get; }
    public Money Amount { get; }
    public string MerchantId { get; }
    public string TransactionReference { get; }
    public PaymentCompletedDomainEvent(
        Guid id, Money amount, string merchantId, string txRef)
    { PaymentId = id; Amount = amount; MerchantId = merchantId; TransactionReference = txRef; }
}

public class PaymentFailedDomainEvent : DomainEvent
{
    public Guid PaymentId { get; }
    public string Reason { get; }
    public string MerchantId { get; }
    public PaymentFailedDomainEvent(Guid id, string reason, string merchantId)
    { PaymentId = id; Reason = reason; MerchantId = merchantId; }
}

public class PaymentRefundedDomainEvent : DomainEvent
{
    public Guid PaymentId { get; }
    public Money Amount { get; }
    public string MerchantId { get; }
    public PaymentRefundedDomainEvent(Guid id, Money amount, string merchantId)
    { PaymentId = id; Amount = amount; MerchantId = merchantId; }
}

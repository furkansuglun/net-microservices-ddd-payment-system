namespace Shared.Contracts.Events;

/***
 * Integration  event : servisler arası haberleşem için olşuturluan sınfı.
 *  Domain eventten farkı : dış dünyaya çıkan eventtir.
 *  Daomain Event: servis içi, Integration Event: servisler arası

 */

public record PaymentInitiatedEvent(    
    Guid PaymentId,
    string MerchantId,
    decimal Amount,
    string Currency,
    string MaskedCardNumber,
    DateTime InitiatedAt
);

public record PaymentCompletedEvent(
    Guid PaymentId,
    string MerchantId,
    decimal Amount,
    string Currency,
    string TransactionReference,
    DateTime CompletedAt

);

public record PaymentFailedEvent(
    Guid PaymentId,
    string MerchantId,
    string FailureReason,
    DateTime FailedAt
);

using MediatR;
using PaymentService.Application.Commands;
using PaymentService.Domain.Entities;
using PaymentService.Domain.Events;
using PaymentService.Domain.Exceptions;
using PaymentService.Domain.Interfaces;
using PaymentService.Domain.ValueObjects;
using Shared.Contracts.Events;

namespace PaymentService.Application.Handlers;

/// <summary>
/// // 📌 COMMAND HANDLER — use case orchestration
// SOLID-SRP: Sadece bu bir use case
// SOLID-DIP: Interface'lere bağımlı
// DDD Application Layer: iş mantığı yok, domain'e delege edilir
/// </summary>
public class InitiatePaymentHandler : IRequestHandler<InitiatePaymentCommand, InitiatePaymentResult>
{
    private readonly IUnitOfWork _uow;
    private readonly IIntegrationEventBus _eventBus;
    private readonly IFraudCheckService _fraudCheck;

    public InitiatePaymentHandler(
        IUnitOfWork uow,
        IIntegrationEventBus eventBus,
        IFraudCheckService fraudCheck)
    { _uow = uow; _eventBus = eventBus; _fraudCheck = fraudCheck; }

    public async Task<InitiatePaymentResult> Handle(
      InitiatePaymentCommand cmd, CancellationToken ct)
    {
        // 📌 VALUE OBJECT — validasyon otomatik
        var money = Money.Create(cmd.Amount, cmd.Currency);
        var card = CardNumber.Create(cmd.CardNumber);

        // 📌 CHAIN OF RESPONSIBILITY — fraud kontrol
        var fraudResult = await _fraudCheck.CheckAsync(card, money);
        if (!fraudResult.IsAllowed)
            throw new PaymentFraudException(fraudResult.Reason!);

        // 📌 AGGREGATE ROOT üzerinden oluştur
        var payment = Payment.Create(money, card, cmd.MerchantId);

        await _uow.Payments.AddAsync(payment);
        await _uow.SaveChangesAsync(ct);

        // 📌 DOMAIN EVENT listesini gez
        // Her Domain Event → Integration Event'e çevir → RabbitMQ'ya gönde
        foreach (var domainEvent in payment.DomainEvents)
        {
            if (domainEvent is PaymentCreatedDomainEvent createdDomainEvent)
            {
                // 📌 INTEGRATION EVENT — RabbitMQ'ya gönder
                // NotificationService bu eventi dinler
               await _eventBus.PublishAsync(
                new PaymentInitiatedEvent(
                    createdDomainEvent.PaymentId,
                    createdDomainEvent.MerchantId,
                    createdDomainEvent.Amount.Amount,
                    createdDomainEvent.Amount.Currency,
                    payment.CardNumber.Masked,
                    payment.CreatedAt), ct);

            }
        } 

        payment.ClearDomainEvets();
        return new InitiatePaymentResult(payment.Id, payment.Status.ToString(), payment.CreatedAt);
    }
}

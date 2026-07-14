using MediatR;
using PaymentService.Application.Commands;
using PaymentService.Domain.Events;
using PaymentService.Domain.Exceptions;
using PaymentService.Domain.Interfaces;
using Shared.Contracts.Events;
using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentService.Application.Handlers;

public class CompletePaymentHandler : IRequestHandler<CompletePaymentCommand, CompletePaymentResult>
{
    private readonly IUnitOfWork _uow;
    private readonly IIntegrationEventBus _eventBus;

    public CompletePaymentHandler(
        IUnitOfWork uow,
        IIntegrationEventBus eventBus)
    { _uow = uow; _eventBus = eventBus; }

    public async Task<CompletePaymentResult> Handle(
       CompletePaymentCommand cmd, CancellationToken ct)
    {
        // DB'den ödemeyi al
        var payment = await _uow.Payments.GetByIdAsync(cmd.PaymentId, ct)
            ?? throw new NotFoundException($"Ödeme bulunamadı: {cmd.PaymentId}");

        // Önce Processing'e al
        payment.StartProcessing();
        await _uow.Payments.UpdateAsync(payment, ct);
        await _uow.SaveChangesAsync(ct);

        // Tamamla
        payment.Complete(cmd.TransactionReference);
        await _uow.Payments.UpdateAsync(payment, ct);
        await _uow.SaveChangesAsync(ct);

        // 📌 DOMAIN EVENT listesini gez
        foreach (var domainEvent in payment.DomainEvents)
        {
            if (domainEvent is PaymentCompletedDomainEvent e)
            {

                // 📌 PaymentCompletedEvent → RabbitMQ
                // Consumer "paymentcompletedevent" dinliyor — eşleşti!
                await _eventBus.PublishAsync(
                    new PaymentCompletedEvent(
                        e.PaymentId,
                        e.MerchantId,
                        e.Amount.Amount,
                        e.Amount.Currency,
                        cmd.TransactionReference,
                        DateTime.UtcNow), ct);
            }
        } 
        payment.ClearDomainEvets();

        return new CompletePaymentResult(
            payment.Id,
            payment.Status.ToString());

    }
}

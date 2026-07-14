using MediatR;
using PaymentService.Domain.Entities;
using PaymentService.Domain.Exceptions;
using PaymentService.Domain.Interfaces;
using PaymentService.Domain.ValueObjects;
using Shared.Contracts.Events;
using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentService.Application.Commands;

// 📌 COMMAND — veri değiştirir
// CQRS: Command Query'den ayrıdır
// IRequest<T>: MediatR Handler dönüş tipi

public record InitiatePaymentCommand
(
    decimal Amount,
    string Currency,
    string CardNumber,
    string MerchantId

): IRequest<InitiatePaymentResult>;

public record InitiatePaymentResult(
    Guid PaymentId,
    string Status,
    DateTime CreatedAt
); 
using MediatR;
using PaymentService.Application.DTOs;
using PaymentService.Application.Queries;
using PaymentService.Domain.Entities;
using PaymentService.Domain.Exceptions;
using PaymentService.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentService.Application.Handlers;

public class GetPaymentHandler : IRequestHandler<GetPaymentQuery, PaymentDto>
{
    private readonly IPaymentRepository _repo;
    private readonly ICacheService _cache;

    public GetPaymentHandler(IPaymentRepository repo, ICacheService cache)
    {
        _repo = repo;
        _cache = cache;
    }

    public async Task<PaymentDto> Handle(GetPaymentQuery request, CancellationToken cancellationToken)
    {
        // 📌 CACHE-ASIDE PATTERN — önce cache'e bak
        var cacheKey = $"payment: {request.PaymentId}";
        var cached = await _cache.GetAsync<PaymentDto>(cacheKey, cancellationToken);
        if (cached != null) return cached;

        Payment payment = await _repo
            .GetByIdAsync(request.PaymentId, cancellationToken)
            ?? throw new NotFoundException($"Ödeme bulunamadı: {request.PaymentId}");

        var paymentDto = new PaymentDto
        (
            payment.Id,
            payment.Amount.Amount,
            payment.Amount.Currency,
            payment.CardNumber.Masked,
            payment.Status.ToString(),
            payment.MerchantId,
            payment.CreatedAt,
            payment.TransactionReference
        );

        // Tamamlanan ödemeler 10 dk cache'de
        var expiry = payment.Status ==
            Domain.Entities.PaymentStatus.Completed
            ? TimeSpan.FromMinutes(10)
            : TimeSpan.FromMinutes(1);

        await _cache.SetAsync(cacheKey, paymentDto, expiry, cancellationToken);
        return paymentDto;

    }
}

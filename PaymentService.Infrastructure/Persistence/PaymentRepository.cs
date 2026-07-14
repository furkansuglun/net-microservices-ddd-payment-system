using Microsoft.EntityFrameworkCore;
using PaymentService.Domain.Entities;
using PaymentService.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentService.Infrastructure.Persistence;

// 📌 ADAPTER PATTERN
// IPaymentRepository (Domain) → bu class (Infrastructure)
// Domain EF Core'u bilmez
public class PaymentRepository : IPaymentRepository
{
    private readonly PaymentDbContext _context;

    public PaymentRepository(PaymentDbContext context) => _context = context;

    public async Task AddAsync(Payment payment, CancellationToken ct = default)
        => await _context.Payments.AddAsync(payment, ct);

    public async Task<Payment?> GetByIdAsync(Guid id, CancellationToken ct = default)
      => await _context.Payments
          .AsNoTracking() // 📌 Read-only → tracking kapalı = performans
          .FirstOrDefaultAsync(p => p.Id == id, ct);

    public async Task<IEnumerable<Payment>> GetByMerchantIdAsync(
        string merchantId, CancellationToken ct = default)
        => await _context.Payments
            .AsNoTracking()
            .Where(p => p.MerchantId == merchantId)
            .OrderByDescending(p => p.CreatedAt)
            .Take(100) // 📌 Pagination — tüm tabloyu çekme
            .ToListAsync(ct);

    public Task UpdateAsync(Payment payment, CancellationToken ct = default)
    {
        _context.Payments.Update(payment);
        return Task.CompletedTask;
    }
}

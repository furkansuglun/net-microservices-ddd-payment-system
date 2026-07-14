using PaymentService.Domain.Entities;

namespace PaymentService.Domain.Interfaces;

// 📌 REPOSITORY INTERFACE — Domain'de tanımlanır
// SOLID-DIP: Domain Infrastructure'ı bilmez
// Infrastructure bu interface'i implemente eder
// DB değişse (Oracle→PostgreSQL) Domain etkilenmez
public interface IPaymentRepository
{
    Task<Payment?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<Payment>> GetByMerchantIdAsync(
       string merchantId, CancellationToken ct = default);
    Task AddAsync(Payment payment, CancellationToken ct = default);
    Task UpdateAsync(Payment payment, CancellationToken ct = default);
}

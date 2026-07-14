using PaymentService.Domain.Interfaces;

namespace PaymentService.Infrastructure.Persistence;

public class UnitOfWork : IUnitOfWork
{
    private readonly PaymentDbContext _context;
    private IPaymentRepository? _payments;

    public UnitOfWork(PaymentDbContext context) => _context = context;

    public IPaymentRepository Payments
        => _payments ??= new PaymentRepository(_context);

    public async Task<int> SaveChangesAsync(CancellationToken ct = default)
        => await _context.SaveChangesAsync(ct);

    public void Dispose() => _context.Dispose();

}

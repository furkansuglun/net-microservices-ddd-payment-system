using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentService.Domain.Interfaces;

public interface IUnitOfWork: IDisposable
{
    IPaymentRepository Payments { get; }
    Task<int> SaveChangesAsync(CancellationToken ct = default);

}

using NotificationService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace NotificationService.Domain.Interfaces
{
    /// <summary>
    ///  // 📌 REPOSITORY INTERFACE — Domain'de tanımlanır
    // NotificationService MongoDB kullanıyor
    // Ama Domain bunu bilmez — sadece interface'i bilir
    /// </summary>

    public interface INotificationRepository
    {
        Task SaveAsync(Notification notification, CancellationToken ct = default);
        Task UpdateAsync(Notification notification, CancellationToken ct = default);
        Task<Notification?> GetByIdAsync(Guid id, CancellationToken ct = default);
        Task<IEnumerable<Notification>> GetByPaymentIdAsync(
            Guid paymentId, CancellationToken ct = default);

    }
}

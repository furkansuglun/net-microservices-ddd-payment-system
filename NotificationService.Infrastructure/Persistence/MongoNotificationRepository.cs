using MongoDB.Driver;
using NotificationService.Domain.Entities;
using NotificationService.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace NotificationService.Infrastructure.Persistence;

/// <summary>
/// // 📌 MONGODB REPOSITORY
// ADAPTER PATTERN: INotificationRepository → MongoDB
// Domain MongoDB'yi bilmez
/// </summary>
public class MongoNotificationRepository : INotificationRepository
{
    private readonly IMongoCollection<Notification> _collection;

    public MongoNotificationRepository(IMongoClient client)
    {
        var database = client.GetDatabase("notifications_db");
        _collection = database
            .GetCollection<Notification>("notifications");

        CreateIndexes();
    }

    private void CreateIndexes()
    {
        // 📌 INDEX — PaymentId'ye göre sık arama yapılır
        _collection.Indexes.CreateOne(
            new CreateIndexModel<Notification>(
                Builders<Notification>.IndexKeys
                    .Ascending(x => x.PaymentId)));

        // 📌 TTL INDEX — 90 gün sonra otomatik sil (GDPR)
        _collection.Indexes.CreateOne(
            new CreateIndexModel<Notification>(
                Builders<Notification>.IndexKeys
                    .Ascending(x => x.CreatedAt),
                new CreateIndexOptions
                {
                    ExpireAfter = TimeSpan.FromDays(90)
                }));
    }



    public async Task<Notification?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var filter = Builders<Notification>.Filter.Eq(x => x.Id, id);
        return await _collection.Find(filter).FirstOrDefaultAsync(ct);
    }

    public async Task<IEnumerable<Notification>> GetByPaymentIdAsync(Guid paymentId, CancellationToken ct = default)
    {
        var filter = Builders<Notification>.Filter
            .Eq(x => x.PaymentId, paymentId);
        return await _collection.Find(filter).ToListAsync(ct);
    }

    public async Task SaveAsync(Notification notification, CancellationToken ct = default)
    {
        await _collection.InsertOneAsync(notification, new InsertOneOptions(), ct);
    }

    public async Task UpdateAsync(Notification notification, CancellationToken ct = default)
    {
        var filter = Builders<Notification>.Filter
            .Eq(x => x.Id, notification.Id);
        await _collection.ReplaceOneAsync(filter, notification,
            cancellationToken: ct); 
    }
}

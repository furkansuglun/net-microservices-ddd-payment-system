namespace PaymentService.Domain.Interfaces;

public interface ICacheService
{
    Task<T?> GetAsync<T>(string key, CancellationToken ct = default);
    Task SetAsync<T>(
       string key, T value, TimeSpan expiry, CancellationToken ct = default);
    Task DeleteAsync(string key, CancellationToken ct = default);
}

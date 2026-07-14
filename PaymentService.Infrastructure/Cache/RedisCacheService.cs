using System.Text.Json;
using PaymentService.Domain.Interfaces;
using StackExchange.Redis;


namespace PaymentService.Infrastructure.Cache;

public class RedisCacheService: ICacheService
{
    private readonly IDatabase _db;
    public RedisCacheService(IConnectionMultiplexer redis)
        => _db = redis.GetDatabase();

    public async Task<T?> GetAsync<T>(string key, CancellationToken ct = default)
    {
        try
        {
            var value = await _db.StringGetAsync(key);
            if (!value.HasValue) return default;

            var jsonValue = value.ToString();
            if (string.IsNullOrEmpty(jsonValue)) return default;

            return JsonSerializer.Deserialize<T>(jsonValue);
        }
        catch 
        { 
            return default; 
        } // Cache hatası uygulamayı durdurmasın
    }

    public async Task SetAsync<T>(
       string key, T value, TimeSpan expiry, CancellationToken ct = default)
    {
        try
        {
            var serialized = JsonSerializer.Serialize(value);
            await _db.StringSetAsync(key, serialized, expiry);
        }
        catch { } // Cache hatası sessizce geçilir
    }
    public async Task DeleteAsync(string key, CancellationToken ct = default)
        => await _db.KeyDeleteAsync(key);

}


//using Microsoft.Extensions.Caching.Distributed;
//using System.Text.Json;

//namespace SurveyBasket.Services;

//public class CacheService(ApplicationDbContext context , IDistributedCache distributedCache , ILogger<CacheService> logger) : ICacheService
//{
//    private readonly ApplicationDbContext _context = context;
//    private readonly IDistributedCache _distributedCache = distributedCache;
//    private readonly ILogger<CacheService> _logger = logger;

//    public async Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default) where T : class
//    {
//        _logger.LogInformation("Get Cache With Key {key}", key);
//        var cachedvalue = await _distributedCache.GetStringAsync(key, cancellationToken);
//        return cachedvalue is null
//            ? null
//            : JsonSerializer.Deserialize<T>(cachedvalue);
//    }

//    public async Task SetAsync<T>(string key, T value, CancellationToken cancellationToken = default) where T : class
//    {
//        _logger.LogInformation("Set Cache With Key {key}", key);
//        await _distributedCache.SetStringAsync(key, JsonSerializer.Serialize(value), cancellationToken);
//    }

//    public async Task RemoveAsync(string key, CancellationToken cancellationToken = default)
//    {
//        _logger.LogInformation("Remove Cache With Key {key}", key);
//        await _distributedCache.RemoveAsync(key, cancellationToken);
//    }


//}

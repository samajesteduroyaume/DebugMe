using System;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using DebugMe.Core.Interfaces;
using DebugMe.Shared.Dtos;
using Microsoft.Extensions.Caching.Distributed;

namespace DebugMe.Core.Services;

public class CachedCodeAnalysisService : ICodeAnalysisService
{
    private readonly ICodeAnalysisService _innerService;
    private readonly IDistributedCache _cache;

    public CachedCodeAnalysisService(ICodeAnalysisService innerService, IDistributedCache cache)
    {
        _innerService = innerService;
        _cache = cache;
    }

    public async Task<CodeAnalysisResultDto> AnalyzeCSharpAsync(string code)
    {
        var cacheKey = ComputeCacheKey(code);
        var cachedResult = await _cache.GetStringAsync(cacheKey);

        if (!string.IsNullOrEmpty(cachedResult))
        {
            return JsonSerializer.Deserialize<CodeAnalysisResultDto>(cachedResult) 
                   ?? await _innerService.AnalyzeCSharpAsync(code);
        }

        var result = await _innerService.AnalyzeCSharpAsync(code);

        var options = new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(1)
        };

        await _cache.SetStringAsync(cacheKey, JsonSerializer.Serialize(result), options);

        return result;
    }

    private static string ComputeCacheKey(string code)
    {
        using var sha256 = SHA256.Create();
        var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(code));
        var builder = new StringBuilder();
        foreach (var b in bytes)
        {
            builder.Append(b.ToString("x2"));
        }
        return $"analysis:{builder}";
    }
}

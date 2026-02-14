using Flurl.Http;
using Flurl.Http.Configuration;
using Microsoft.Extensions.Caching.Memory;
using Steam_API.Dto.Input;
using Steam_API.Dto.Output;

namespace Steam_API.Services
{
    public interface IProtonDbService
    {
        /// <summary>
        /// Gets the ProtonDB rating for a game by Steam AppID.
        /// </summary>
        /// <param name="appId">Steam AppID</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>ProtonDB rating or null if not found</returns>
        Task<ProtonDbRatingDto?> GetRatingAsync(int appId, CancellationToken ct = default);
    }

    public sealed class ProtonDbService(IFlurlClientCache clientCache, IMemoryCache memoryCache, ILogger<ProtonDbService> logger) : IProtonDbService
    {
        private readonly IFlurlClient _client = clientCache.Get("protondb");

        public async Task<ProtonDbRatingDto?> GetRatingAsync(int appId, CancellationToken ct = default)
        {
            return await memoryCache.GetOrCreateAsync($"protondb:{appId}", async entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(6);

                try
                {
                    var response = await _client
                        .Request("api", "v1", "reports", "summaries", $"{appId}.json")
                        .AllowAnyHttpStatus()
                        .GetAsync(HttpCompletionOption.ResponseContentRead, ct);

                    if (!response.ResponseMessage.IsSuccessStatusCode)
                    {
                        // Game not found on ProtonDB or other error - cache null for shorter duration
                        entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(1);
                        return null;
                    }

                    var summary = await response.GetJsonAsync<ProtonDbSummary>();

                    if (summary?.Tier == null)
                    {
                        return null;
                    }

                    return new ProtonDbRatingDto
                    {
                        Tier = summary.Tier,
                        Confidence = summary.Confidence,
                        ReportCount = summary.Total,
                        TrendingTier = summary.TrendingTier
                    };
                }
                catch (Exception ex)
                {
                    logger.LogWarning(ex, "Failed to fetch ProtonDB rating for appId {AppId}", appId);
                    entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(15);
                    return null;
                }
            });
        }
    }
}

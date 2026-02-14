using System.Text.Json.Serialization;

namespace Steam_API.Dto.Input
{
    /// <summary>
    /// ProtonDB summary response for a game.
    /// </summary>
    public class ProtonDbSummary
    {
        /// <summary>
        /// Best reported tier (e.g., "platinum", "gold", "silver", "bronze", "borked", "pending", "native").
        /// </summary>
        [JsonPropertyName("bestReportedTier")]
        public string? BestReportedTier { get; set; }

        /// <summary>
        /// Confidence level of the rating (e.g., "good", "moderate", "low").
        /// </summary>
        [JsonPropertyName("confidence")]
        public string? Confidence { get; set; }

        /// <summary>
        /// Overall rating score.
        /// </summary>
        [JsonPropertyName("score")]
        public double? Score { get; set; }

        /// <summary>
        /// The tier based on the overall score (e.g., "platinum", "gold", "silver", "bronze", "borked").
        /// </summary>
        [JsonPropertyName("tier")]
        public string? Tier { get; set; }

        /// <summary>
        /// Total number of reports for this game.
        /// </summary>
        [JsonPropertyName("total")]
        public int? Total { get; set; }

        /// <summary>
        /// Trending tier - recent reports tier.
        /// </summary>
        [JsonPropertyName("trendingTier")]
        public string? TrendingTier { get; set; }
    }
}

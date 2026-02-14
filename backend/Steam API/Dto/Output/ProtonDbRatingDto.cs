namespace Steam_API.Dto.Output
{
    /// <summary>
    /// ProtonDB rating information for a game.
    /// </summary>
    public sealed class ProtonDbRatingDto
    {
        /// <summary>
        /// The tier rating (e.g., "platinum", "gold", "silver", "bronze", "borked", "pending", "native").
        /// </summary>
        public string? Tier { get; init; }

        /// <summary>
        /// Confidence level of the rating (e.g., "good", "moderate", "low").
        /// </summary>
        public string? Confidence { get; init; }

        /// <summary>
        /// Total number of user reports.
        /// </summary>
        public int? ReportCount { get; init; }

        /// <summary>
        /// Trending tier based on recent reports.
        /// </summary>
        public string? TrendingTier { get; init; }
    }
}

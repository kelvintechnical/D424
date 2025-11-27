using EDGAJ.Models;

namespace EDGAJ.Services;

/// <summary>
/// Strategy pattern interface for recommendation algorithms.
/// Demonstrates polymorphism - different strategies can be swapped.
/// </summary>
public interface IRecommendationStrategy
{
    /// <summary>
    /// Filters and ranks stocks based on the user's risk tolerance.
    /// </summary>
    /// <param name="stocks">All available stocks</param>
    /// <param name="userProfile">User's investment profile</param>
    /// <returns>Top 5 recommended stocks with rationale</returns>
    List<(Stock Stock, string Rationale)> GetRecommendations(List<Stock> stocks, UserProfile userProfile);
}


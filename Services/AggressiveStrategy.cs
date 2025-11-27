using EDGAJ.Models;

namespace EDGAJ.Services;

/// <summary>
/// Aggressive recommendation strategy.
/// Demonstrates polymorphism - implements IRecommendationStrategy interface.
/// Focuses on high-yield stocks with growth potential.
/// </summary>
public class AggressiveStrategy : IRecommendationStrategy
{
    public List<(Stock Stock, string Rationale)> GetRecommendations(List<Stock> stocks, UserProfile userProfile)
    {
        // Prioritize high-risk, high-yield stocks, but include some medium-risk options
        var aggressiveStocks = stocks
            .Where(s => s.RiskLevel == RiskLevel.High || s.RiskLevel == RiskLevel.Medium)
            .OrderByDescending(s => s.RiskLevel == RiskLevel.High ? 1 : 0) // Prefer high risk
            .ThenByDescending(s => s.DividendYield)
            .ThenBy(s => s.CompanyName)
            .Take(5)
            .ToList();

        var recommendations = new List<(Stock, string)>();

        foreach (var stock in aggressiveStocks)
        {
            var riskDescription = stock.RiskLevel == RiskLevel.High ? "higher risk" : "moderate risk";
            var rationale = $"This {stock.Sector} stock offers an attractive {stock.DividendYield:F2}% dividend yield with {riskDescription}, " +
                           $"suitable for investors seeking higher returns and willing to accept increased volatility. " +
                           $"{stock.Description}";
            recommendations.Add((stock, rationale));
        }

        return recommendations;
    }
}


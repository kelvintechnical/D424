using EDGAJ.Models;

namespace EDGAJ.Services;

/// <summary>
/// Moderate recommendation strategy.
/// Demonstrates polymorphism - implements IRecommendationStrategy interface.
/// Balances growth potential with dividend income.
/// </summary>
public class ModerateStrategy : IRecommendationStrategy
{
    public List<(Stock Stock, string Rationale)> GetRecommendations(List<Stock> stocks, UserProfile userProfile)
    {
        // Mix of low and medium risk stocks, prioritizing medium risk with good yields
        var moderateStocks = stocks
            .Where(s => s.RiskLevel == RiskLevel.Medium || s.RiskLevel == RiskLevel.Low)
            .OrderByDescending(s => s.RiskLevel == RiskLevel.Medium ? 1 : 0) // Prefer medium risk
            .ThenByDescending(s => s.DividendYield)
            .ThenBy(s => s.CompanyName)
            .Take(5)
            .ToList();

        var recommendations = new List<(Stock, string)>();

        foreach (var stock in moderateStocks)
        {
            var riskDescription = stock.RiskLevel == RiskLevel.Medium ? "moderate risk" : "low risk";
            var rationale = $"This {stock.Sector} stock provides a {stock.DividendYield:F2}% dividend yield with {riskDescription}, " +
                           $"offering a balanced approach between income and growth potential. " +
                           $"{stock.Description}";
            recommendations.Add((stock, rationale));
        }

        return recommendations;
    }
}


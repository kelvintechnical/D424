using EDGAJ.Models;

namespace EDGAJ.Services;

/// <summary>
/// Conservative recommendation strategy.
/// Demonstrates polymorphism - implements IRecommendationStrategy interface.
/// Focuses on low-risk, stable dividend stocks.
/// </summary>
public class ConservativeStrategy : IRecommendationStrategy
{
    public List<(Stock Stock, string Rationale)> GetRecommendations(List<Stock> stocks, UserProfile userProfile)
    {
        // Filter for low-risk stocks only
        var conservativeStocks = stocks
            .Where(s => s.RiskLevel == RiskLevel.Low)
            .OrderByDescending(s => s.DividendYield)
            .ThenBy(s => s.CompanyName)
            .Take(5)
            .ToList();

        var recommendations = new List<(Stock, string)>();

        foreach (var stock in conservativeStocks)
        {
            var rationale = $"This {stock.Sector} stock offers a {stock.DividendYield:F2}% dividend yield with low risk, " +
                           $"making it ideal for conservative investors seeking stable income. " +
                           $"{stock.Description}";
            recommendations.Add((stock, rationale));
        }

        return recommendations;
    }
}


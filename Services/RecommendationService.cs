using EDGAJ.Data;
using EDGAJ.Models;
using Microsoft.EntityFrameworkCore;

namespace EDGAJ.Services;

/// <summary>
/// Recommendation service demonstrating encapsulation and polymorphism.
/// Uses strategy pattern to generate recommendations based on risk tolerance.
/// </summary>
public class RecommendationService
{
    private readonly ApplicationDbContext _context;
    private readonly StockService _stockService;
    private readonly Dictionary<RiskTolerance, IRecommendationStrategy> _strategies;

    public RecommendationService(
        ApplicationDbContext context,
        StockService stockService,
        ConservativeStrategy conservativeStrategy,
        ModerateStrategy moderateStrategy,
        AggressiveStrategy aggressiveStrategy)
    {
        _context = context;
        _stockService = stockService;
        
        // Initialize strategy dictionary - demonstrates polymorphism
        _strategies = new Dictionary<RiskTolerance, IRecommendationStrategy>
        {
            { RiskTolerance.Conservative, conservativeStrategy },
            { RiskTolerance.Moderate, moderateStrategy },
            { RiskTolerance.Aggressive, aggressiveStrategy }
        };
    }

    public async Task<List<Recommendation>> GenerateRecommendationsAsync(int userProfileId)
    {
        var profile = await _context.UserProfiles.FindAsync(userProfileId);
        if (profile == null)
            throw new ArgumentException("User profile not found", nameof(userProfileId));

        // Get all stocks
        var allStocks = await _stockService.GetAllStocksAsync();

        // Get appropriate strategy based on risk tolerance (polymorphism)
        var strategy = _strategies[profile.RiskTolerance];
        var recommendations = strategy.GetRecommendations(allStocks, profile);

        // Save recommendations to database
        var savedRecommendations = new List<Recommendation>();
        foreach (var (stock, rationale) in recommendations)
        {
            var recommendation = new Recommendation
            {
                UserProfileId = userProfileId,
                StockId = stock.Id,
                Rationale = rationale,
                CreatedAt = DateTime.UtcNow
            };

            _context.Recommendations.Add(recommendation);
            savedRecommendations.Add(recommendation);
        }

        await _context.SaveChangesAsync();
        return savedRecommendations;
    }

    public async Task<List<Recommendation>> GetRecommendationsByProfileAsync(int userProfileId)
    {
        return await _context.Recommendations
            .Include(r => r.Stock)
            .Include(r => r.UserProfile)
            .Where(r => r.UserProfileId == userProfileId)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();
    }

    public async Task<List<Recommendation>> GetAllRecommendationsAsync()
    {
        return await _context.Recommendations
            .Include(r => r.Stock)
            .Include(r => r.UserProfile)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();
    }
}


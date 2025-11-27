using System.ComponentModel.DataAnnotations;

namespace EDGAJ.Models;

/// <summary>
/// Dividend stock model.
/// Demonstrates inheritance from BaseEntity.
/// </summary>
public class Stock : BaseEntity
{
    [Required]
    [StringLength(10)]
    public string TickerSymbol { get; set; } = string.Empty;

    [Required]
    [StringLength(200)]
    public string CompanyName { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Sector { get; set; } = string.Empty;

    [Required]
    [Range(0, 100, ErrorMessage = "Dividend yield must be between 0 and 100")]
    public decimal DividendYield { get; set; }

    [Required]
    public RiskLevel RiskLevel { get; set; }

    [StringLength(1000)]
    public string Description { get; set; } = string.Empty;

    // Navigation property for recommendations
    public virtual ICollection<Recommendation> Recommendations { get; set; } = new List<Recommendation>();
}

public enum RiskLevel
{
    Low = 1,    // Conservative
    Medium = 2, // Moderate
    High = 3    // Aggressive
}


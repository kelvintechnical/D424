using System.ComponentModel.DataAnnotations;

namespace EDGAJ.Models;

/// <summary>
/// User investment profile model.
/// Demonstrates inheritance from BaseEntity.
/// </summary>
public class UserProfile : BaseEntity
{
    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(255)]
    public string Email { get; set; } = string.Empty;

    [Required]
    public RiskTolerance RiskTolerance { get; set; }

    [Required]
    [Range(0.01, double.MaxValue, ErrorMessage = "Investment amount must be a positive number")]
    public decimal InvestmentAmount { get; set; }

    // Navigation property for recommendations
    public virtual ICollection<Recommendation> Recommendations { get; set; } = new List<Recommendation>();
}

public enum RiskTolerance
{
    Conservative = 1,
    Moderate = 2,
    Aggressive = 3
}


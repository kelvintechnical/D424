using System.ComponentModel.DataAnnotations;

namespace EDGAJ.Models;

/// <summary>
/// Recommendation model linking users to recommended stocks.
/// Demonstrates inheritance from BaseEntity.
/// </summary>
public class Recommendation : BaseEntity
{
    [Required]
    public int UserProfileId { get; set; }

    [Required]
    public int StockId { get; set; }

    [Required]
    [StringLength(500)]
    public string Rationale { get; set; } = string.Empty;

    // Navigation properties
    public virtual UserProfile UserProfile { get; set; } = null!;
    public virtual Stock Stock { get; set; } = null!;
}


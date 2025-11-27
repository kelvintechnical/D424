using System.ComponentModel.DataAnnotations;

namespace EDGAJ.Models;

/// <summary>
/// Spending profile model to track user spending by category.
/// Demonstrates inheritance from BaseEntity.
/// </summary>
public class SpendingProfile : BaseEntity
{
    [Required]
    public int UserProfileId { get; set; }

    [Range(0, double.MaxValue)]
    public decimal DiningOut { get; set; }

    [Range(0, double.MaxValue)]
    public decimal CoffeeShops { get; set; }

    [Range(0, double.MaxValue)]
    public decimal GasTransportation { get; set; }

    [Range(0, double.MaxValue)]
    public decimal Groceries { get; set; }

    [Range(0, double.MaxValue)]
    public decimal Entertainment { get; set; }

    [Range(0, double.MaxValue)]
    public decimal Shopping { get; set; }

    [Range(0, double.MaxValue)]
    public decimal MonthlyExpenses { get; set; }

    // Navigation property
    public virtual UserProfile UserProfile { get; set; } = null!;
}


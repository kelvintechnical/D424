namespace EDGAJ.Models;

/// <summary>
/// Base entity class demonstrating inheritance in OOP.
/// All database entities inherit common properties from this class.
/// </summary>
public abstract class BaseEntity
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}


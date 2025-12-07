namespace Billing.Domain.Entities;

public class Currency : BaseEntity
{
    public string Code { get; set; } = string.Empty; // e.g., "USD"
    public string Name { get; set; } = string.Empty; // e.g., "US Dollar"
    public int MinorUnit { get; set; } // e.g., 2 for cents
    public bool IsActive { get; set; } = true;
}
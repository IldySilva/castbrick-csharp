namespace CastBrick.SDK.Models.Billing;

public class CreditLedgerEntry
{
    public string Id { get; set; } = default!;
    public int Amount { get; set; }
    public string Type { get; set; } = default!;
    public string Description { get; set; } = default!;
    public DateTime CreatedAt { get; set; }
}

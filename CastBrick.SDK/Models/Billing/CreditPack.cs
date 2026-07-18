namespace CastBrick.SDK.Models.Billing;

public class CreditPack
{
    public string Id { get; set; } = default!;
    public string Name { get; set; } = default!;
    public int Credits { get; set; }
    public decimal Price { get; set; }
    public string Currency { get; set; } = default!;
    public decimal PricePerSms { get; set; }
}

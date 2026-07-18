using CastBrick.SDK.Models;
using CastBrick.SDK.Models.Billing;

namespace CastBrick.SDK.Resources;

/// <summary>Billing operations.</summary>
public sealed class BillingResource
{
    private readonly CastBrickHttpClient _client;

    internal BillingResource(CastBrickHttpClient client) => _client = client;

    /// <summary>Get the current billing credit balance and configuration.</summary>
    public Task<BillingBalance> GetBalanceAsync(CancellationToken ct = default)
        => _client.GetAsync<BillingBalance>("billing/balance", ct);

    /// <summary>List available credit packages.</summary>
    public Task<IEnumerable<CreditPack>> ListPackagesAsync(CancellationToken ct = default)
        => _client.GetAsync<IEnumerable<CreditPack>>("billing/packages", ct);

    /// <summary>Initiate a credit package purchase transaction.</summary>
    public Task<InitiatePaymentResponse> InitiatePaymentAsync(InitiatePaymentRequest request, CancellationToken ct = default)
        => _client.PostAsync<InitiatePaymentResponse>("billing/payments/initiate", request, ct);

    /// <summary>List payments for the authenticated workspace.</summary>
    public Task<CursorPagedResult<PaymentInfo>> ListPaymentsAsync(
        string? cursor = null,
        int limit = 50,
        string? status = null,
        DateTime? from = null,
        DateTime? to = null,
        CancellationToken ct = default)
    {
        var url = $"billing/payments?limit={limit}";
        if (!string.IsNullOrWhiteSpace(cursor)) url += $"&cursor={Uri.EscapeDataString(cursor)}";
        if (!string.IsNullOrWhiteSpace(status)) url += $"&status={Uri.EscapeDataString(status)}";
        if (from.HasValue) url += $"&from={Uri.EscapeDataString(from.Value.ToUniversalTime().ToString("O"))}";
        if (to.HasValue)   url += $"&to={Uri.EscapeDataString(to.Value.ToUniversalTime().ToString("O"))}";

        return _client.GetAsync<CursorPagedResult<PaymentInfo>>(url, ct);
    }

    /// <summary>List balance transaction history / ledger entries.</summary>
    public Task<CursorPagedResult<CreditLedgerEntry>> ListTransactionsAsync(string? cursor = null, CancellationToken ct = default)
    {
        var url = "billing/transactions";
        if (!string.IsNullOrWhiteSpace(cursor)) url += $"?cursor={Uri.EscapeDataString(cursor)}";
        return _client.GetAsync<CursorPagedResult<CreditLedgerEntry>>(url, ct);
    }
}

using CastBrick.SDK.Models.Partners;

namespace CastBrick.SDK.Resources;

/// <summary>
/// Partner (reseller) operations: manage end clients with monthly limits, allocated SMS balance,
/// client API keys, read-only portals and monthly statements.
/// Requires a partner workspace; with an API key, it must be a Full, non-sandbox key not linked to a client.
/// </summary>
public sealed class PartnerResource
{
    private readonly CastBrickHttpClient _client;

    internal PartnerResource(CastBrickHttpClient client) => _client = client;

    /// <summary>List partner clients with usage for the period (defaults to the current month).</summary>
    public Task<PartnerClientsReport> ListClientsAsync(
        DateTime? from = null,
        DateTime? to = null,
        string? search = null,
        CancellationToken ct = default)
    {
        var q = new List<string>();
        if (from.HasValue) q.Add($"from={Uri.EscapeDataString(from.Value.ToUniversalTime().ToString("O"))}");
        if (to.HasValue) q.Add($"to={Uri.EscapeDataString(to.Value.ToUniversalTime().ToString("O"))}");
        if (!string.IsNullOrWhiteSpace(search)) q.Add($"search={Uri.EscapeDataString(search)}");
        var url = "partner/clients" + (q.Count > 0 ? "?" + string.Join("&", q) : "");
        return _client.GetAsync<PartnerClientsReport>(url, ct);
    }

    /// <summary>Export the clients report for the period as an Excel (.xlsx) file.</summary>
    public Task<byte[]> ExportClientsAsync(
        DateTime? from = null,
        DateTime? to = null,
        string? search = null,
        CancellationToken ct = default)
    {
        var q = new List<string>();
        if (from.HasValue) q.Add($"from={Uri.EscapeDataString(from.Value.ToUniversalTime().ToString("O"))}");
        if (to.HasValue) q.Add($"to={Uri.EscapeDataString(to.Value.ToUniversalTime().ToString("O"))}");
        if (!string.IsNullOrWhiteSpace(search)) q.Add($"search={Uri.EscapeDataString(search)}");
        var url = "partner/clients/export" + (q.Count > 0 ? "?" + string.Join("&", q) : "");
        return _client.GetBytesAsync(url, ct);
    }

    /// <summary>Get a client's detail (limit, balance, keys, senders and the last <paramref name="months"/> months).</summary>
    public Task<PartnerClientDetail> GetClientAsync(Guid clientId, int months = 6, CancellationToken ct = default)
        => _client.GetAsync<PartnerClientDetail>($"partner/clients/{clientId}?months={months}", ct);

    /// <summary>Create a client. Returns the new client ID.</summary>
    public async Task<Guid> CreateClientAsync(CreatePartnerClientRequest request, CancellationToken ct = default)
        => (await _client.PostAsync<IdResponse>("partner/clients", request, ct)).Id;

    /// <summary>Update a client. Optional fields left null keep their current value.</summary>
    public Task UpdateClientAsync(Guid clientId, UpdatePartnerClientRequest request, CancellationToken ct = default)
        => _client.PutAsync($"partner/clients/{clientId}", request, ct);

    /// <summary>Delete a client (its keys and senders are kept, only unlinked).</summary>
    public Task DeleteClientAsync(Guid clientId, CancellationToken ct = default)
        => _client.DeleteAsync($"partner/clients/{clientId}", ct);

    /// <summary>Pause all sends of the client without revoking its keys.</summary>
    public Task SuspendClientAsync(Guid clientId, string? reason = null, CancellationToken ct = default)
        => _client.PostAsync($"partner/clients/{clientId}/suspend", new SuspendBody { Reason = reason }, ct);

    /// <summary>Resume sends of a suspended client.</summary>
    public Task ResumeClientAsync(Guid clientId, CancellationToken ct = default)
        => _client.PostAsync($"partner/clients/{clientId}/resume", null, ct);

    /// <summary>Give (positive) or remove (negative) SMS from the client's allocated balance. Returns the new balance.</summary>
    public async Task<int> AllocateAsync(Guid clientId, int amount, string? note = null, CancellationToken ct = default)
        => (await _client.PostAsync<BalanceResponse>($"partner/clients/{clientId}/allocations",
            new AllocationBody { Amount = amount, Note = note }, ct)).Balance;

    /// <summary>Create an SMS-only API key linked to the client. The full key is only returned here.</summary>
    public Task<CreatedPartnerClientKey> CreateClientKeyAsync(Guid clientId, string? name = null, CancellationToken ct = default)
        => _client.PostAsync<CreatedPartnerClientKey>($"partner/clients/{clientId}/keys", new KeyBody { Name = name }, ct);

    /// <summary>Revoke a client API key.</summary>
    public Task RevokeClientKeyAsync(Guid clientId, Guid keyId, CancellationToken ct = default)
        => _client.DeleteAsync($"partner/clients/{clientId}/keys/{keyId}", ct);

    /// <summary>Create (or renew) the client's read-only portal link. Returns the token; the previous link stops working.</summary>
    public async Task<string> EnablePortalAsync(Guid clientId, CancellationToken ct = default)
        => (await _client.PostAsync<TokenResponse>($"partner/clients/{clientId}/portal", null, ct)).Token;

    /// <summary>Disable the client's portal link.</summary>
    public Task DisablePortalAsync(Guid clientId, CancellationToken ct = default)
        => _client.DeleteAsync($"partner/clients/{clientId}/portal", ct);

    /// <summary>Get the public, read-only portal view for a token (no authentication required by the API).</summary>
    public Task<PartnerClientPortalView> GetPortalViewAsync(string token, CancellationToken ct = default)
        => _client.GetAsync<PartnerClientPortalView>($"public/partner-portal/{Uri.EscapeDataString(token)}", ct);

    /// <summary>Get the client's monthly statement. <paramref name="period"/> is <c>yyyy-MM</c> (defaults to the current month).</summary>
    public Task<PartnerClientStatement> GetStatementAsync(Guid clientId, string? period = null, CancellationToken ct = default)
        => _client.GetAsync<PartnerClientStatement>(StatementUrl(clientId, period, "json"), ct);

    /// <summary>Download the client's monthly statement as an Excel (.xlsx) file.</summary>
    public Task<byte[]> GetStatementXlsxAsync(Guid clientId, string? period = null, CancellationToken ct = default)
        => _client.GetBytesAsync(StatementUrl(clientId, period, "xlsx"), ct);

    /// <summary>Get the client's monthly statement as printable, partner-branded HTML.</summary>
    public Task<string> GetStatementHtmlAsync(Guid clientId, string? period = null, CancellationToken ct = default)
        => _client.GetStringAsync(StatementUrl(clientId, period, "html"), ct);

    /// <summary>
    /// Import clients from a CSV stream (max 2 MB). Header must contain <c>name</c> (or <c>nome</c>);
    /// optional columns: contactName, email, phone/telefone, limit/limite, notes/notas. Separator <c>,</c> or <c>;</c>.
    /// Existing names are skipped.
    /// </summary>
    public Task<PartnerClientImportResult> ImportClientsAsync(Stream csv, string fileName = "clients.csv", CancellationToken ct = default)
        => _client.PostMultipartAsync<PartnerClientImportResult>("partner/clients/import", csv, fileName, "text/csv", ct);

    /// <summary>Import clients from a CSV file on disk. See <see cref="ImportClientsAsync(Stream, string, CancellationToken)"/>.</summary>
    public async Task<PartnerClientImportResult> ImportClientsAsync(string filePath, CancellationToken ct = default)
    {
        using var fs = File.OpenRead(filePath);
        return await ImportClientsAsync(fs, Path.GetFileName(filePath), ct);
    }

    /// <summary>Link an existing API key to a client, or unlink it with <c>null</c>.</summary>
    public Task AssignKeyAsync(Guid keyId, Guid? clientId, CancellationToken ct = default)
        => _client.PutAsync($"partner/keys/{keyId}/client", new AssignBody { ClientId = clientId }, ct);

    /// <summary>Link a sender ID to a client, or unlink it with <c>null</c>.</summary>
    public Task AssignSenderAsync(Guid senderId, Guid? clientId, CancellationToken ct = default)
        => _client.PutAsync($"partner/senders/{senderId}/client", new AssignBody { ClientId = clientId }, ct);

    private static string StatementUrl(Guid clientId, string? period, string format)
    {
        var url = $"partner/clients/{clientId}/statement?format={format}";
        if (!string.IsNullOrWhiteSpace(period)) url += $"&period={Uri.EscapeDataString(period)}";
        return url;
    }

    private sealed class IdResponse { public Guid Id { get; set; } }
    private sealed class BalanceResponse { public int Balance { get; set; } }
    private sealed class TokenResponse { public string Token { get; set; } = string.Empty; }
    private sealed class SuspendBody { public string? Reason { get; set; } }
    private sealed class AllocationBody { public int Amount { get; set; } public string? Note { get; set; } }
    private sealed class KeyBody { public string? Name { get; set; } }
    private sealed class AssignBody
    {
        [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.Never)]
        public Guid? ClientId { get; set; }
    }
}

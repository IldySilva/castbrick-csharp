using CastBrick.SDK.Models;
using CastBrick.SDK.Models.Templates;

namespace CastBrick.SDK.Resources;

/// <summary>Templates operations.</summary>
public sealed class TemplatesResource
{
    private readonly CastBrickHttpClient _client;

    internal TemplatesResource(CastBrickHttpClient client) => _client = client;

    /// <summary>List templates for the authenticated workspace.</summary>
    public Task<PagedResult<Template>> ListAsync(
        int page = 1,
        int pageSize = 20,
        CancellationToken ct = default)
    {
        return _client.GetAsync<PagedResult<Template>>($"templates?page={page}&pageSize={pageSize}", ct);
    }

    /// <summary>Create a new template.</summary>
    public Task<string> CreateAsync(CreateTemplateRequest request, CancellationToken ct = default)
        => _client.PostAsync<string>("templates", request, ct);

    /// <summary>Update an existing template.</summary>
    public Task<string> UpdateAsync(string id, UpdateTemplateRequest request, CancellationToken ct = default)
        => _client.PutAsync<string>($"templates/{id}", request, ct);

    /// <summary>Delete a template.</summary>
    public Task DeleteAsync(string id, CancellationToken ct = default)
        => _client.DeleteAsync($"templates/{id}", ct);
}

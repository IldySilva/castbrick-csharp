using CastBrick.SDK.Models.Senders;

namespace CastBrick.SDK.Resources;

/// <summary>
/// SMS sender IDs: request, track and manage sender IDs and their supporting documents.
/// Partner accounts can link a request to one of their clients (<see cref="CreateSenderRequest.PartnerClientId"/>)
/// and follow the review with the <c>SenderApproved</c> / <c>SenderRejected</c> webhooks.
/// </summary>
public sealed class SendersResource
{
    private readonly CastBrickHttpClient _client;

    internal SendersResource(CastBrickHttpClient client) => _client = client;

    /// <summary>List the account's sender IDs.</summary>
    public Task<List<Sender>> ListAsync(CancellationToken ct = default)
        => _client.GetAsync<List<Sender>>("sms/senders", ct);

    /// <summary>Get one sender ID (e.g. to follow the status of a request). 404 <c>Sender.NotFound</c> if unknown.</summary>
    public Task<Sender> GetAsync(Guid id, CancellationToken ct = default)
        => _client.GetAsync<Sender>($"sms/senders/{id}", ct);

    /// <summary>Request a new sender ID (status <c>Pending</c>). Returns the new sender record ID.</summary>
    public Task<Guid> CreateAsync(CreateSenderRequest request, CancellationToken ct = default)
        => _client.PostAsync<Guid>("sms/senders", request, ct);

    /// <summary>Update a sender ID. Renaming it sends it back to <c>Pending</c>.</summary>
    public Task UpdateAsync(Guid id, UpdateSenderRequest request, CancellationToken ct = default)
        => _client.PutAsync($"sms/senders/{id}", request, ct);

    /// <summary>Delete a sender ID.</summary>
    public Task DeleteAsync(Guid id, CancellationToken ct = default)
        => _client.DeleteAsync($"sms/senders/{id}", ct);

    /// <summary>
    /// Attach a supporting document to a sender ID request (PDF, PNG or JPEG, up to 5 MB, max 5 per sender).
    /// </summary>
    /// <param name="id">Sender record ID.</param>
    /// <param name="content">File content.</param>
    /// <param name="fileName">File name (e.g. <c>authorization.pdf</c>).</param>
    /// <param name="contentType"><c>application/pdf</c>, <c>image/png</c> or <c>image/jpeg</c>.</param>
    /// <param name="ct">Cancellation token.</param>
    public Task<SenderDocument> UploadDocumentAsync(Guid id, Stream content, string fileName, string contentType, CancellationToken ct = default)
        => _client.PostMultipartAsync<SenderDocument>($"sms/senders/{id}/documents", content, fileName, contentType, ct);

    /// <summary>List the documents attached to a sender ID.</summary>
    public Task<List<SenderDocument>> ListDocumentsAsync(Guid id, CancellationToken ct = default)
        => _client.GetAsync<List<SenderDocument>>($"sms/senders/{id}/documents", ct);

    /// <summary>Download a document's content.</summary>
    public Task<byte[]> DownloadDocumentAsync(Guid documentId, CancellationToken ct = default)
        => _client.GetBytesAsync($"sms/senders/documents/{documentId}", ct);

    /// <summary>Delete a document.</summary>
    public Task DeleteDocumentAsync(Guid documentId, CancellationToken ct = default)
        => _client.DeleteAsync($"sms/senders/documents/{documentId}", ct);
}

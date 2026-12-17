using System.Net;
using System.Text;
using System.Text.Json;
using CastBrick.SDK.Models.Senders;
using CastBrick.SDK.Models.Webhooks;

namespace CastBrick.SDK.Tests;

public class SendersTests
{
    private static readonly Guid SenderGuid = Guid.Parse("33333333-3333-3333-3333-333333333333");
    private static readonly Guid ClientId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private static readonly Guid DocId = Guid.Parse("44444444-4444-4444-4444-444444444444");

    private static (CastBrickClient, StubHandler) Create(string response = "{}", HttpStatusCode status = HttpStatusCode.OK)
    {
        var stub = new StubHandler { ResponseBody = response, Status = status };
        var cb = new CastBrickClient(new HttpClient(stub), new CastBrickOptions { ApiKey = "k", BaseUrl = "https://api.test/v1" });
        return (cb, stub);
    }

    [Fact]
    public async Task List_ParsesSenders()
    {
        var (cb, stub) = Create($$"""
            [{"id":"{{SenderGuid}}","senderId":"ACME","description":"Acme shop","status":"Rejected","isDefault":false,
              "createdAt":"2026-12-01T10:00:00Z","partnerClientId":"{{ClientId}}","partnerClientName":"Acme",
              "rejectionReason":"Brand not proven","reviewedAt":"2026-12-02T09:00:00Z"},
             {"id":"{{Guid.NewGuid()}}","senderId":"CASTBRICK","description":null,"status":"Approved","isDefault":true,
              "createdAt":"2026-11-01T10:00:00Z","partnerClientId":null,"partnerClientName":null,"rejectionReason":null,"reviewedAt":null}]
            """);
        var list = await cb.Senders.ListAsync();

        Assert.Equal(HttpMethod.Get, stub.Method);
        Assert.Equal("/v1/sms/senders", stub.Path);
        Assert.Equal(2, list.Count);
        Assert.Equal("ACME", list[0].SenderId);
        Assert.Equal(SenderStatuses.Rejected, list[0].Status);
        Assert.Equal(ClientId, list[0].PartnerClientId);
        Assert.Equal("Acme", list[0].PartnerClientName);
        Assert.Equal("Brand not proven", list[0].RejectionReason);
        Assert.NotNull(list[0].ReviewedAt);
        Assert.True(list[1].IsDefault);
        Assert.Null(list[1].Description);
        Assert.Null(list[1].PartnerClientId);
    }

    [Fact]
    public async Task Get_HitsIdRoute()
    {
        var (cb, stub) = Create($$"""{"id":"{{SenderGuid}}","senderId":"ACME","status":"Pending","isDefault":false,"createdAt":"2026-12-01T10:00:00Z"}""");
        var s = await cb.Senders.GetAsync(SenderGuid);

        Assert.Equal($"/v1/sms/senders/{SenderGuid}", stub.Path);
        Assert.Equal(SenderGuid, s.Id);
        Assert.Equal(SenderStatuses.Pending, s.Status);
    }

    [Fact]
    public async Task Get_NotFound_Throws404()
    {
        var (cb, _) = Create("""{"title":"Sender.NotFound"}""", HttpStatusCode.NotFound);
        var ex = await Assert.ThrowsAsync<CastBrickApiException>(() => cb.Senders.GetAsync(SenderGuid));
        Assert.Equal(404, ex.StatusCode);
    }

    [Fact]
    public async Task Create_SendsBody_AndReturnsIdFromJsonString()
    {
        var (cb, stub) = Create($"\"{SenderGuid}\"");
        var id = await cb.Senders.CreateAsync(new CreateSenderRequest { SenderId = "ACME", Description = "Acme shop", PartnerClientId = ClientId });

        Assert.Equal(HttpMethod.Post, stub.Method);
        Assert.Equal("/v1/sms/senders", stub.Path);
        Assert.Contains("\"senderId\":\"ACME\"", stub.Body);
        Assert.Contains("\"description\":\"Acme shop\"", stub.Body);
        Assert.Contains($"\"partnerClientId\":\"{ClientId}\"", stub.Body);
        Assert.Equal(SenderGuid, id);
    }

    [Fact]
    public async Task Create_OmitsNullOptionalFields()
    {
        var (cb, stub) = Create($"\"{SenderGuid}\"");
        await cb.Senders.CreateAsync(new CreateSenderRequest { SenderId = "ACME" });

        Assert.Equal("{\"senderId\":\"ACME\"}", stub.Body);
    }

    [Fact]
    public async Task Create_InvalidFormat_Throws400()
    {
        var (cb, _) = Create("""{"title":"Sender.InvalidFormat"}""", HttpStatusCode.BadRequest);
        var ex = await Assert.ThrowsAsync<CastBrickApiException>(() =>
            cb.Senders.CreateAsync(new CreateSenderRequest { SenderId = "THIS-IS-TOO-LONG" }));
        Assert.Equal(400, ex.StatusCode);
        Assert.Contains("Sender.InvalidFormat", ex.Message);
    }

    [Fact]
    public async Task Update_SendsPut()
    {
        var (cb, stub) = Create("true");
        await cb.Senders.UpdateAsync(SenderGuid, new UpdateSenderRequest { SenderId = "ACME2", Description = "x", IsDefault = true });

        Assert.Equal(HttpMethod.Put, stub.Method);
        Assert.Equal($"/v1/sms/senders/{SenderGuid}", stub.Path);
        Assert.Contains("\"senderId\":\"ACME2\"", stub.Body);
        Assert.Contains("\"isDefault\":true", stub.Body);
    }

    [Fact]
    public async Task Delete_SendsDelete()
    {
        var (cb, stub) = Create("true");
        await cb.Senders.DeleteAsync(SenderGuid);

        Assert.Equal(HttpMethod.Delete, stub.Method);
        Assert.Equal($"/v1/sms/senders/{SenderGuid}", stub.Path);
    }

    [Fact]
    public async Task UploadDocument_SendsMultipart()
    {
        var (cb, stub) = Create($$"""{"id":"{{DocId}}","fileName":"auth.pdf","contentType":"application/pdf","size":7,"uploadedAt":"2026-12-03T08:00:00Z"}""");
        using var file = new MemoryStream(Encoding.UTF8.GetBytes("%PDF-1."));
        var doc = await cb.Senders.UploadDocumentAsync(SenderGuid, file, "auth.pdf", "application/pdf");

        Assert.Equal(HttpMethod.Post, stub.Method);
        Assert.Equal($"/v1/sms/senders/{SenderGuid}/documents", stub.Path);
        Assert.Equal("multipart/form-data", stub.ContentType);
        Assert.Contains("name=file", stub.Body);
        Assert.Contains("auth.pdf", stub.Body);
        Assert.Contains("application/pdf", stub.Body);
        Assert.Equal(DocId, doc.Id);
        Assert.Equal(7, doc.Size);
    }

    [Fact]
    public async Task ListDocuments_Parses()
    {
        var (cb, stub) = Create($$"""[{"id":"{{DocId}}","fileName":"a.png","contentType":"image/png","size":10,"uploadedAt":"2026-12-03T08:00:00Z"}]""");
        var docs = await cb.Senders.ListDocumentsAsync(SenderGuid);

        Assert.Equal($"/v1/sms/senders/{SenderGuid}/documents", stub.Path);
        Assert.Single(docs);
        Assert.Equal("image/png", docs[0].ContentType);
    }

    [Fact]
    public async Task DownloadAndDeleteDocument_HitDocumentRoutes()
    {
        var (cb, stub) = Create("filebytes");
        var bytes = await cb.Senders.DownloadDocumentAsync(DocId);
        Assert.Equal(HttpMethod.Get, stub.Method);
        Assert.Equal($"/v1/sms/senders/documents/{DocId}", stub.Path);
        Assert.Equal("filebytes", Encoding.UTF8.GetString(bytes));

        stub.Status = HttpStatusCode.NoContent;
        stub.ResponseBody = "";
        await cb.Senders.DeleteDocumentAsync(DocId);
        Assert.Equal(HttpMethod.Delete, stub.Method);
        Assert.Equal($"/v1/sms/senders/documents/{DocId}", stub.Path);
    }

    [Fact]
    public void SenderWebhookPayload_Deserializes()
    {
        var opts = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
        var json = $$"""
            {"event":"SenderRejected","timestamp":"2026-12-02T09:00:00Z",
             "data":{"id":"{{SenderGuid}}","senderId":"ACME","status":"Rejected","rejectionReason":"Brand not proven",
                     "partnerClientId":"{{ClientId}}","reviewedAt":"2026-12-02T09:00:00Z"} }
            """;
        using var envelope = JsonDocument.Parse(json);
        Assert.Equal(WebhookEventTypes.SenderRejected, envelope.RootElement.GetProperty("event").GetString());

        var data = envelope.RootElement.GetProperty("data").Deserialize<SenderReviewedPayload>(opts)!;
        Assert.Equal(SenderGuid, data.Id);
        Assert.Equal("ACME", data.SenderId);
        Assert.Equal("Rejected", data.Status);
        Assert.Equal("Brand not proven", data.RejectionReason);
        Assert.Equal(ClientId, data.PartnerClientId);
        Assert.NotNull(data.ReviewedAt);

        Assert.Equal("SenderApproved", WebhookEventTypes.SenderApproved);
    }
}

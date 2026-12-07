using System.Net;
using System.Text;
using System.Text.Json;
using CastBrick.SDK.Models.Partners;
using CastBrick.SDK.Models.Sms;
using CastBrick.SDK.Models.Webhooks;

namespace CastBrick.SDK.Tests;

/// <summary>Records requests and replies with a canned response.</summary>
internal sealed class StubHandler : HttpMessageHandler
{
    public HttpMethod? Method;
    public string? Path;
    public string? Query;
    public string? Body;
    public string? ContentType;
    public HttpStatusCode Status = HttpStatusCode.OK;
    public string ResponseBody = "{}";
    public string ResponseType = "application/json";

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
    {
        Method = request.Method;
        Path = request.RequestUri!.AbsolutePath;
        Query = request.RequestUri.Query;
        if (request.Content != null)
        {
            Body = await request.Content.ReadAsStringAsync(ct);
            ContentType = request.Content.Headers.ContentType?.MediaType;
        }
        return new HttpResponseMessage(Status) { Content = new StringContent(ResponseBody, Encoding.UTF8, ResponseType) };
    }
}

public class PartnerTests
{
    private static readonly Guid ClientId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private static readonly Guid KeyId = Guid.Parse("22222222-2222-2222-2222-222222222222");

    private static (CastBrickClient, StubHandler) Create(string response = "{}", HttpStatusCode status = HttpStatusCode.OK)
    {
        var stub = new StubHandler { ResponseBody = response, Status = status };
        var cb = new CastBrickClient(new HttpClient(stub), new CastBrickOptions { ApiKey = "k", BaseUrl = "https://api.test/v1" });
        return (cb, stub);
    }

    [Fact]
    public async Task ListClients_ParsesReport_AndSendsFilters()
    {
        var (cb, stub) = Create("""
            {"from":"2026-12-01T00:00:00Z","to":"2026-12-07T00:00:00Z",
             "totals":{"clients":1,"sent":10,"delivered":9,"failed":1,"cost":10,"atLimit":0},
             "items":[{"id":"11111111-1111-1111-1111-111111111111","name":"Acme","monthlySmsLimit":100,"usedThisMonth":10,
                       "usesAllocation":true,"allocationBalance":50,"resalePricePerSms":12.5}]}
            """);
        var res = await cb.Partner.ListClientsAsync(search: "acme");

        Assert.Equal(HttpMethod.Get, stub.Method);
        Assert.Equal("/v1/partner/clients", stub.Path);
        Assert.Contains("search=acme", stub.Query);
        Assert.Equal(1, res.Totals.Clients);
        Assert.Equal("Acme", res.Items[0].Name);
        Assert.Equal(50, res.Items[0].AllocationBalance);
        Assert.Equal(12.5m, res.Items[0].ResalePricePerSms);
    }

    [Fact]
    public async Task GetClient_ParsesDetail()
    {
        var (cb, stub) = Create("""
            {"id":"11111111-1111-1111-1111-111111111111","name":"Acme","usedThisMonth":3,
             "keys":[{"id":"22222222-2222-2222-2222-222222222222","name":"k","key":"cb_***","permission":"Sms","isActive":true}],
             "senders":[],"months":[{"period":"2026-12","sent":3,"delivered":3,"failed":0,"cost":3}],
             "portalToken":"tok"}
            """);
        var res = await cb.Partner.GetClientAsync(ClientId, months: 3);

        Assert.Equal($"/v1/partner/clients/{ClientId}", stub.Path);
        Assert.Contains("months=3", stub.Query);
        Assert.Single(res.Keys);
        Assert.Equal("2026-12", res.Months[0].Period);
        Assert.Equal("tok", res.PortalToken);
    }

    [Fact]
    public async Task CreateClient_ReturnsId()
    {
        var (cb, stub) = Create($$"""{"id":"{{ClientId}}"}""");
        var id = await cb.Partner.CreateClientAsync(new CreatePartnerClientRequest { Name = "Acme", MonthlySmsLimit = 500 });

        Assert.Equal(HttpMethod.Post, stub.Method);
        Assert.Equal("/v1/partner/clients", stub.Path);
        Assert.Contains("\"name\":\"Acme\"", stub.Body);
        Assert.Contains("\"monthlySmsLimit\":500", stub.Body);
        Assert.Equal(ClientId, id);
    }

    [Fact]
    public async Task UpdateClient_SendsPut_OmittingNulls()
    {
        var (cb, stub) = Create("", HttpStatusCode.NoContent);
        await cb.Partner.UpdateClientAsync(ClientId, new UpdatePartnerClientRequest { Name = "Acme", ClearResalePrice = true });

        Assert.Equal(HttpMethod.Put, stub.Method);
        Assert.Equal($"/v1/partner/clients/{ClientId}", stub.Path);
        Assert.Contains("\"clearResalePrice\":true", stub.Body);
        Assert.DoesNotContain("usesAllocation", stub.Body);
    }

    [Fact]
    public async Task Delete_Suspend_Resume_HitExpectedRoutes()
    {
        var (cb, stub) = Create("", HttpStatusCode.NoContent);

        await cb.Partner.DeleteClientAsync(ClientId);
        Assert.Equal(HttpMethod.Delete, stub.Method);
        Assert.Equal($"/v1/partner/clients/{ClientId}", stub.Path);

        await cb.Partner.SuspendClientAsync(ClientId, "unpaid");
        Assert.Equal($"/v1/partner/clients/{ClientId}/suspend", stub.Path);
        Assert.Contains("\"reason\":\"unpaid\"", stub.Body);

        await cb.Partner.ResumeClientAsync(ClientId);
        Assert.Equal(HttpMethod.Post, stub.Method);
        Assert.Equal($"/v1/partner/clients/{ClientId}/resume", stub.Path);
    }

    [Fact]
    public async Task Allocate_ReturnsBalance()
    {
        var (cb, stub) = Create("""{"balance":1500}""");
        var balance = await cb.Partner.AllocateAsync(ClientId, -500, "correction");

        Assert.Equal($"/v1/partner/clients/{ClientId}/allocations", stub.Path);
        Assert.Contains("\"amount\":-500", stub.Body);
        Assert.Equal(1500, balance);
    }

    [Fact]
    public async Task ClientKeys_CreateAndRevoke()
    {
        var (cb, stub) = Create($$"""{"id":"{{KeyId}}","name":"Acme SMS","key":"cb_live_full"}""");
        var key = await cb.Partner.CreateClientKeyAsync(ClientId, "Acme SMS");
        Assert.Equal($"/v1/partner/clients/{ClientId}/keys", stub.Path);
        Assert.Equal("cb_live_full", key.Key);

        stub.Status = HttpStatusCode.NoContent;
        await cb.Partner.RevokeClientKeyAsync(ClientId, KeyId);
        Assert.Equal(HttpMethod.Delete, stub.Method);
        Assert.Equal($"/v1/partner/clients/{ClientId}/keys/{KeyId}", stub.Path);
    }

    [Fact]
    public async Task Portal_EnableAndDisable()
    {
        var (cb, stub) = Create("""{"token":"abc123"}""");
        Assert.Equal("abc123", await cb.Partner.EnablePortalAsync(ClientId));
        Assert.Equal($"/v1/partner/clients/{ClientId}/portal", stub.Path);

        stub.Status = HttpStatusCode.NoContent;
        await cb.Partner.DisablePortalAsync(ClientId);
        Assert.Equal(HttpMethod.Delete, stub.Method);
    }

    [Fact]
    public async Task GetStatement_Json()
    {
        var (cb, stub) = Create($$"""
            {"partnerName":"P","clientId":"{{ClientId}}","clientName":"Acme","period":"2026-11","billable":42,
             "days":[{"date":"2026-11-01","sms":2,"verificationsSent":1}],"senders":[{"senderId":"ACME","sms":2}]}
            """);
        var s = await cb.Partner.GetStatementAsync(ClientId, "2026-11");

        Assert.Equal($"/v1/partner/clients/{ClientId}/statement", stub.Path);
        Assert.Contains("period=2026-11", stub.Query);
        Assert.Contains("format=json", stub.Query);
        Assert.Equal(42, s.Billable);
        Assert.Equal("ACME", s.Senders[0].SenderId);
    }

    [Fact]
    public async Task GetStatement_HtmlAndXlsx()
    {
        var (cb, stub) = Create("<html>ok</html>");
        Assert.Equal("<html>ok</html>", await cb.Partner.GetStatementHtmlAsync(ClientId));
        Assert.Contains("format=html", stub.Query);

        var bytes = await cb.Partner.GetStatementXlsxAsync(ClientId);
        Assert.Contains("format=xlsx", stub.Query);
        Assert.NotEmpty(bytes);
    }

    [Fact]
    public async Task ImportClients_SendsMultipartFile()
    {
        var (cb, stub) = Create("""{"created":2,"skipped":1,"errors":[{"line":4,"message":"Falta o nome."}]}""");
        using var csv = new MemoryStream(Encoding.UTF8.GetBytes("name;limit\nAcme;100\nBeta;\n"));
        var res = await cb.Partner.ImportClientsAsync(csv, "clients.csv");

        Assert.Equal("/v1/partner/clients/import", stub.Path);
        Assert.Equal("multipart/form-data", stub.ContentType);
        Assert.Contains("name=file", stub.Body);
        Assert.Contains("Acme;100", stub.Body);
        Assert.Equal(2, res.Created);
        Assert.Equal(4, res.Errors[0].Line);
    }

    [Fact]
    public async Task AssignKeyAndSender_SendClientIdOrExplicitNull()
    {
        var (cb, stub) = Create("", HttpStatusCode.NoContent);
        await cb.Partner.AssignKeyAsync(KeyId, ClientId);
        Assert.Equal(HttpMethod.Put, stub.Method);
        Assert.Equal($"/v1/partner/keys/{KeyId}/client", stub.Path);
        Assert.Contains(ClientId.ToString(), stub.Body);

        var senderId = Guid.NewGuid();
        await cb.Partner.AssignSenderAsync(senderId, null);
        Assert.Equal($"/v1/partner/senders/{senderId}/client", stub.Path);
        Assert.Equal("{\"clientId\":null}", stub.Body);
    }

    [Fact]
    public async Task PartnerApiKeyNotAllowed_ThrowsForbidden()
    {
        var (cb, _) = Create("""{"title":"Partner.ApiKeyNotAllowed"}""", HttpStatusCode.Forbidden);
        var ex = await Assert.ThrowsAsync<CastBrickApiException>(() => cb.Partner.ListClientsAsync());
        Assert.Equal(403, ex.StatusCode);
    }

    [Fact]
    public async Task Sms_ListByPartnerClient_FiltersAndParsesPartnerClientId()
    {
        var (cb, stub) = Create($$"""
            {"items":[{"id":"{{Guid.NewGuid()}}","recipientPhone":"+244923000000","message":"hi","status":"Sent","partnerClientId":"{{ClientId}}"}],
             "totalCount":1,"pageNumber":1,"totalPages":1}
            """);
        var page = await cb.Sms.ListByPartnerClientAsync(ClientId);

        Assert.Contains($"partnerClientId={ClientId}", stub.Query);
        Assert.Equal(ClientId, page.Items[0].PartnerClientId);
    }

    [Fact]
    public void WebhookPayloads_Deserialize()
    {
        var opts = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

        var limit = JsonSerializer.Deserialize<PartnerClientLimitReachedPayload>(
            $$"""{"partnerClientId":"{{ClientId}}","name":"Acme","reason":"allocation_exhausted","used":null,"limit":null,"period":"2026-12"}""", opts)!;
        Assert.Equal(ClientId, limit.PartnerClientId);
        Assert.Equal("allocation_exhausted", limit.Reason);
        Assert.Null(limit.Limit);

        var plain = JsonSerializer.Deserialize<SmsWebhookPayload>($$"""{"messageId":"{{ClientId}}","to":"+244923000000"}""", opts)!;
        Assert.Null(plain.PartnerClientId);

        Assert.Equal("PartnerClientLimitReached", WebhookEventTypes.PartnerClientLimitReached);
    }
}

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using CastBrick.SDK;
using CastBrick.SDK.Models.Sms;
using Xunit;

namespace CastBrick.SDK.Tests;

public class MockServerFixture : IDisposable
{
    private Process? _proc;

    public MockServerFixture()
    {
        var baseUrl = Environment.GetEnvironmentVariable("CASTBRICK_BASE_URL") ?? "http://127.0.0.1:8787/v1";
        try
        {
            using var http = new HttpClient { Timeout = TimeSpan.FromMilliseconds(500) };
            var res = http.GetAsync(baseUrl.Replace("/v1", "").TrimEnd('/') + "/health").Result;
            if (res.IsSuccessStatusCode) return;
        }
        catch { }

        var dir = AppContext.BaseDirectory;
        for (int i = 0; i < 6; i++)
        {
            var candidate = Path.Combine(dir, "tools", "mock-server", "server.js");
            if (File.Exists(candidate))
            {
                _proc = Process.Start(new ProcessStartInfo
                {
                    FileName = "node",
                    Arguments = $"\"{candidate}\" 8787",
                    UseShellExecute = false,
                    CreateNoWindow = true,
                });
                // Wait until the mock server answers /health (a fixed 500 ms was flaky on CI runners).
                var healthUrl = baseUrl.Replace("/v1", "").TrimEnd('/') + "/health";
                using var probe = new HttpClient { Timeout = TimeSpan.FromMilliseconds(500) };
                for (var attempt = 0; attempt < 60; attempt++)
                {
                    try
                    {
                        if (probe.GetAsync(healthUrl).Result.IsSuccessStatusCode) break;
                    }
                    catch { }
                    System.Threading.Thread.Sleep(250);
                }
                break;
            }
            var parent = Directory.GetParent(dir);
            if (parent == null) break;
            dir = parent.FullName;
        }
    }

    public void Dispose()
    {
        try { _proc?.Kill(entireProcessTree: true); } catch { }
    }
}

public class SdkTests : IClassFixture<MockServerFixture>
{
    private static CastBrickClient GetClient()
    {
        var baseUrl = Environment.GetEnvironmentVariable("CASTBRICK_BASE_URL") ?? "http://127.0.0.1:8787/v1";
        var apiKey = Environment.GetEnvironmentVariable("CASTBRICK_API_KEY") ?? "test_api_key";
        return new CastBrickClient(new CastBrickOptions
        {
            BaseUrl = baseUrl,
            ApiKey = apiKey
        });
    }

    [Fact]
    public async Task Sms_Send_ReturnsSuccessResponse()
    {
        var cb = GetClient();
        var res = await cb.Sms.SendAsync(new SendSmsRequest
        {
            Recipients = new List<string> { "+244923000000" },
            Content = "Hello from C# SDK Test!"
        });

        Assert.NotNull(res);
        Assert.False(string.IsNullOrWhiteSpace(res.MessageId));
        Assert.Equal("Queued", res.Status);
    }

    [Fact]
    public async Task Sms_List_ReturnsMessages()
    {
        var cb = GetClient();
        var res = await cb.Sms.ListAsync(1, 10);

        Assert.NotNull(res);
        Assert.True(res.TotalCount >= 1);
        Assert.NotEmpty(res.Items);
    }

    [Fact]
    public async Task Contacts_List_ReturnsContacts()
    {
        var cb = GetClient();
        var res = await cb.Contacts.ListAsync(1, 10);

        Assert.NotNull(res);
        Assert.True(res.TotalCount >= 1);
        Assert.NotEmpty(res.Items);
        Assert.NotEqual(Guid.Empty, res.Items[0].Id);
    }

    [Fact]
    public async Task Broadcasts_List_ReturnsBroadcasts()
    {
        var cb = GetClient();
        var res = await cb.Broadcasts.ListAsync(1, 10);

        Assert.NotNull(res);
        Assert.True(res.TotalCount >= 1);
        Assert.NotEmpty(res.Items);
        Assert.NotEqual(Guid.Empty, res.Items[0].Id);
    }

    [Fact]
    public async Task Billing_GetBalance_ReturnsBalance()
    {
        var cb = GetClient();
        var res = await cb.Billing.GetBalanceAsync();

        Assert.NotNull(res);
        Assert.Equal(50000, res.Balance);
    }

    [Fact]
    public async Task Unauthorized_ThrowsCastBrickApiException()
    {
        var baseUrl = Environment.GetEnvironmentVariable("CASTBRICK_BASE_URL") ?? "http://127.0.0.1:8787/v1";
        var badClient = new CastBrickClient(new CastBrickOptions
        {
            BaseUrl = baseUrl,
            ApiKey = "invalid_key"
        });

        var ex = await Assert.ThrowsAsync<CastBrickApiException>(() =>
            badClient.Sms.SendAsync(new SendSmsRequest
            {
                Recipients = new List<string> { "+244923000000" },
                Content = "Should fail"
            })
        );

        Assert.Equal(401, ex.StatusCode);
    }
}

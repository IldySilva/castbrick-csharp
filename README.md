# CastBrick.SDK

Official .NET SDK for the [CastBrick](https://castbrick.co) API — send SMS, manage contacts and run broadcasts from any .NET or .NET Standard project.

## Installation

```bash
dotnet add package CastBrick.SDK
```

## Quick start

```csharp
using CastBrick.SDK;
using CastBrick.SDK.Models.Sms;

var cb = new CastBrickClient(new CastBrickOptions { ApiKey = "your_api_key_here" });

// Send an SMS
var result = await cb.Sms.SendAsync(new SendSmsRequest
{
    Recipients = ["+244923000000"],
    Content = "Hello from CastBrick!"
});
```

## SMS

```csharp
// Send
await cb.Sms.SendAsync(new SendSmsRequest
{
    Recipients = ["+244923000000", "+244912000000"],
    Content = "Your OTP is 1234",
    SenderId = "MyApp",                         // optional — approved Sender ID
    ScheduledAt = DateTime.UtcNow.AddHours(1),  // optional — schedule for later
    Fallback = true,                            // optional — fall back to CastBrick sender
});

// List (with optional filters)
var page = await cb.Sms.ListAsync(
    page: 1,
    pageSize: 20,
    status: "delivered",            // pending | sent | delivered | failed | scheduled
    phone: "+244923000000",
    from: new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
    to: new DateTime(2026, 6, 1, 0, 0, 0, DateTimeKind.Utc)
);
Console.WriteLine($"{page.TotalCount} messages");

// Cancel a scheduled SMS
await cb.Sms.CancelScheduledAsync(messageId);
```

## Contacts

```csharp
// List (with optional search)
var page = await cb.Contacts.ListAsync(search: "john");

// Get
var contact = await cb.Contacts.GetAsync(id);

// Create — comma or newline-separated phone numbers
await cb.Contacts.CreateAsync(new CreateContactRequest
{
    PhoneNumbers = "+244923000000,+244912000000"
});

// Delete
await cb.Contacts.DeleteAsync(id);
```

### Contact lists

```csharp
// List all
var lists = await cb.Contacts.ListListsAsync();

// Create — returns the new list ID (Guid)
var listId = await cb.Contacts.CreateListAsync("VIP Customers");

// Add / remove a contact
await cb.Contacts.AddToListAsync(listId, contact.Id);
await cb.Contacts.RemoveFromListAsync(listId, contact.Id);
```

## Broadcasts

```csharp
// Create
var id = await cb.Broadcasts.CreateAsync(new CreateBroadcastRequest
{
    Name = "Black Friday",
    Message = "50% off everything today!",
    ContactListId = listId,  // optional
    SenderId = "MyApp",      // optional
});

// Send immediately
await cb.Broadcasts.SendAsync(id);

// Update (supports scheduling)
await cb.Broadcasts.UpdateAsync(id, new UpdateBroadcastRequest
{
    Name = "Black Friday",
    Message = "50% off everything today!",
    ScheduleAt = new DateTime(2026, 11, 28, 9, 0, 0, DateTimeKind.Utc),
});

// Other operations
await cb.Broadcasts.CancelAsync(id);
var newId = await cb.Broadcasts.DuplicateAsync(id);
await cb.Broadcasts.DeleteAsync(id);

// List / get
var page = await cb.Broadcasts.ListAsync();
var broadcast = await cb.Broadcasts.GetAsync(id);
```

## Billing

```csharp
// Get current credit balance
var balance = await cb.Billing.GetBalanceAsync();

// List available credit packages
var packages = await cb.Billing.ListPackagesAsync();

// List credit consumption/transaction history
var history = await cb.Billing.ListTransactionsAsync();
```

## Segments, Templates & Webhooks

The SDK also provides native access to `cb.Segments`, `cb.Templates`, and `cb.Webhooks`.

```csharp
// Example: Create a Webhook
await cb.Webhooks.CreateAsync(new CreateWebhookRequest
{
    Url = "https://yourapp.com/webhooks/castbrick",
    Events = ["sms.delivered", "sms.failed"]
});
```

## Sender IDs

Request and track SMS sender IDs through `cb.Senders`. New requests (and renamed senders) start as `Pending` until reviewed; only `Approved` senders can be used to send. A sender ID is 1–11 characters (letters, digits, space, `.`, `-`, `&`) with at least one letter, or a numeric sender of 3–15 digits.

```csharp
using CastBrick.SDK.Models.Senders;

// Request a sender ID (partners: link it to one of your clients)
var senderId = await cb.Senders.CreateAsync(new CreateSenderRequest
{
    SenderId = "ACME",
    Description = "Acme Lda — order notifications",
    PartnerClientId = clientId, // optional, partner accounts only
});

// Attach supporting documents (PDF/PNG/JPEG, up to 5 MB, max 5 per sender)
using (var file = File.OpenRead("authorization.pdf"))
    await cb.Senders.UploadDocumentAsync(senderId, file, "authorization.pdf", "application/pdf");

var docs = await cb.Senders.ListDocumentsAsync(senderId);
byte[] pdf = await cb.Senders.DownloadDocumentAsync(docs[0].Id);
await cb.Senders.DeleteDocumentAsync(docs[0].Id);

// Track the request
var sender = await cb.Senders.GetAsync(senderId);
if (sender.Status == SenderStatuses.Rejected)
    Console.WriteLine(sender.RejectionReason);

var all = await cb.Senders.ListAsync();

// Update (renaming sends it back to Pending; Description replaces the current one)
await cb.Senders.UpdateAsync(senderId, new UpdateSenderRequest { SenderId = "ACME", Description = "Acme Lda", IsDefault = true });

await cb.Senders.DeleteAsync(senderId);
```

Errors come back as `CastBrickApiException` (e.g. 400 `Sender.Required`, `Sender.InvalidFormat`, `SenderIdAlreadyExists`; 404 `Sender.NotFound`).

Subscribe to `WebhookEventTypes.SenderApproved` / `WebhookEventTypes.SenderRejected` to be notified of the review. The envelope is `{ event, timestamp, data }`; deserialize `data` as `SenderReviewedPayload` (`Id`, `SenderId`, `Status`, `RejectionReason`, `PartnerClientId`, `ReviewedAt`).

## Partner accounts (resellers)

Partner workspaces can manage end clients through `cb.Partner`. With an API key, use a **Full**, non-sandbox key that is not linked to a client (otherwise the API returns `403 Partner.ApiKeyNotAllowed`).

```csharp
using CastBrick.SDK.Models.Partners;

// Create a client with a monthly limit
var clientId = await cb.Partner.CreateClientAsync(new CreatePartnerClientRequest
{
    Name = "Acme Lda",
    ContactEmail = "ops@acme.ao",
    MonthlySmsLimit = 5000,
    ResalePricePerSms = 12.5m,
});

// Report (current month by default) and detail
var report = await cb.Partner.ListClientsAsync(search: "acme");
var detail = await cb.Partner.GetClientAsync(clientId, months: 6);

// Update (null fields keep their current value)
await cb.Partner.UpdateClientAsync(clientId, new UpdatePartnerClientRequest { Name = "Acme Lda", UsesAllocation = true });

// Allocated SMS balance (negative removes)
int balance = await cb.Partner.AllocateAsync(clientId, 1000, "December pack");

// SMS-only key for the client (full key returned only once)
var key = await cb.Partner.CreateClientKeyAsync(clientId, "Acme production");
await cb.Partner.RevokeClientKeyAsync(clientId, key.Id);

// Link existing keys / sender IDs (null unlinks)
await cb.Partner.AssignKeyAsync(existingKeyId, clientId);
await cb.Partner.AssignSenderAsync(senderId, clientId); // or create it already linked: see "Sender IDs"

// Pause / resume all sends
await cb.Partner.SuspendClientAsync(clientId, "Unpaid invoice");
await cb.Partner.ResumeClientAsync(clientId);

// Read-only portal link for the end client
string token = await cb.Partner.EnablePortalAsync(clientId);
await cb.Partner.DisablePortalAsync(clientId);

// Monthly statement: JSON, Excel or printable HTML
var statement = await cb.Partner.GetStatementAsync(clientId, "2026-11");
byte[] xlsx = await cb.Partner.GetStatementXlsxAsync(clientId, "2026-11");
string html = await cb.Partner.GetStatementHtmlAsync(clientId, "2026-11");

// Import clients from CSV (header: name;contactName;email;phone;limit;notes — separator , or ;)
var import = await cb.Partner.ImportClientsAsync("clients.csv");
Console.WriteLine($"{import.Created} created, {import.Skipped} skipped, {import.Errors.Count} errors");

// Messages of one client
var msgs = await cb.Sms.ListByPartnerClientAsync(clientId);

// Delete (keys and senders are kept, only unlinked)
await cb.Partner.DeleteClientAsync(clientId);
```

Sends from a client key may fail with `PartnerClient.Suspended`, `PartnerClient.MonthlyLimitReached` or `PartnerClient.InsufficientBalance` (verification codes count toward the limit too).

### Partner webhooks

SMS webhook payloads include an optional `partnerClientId` only when the message belongs to a partner client (`SmsWebhookPayload.PartnerClientId`). Subscribe to `WebhookEventTypes.PartnerClientLimitReached` to know when a client is stopped:

```csharp
await cb.Webhooks.CreateAsync(new CreateWebhookRequest
{
    Endpoint = "https://yourapp.com/webhooks/castbrick",
    EventType = WebhookEventTypes.PartnerClientLimitReached,
});

// In your webhook handler
var payload = JsonSerializer.Deserialize<PartnerClientLimitReachedPayload>(body,
    new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
// payload.Reason: "monthly_limit" | "allocation_exhausted"
```

## Live interactions

`cb.Live` runs live polls, votes, word clouds, audience Q&A and quizzes. Participants answer on the web (link or QR code) at `https://castbrick.co/e/{code}`; the presenter screen is `https://castbrick.co/present/{presenterToken}` — treat the presenter token like a secret. Requires an API key with full permission (SMS-only keys get `403`).

```csharp
using CastBrick.SDK.Models.Live;

var sessionId = await cb.Live.CreateSessionAsync(new SaveLiveSessionRequest { Title = "Town hall" });
var session = await cb.Live.GetSessionAsync(sessionId);   // session.Code, session.PresenterToken, Activities
var page = await cb.Live.ListSessionsAsync(page: 1, pageSize: 20, search: "town");

var pollId = await cb.Live.CreateActivityAsync(sessionId, new SaveLiveActivityRequest
{
    Type = LiveActivityTypes.Poll,
    Title = "Which topic next?",
    Options = [new() { Label = "Pricing" }, new() { Label = "Roadmap" }, new() { Label = "Hiring" }],
    AllowMultiple = true,
    MaxChoices = 2,
});
var quizId = await cb.Live.CreateActivityAsync(sessionId, new SaveLiveActivityRequest
{
    Type = LiveActivityTypes.Quiz,
    Title = "Capital of Angola?",
    Options = [new() { Label = "Luanda", IsCorrect = true }, new() { Label = "Benguela" }],
});

await cb.Live.StartSessionAsync(sessionId);
await cb.Live.OpenActivityAsync(pollId);    // one open activity at a time
await cb.Live.CloseActivityAsync(pollId);

var results = await cb.Live.GetResultsAsync(sessionId);   // options (count/percent), words, texts, Leaderboard

// Moderation
await cb.Live.ApproveResponseAsync(responseId);           // Q&A question → shown on screen
await cb.Live.RejectResponseAsync(responseId);
await cb.Live.SetWordHiddenAsync(wordCloudId, "spam");    // hide: false shows it again

await cb.Live.EndSessionAsync(sessionId);                 // closes the open activity; cannot be undone
```

Webhook events `WebhookEventTypes.LiveSessionStarted`, `LiveActivityClosed` and `LiveSessionEnded` (payloads `LiveSessionStartedPayload`, `LiveActivityClosedPayload`, `LiveSessionEndedPayload`) carry the session and its results. They are never sent per vote.

## Error handling

All API errors throw a `CastBrickApiException`:

```csharp
try
{
    await cb.Sms.SendAsync(...);
}
catch (CastBrickApiException ex)
{
    Console.WriteLine($"{ex.StatusCode}: {ex.ResponseBody}");
    // 401 → invalid or revoked API key
    // 402 → insufficient credits
    // 422 → validation error
}
```

## ASP.NET Core / IHttpClientFactory

```csharp
// Program.cs
builder.Services.AddHttpClient<CastBrickClient>();
builder.Services.AddSingleton(new CastBrickOptions { ApiKey = "your_api_key_here" });

// Inject CastBrickClient directly into your services
```

## License

MIT

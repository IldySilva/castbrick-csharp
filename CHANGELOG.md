# Changelog

## 0.5.0 — 2026-12-17

Additive release — no breaking changes (validated against 0.4.0 with package validation).

### New Features
- **`SendersResource`** (`cb.Senders`) — request and track SMS sender IDs: `ListAsync`, `GetAsync`, `CreateAsync`, `UpdateAsync`, `DeleteAsync`, and supporting documents `UploadDocumentAsync`, `ListDocumentsAsync`, `DownloadDocumentAsync`, `DeleteDocumentAsync`. Partners can link a request to a client with `CreateSenderRequest.PartnerClientId`.
- **`Models.Senders`** — `Sender`, `SenderDocument`, `CreateSenderRequest`, `UpdateSenderRequest`, `SenderStatuses` constants.
- **`WebhookEventTypes`** — new `SenderApproved`, `SenderRejected`; typed payload `SenderReviewedPayload`.

---

## 0.4.0 — 2026-12-10

Additive release — no breaking changes (source or binary; validated against 0.3.0 with package validation).

### New Features
- **`LiveResource`** (`cb.Live`) — live interactions (polls, votes, word clouds, audience Q&A, quizzes): `ListSessionsAsync`, `CreateSessionAsync`, `GetSessionAsync`, `UpdateSessionAsync`, `DeleteSessionAsync`, `StartSessionAsync`, `EndSessionAsync`, `GetResultsAsync`, `CreateActivityAsync`, `UpdateActivityAsync`, `DeleteActivityAsync`, `OpenActivityAsync`, `CloseActivityAsync`, `ApproveResponseAsync`, `RejectResponseAsync`, `SetWordHiddenAsync`.
- **`Models.Live`** — `LiveSession`, `LiveSessionListItem`, `LiveActivity`, `LiveOption`, `SaveLiveSessionRequest`, `SaveLiveActivityRequest`, `LiveOptionInput`, `LiveSessionResults`, `LiveActivityResults`, `LiveOptionResult`, `LiveWordResult`, `LiveTextResult`, `LiveLeaderboardEntry`, `LiveActivityTypes` constants.
- **`WebhookEventTypes`** — new `LiveSessionStarted`, `LiveSessionEnded`, `LiveActivityClosed`; typed payloads `LiveSessionStartedPayload`, `LiveActivityClosedPayload`, `LiveSessionEndedPayload`.

---

## 0.3.0 — 2026-12-07

Additive release — no breaking changes (source or binary; validated against 0.2.3 with package validation).

### New Features
- **`PartnerResource`** (`cb.Partner`) — partner/reseller client management: `ListClientsAsync`, `ExportClientsAsync`, `GetClientAsync`, `CreateClientAsync`, `UpdateClientAsync`, `DeleteClientAsync`, `SuspendClientAsync`, `ResumeClientAsync`, `AllocateAsync`, `CreateClientKeyAsync`, `RevokeClientKeyAsync`, `EnablePortalAsync`, `DisablePortalAsync`, `GetPortalViewAsync`, `GetStatementAsync` / `GetStatementXlsxAsync` / `GetStatementHtmlAsync`, `ImportClientsAsync` (CSV, stream or file path), `AssignKeyAsync`, `AssignSenderAsync`.
- **`Models.Partners`** — `PartnerClient`, `PartnerClientsReport`, `PartnerClientDetail`, `PartnerClientStatement`, `PartnerClientImportResult`, `CreatedPartnerClientKey`, `PartnerClientPortalView`, request models and related types.
- **`SmsResource.ListByPartnerClientAsync()`** — list messages of one partner client.
- **`SmsMessage.PartnerClientId`** — new nullable property.
- **`WebhookEventTypes`** — string constants for webhook event types, including the new `PartnerClientLimitReached`.
- **`SmsWebhookPayload`** (with nullable `PartnerClientId`) and **`PartnerClientLimitReachedPayload`** — typed webhook payloads.

---

## 0.2.0 — 2026-07-18

### New Features
- **`BillingResource`** — added resource and models for billing operations (balance, packages, payments, transactions).
- **`SegmentsResource`** — added resource and models for audience segments management.
- **`TemplatesResource`** — added resource and models for template management.
- **`WebhooksResource`** — added resource and models for webhook configuration and logs.

---

## 0.1.3 — 2026-06-01

### Bug Fixes
- **`SmsResource.CancelScheduledAsync()`** — fixed endpoint from `POST sms/cancel-scheduled` to `DELETE sms/{id}` (was completely broken)
- **`ContactsResource.CreateListAsync()`** — now correctly returns `Task<Guid>` (the new list ID) instead of trying to deserialize a `ContactList` object
- **`ContactsResource.CreateAsync()`** — `CreateContactRequest` no longer exposes the unsupported `Emails` property; API only accepts `PhoneNumbers`
- **`ContactsResource.CreateAsync()`** — return type changed from `Task<int>` to `Task` (API returns `201 Created`, not a count)

### New Features
- **`SendSmsRequest.Fallback`** — new optional `bool?` property to control sender ID fallback behaviour
- **`SmsResource.ListAsync()`** — added `status`, `phone`, `from` and `to` optional filter parameters

### Breaking Changes
- `ContactsResource.CreateAsync()` return type: `Task<int>` → `Task`
- `ContactsResource.CreateListAsync()` return type: `Task<ContactList>` → `Task<Guid>`
- `CreateContactRequest.Emails` property removed

---

## 0.1.2

- Initial release.

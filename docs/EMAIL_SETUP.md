# Email Setup Guide

## Status

This document describes the proposed email integration for the ATS backend. The integration is not currently implemented.

## Recommended provider

Use [Resend](https://resend.com/) for transactional email.

Resend is suitable for this small project because it offers a free tier, an HTTP API, domain authentication, delivery events, templates, attachments, and idempotency support. Provider limits and pricing can change, so confirm the current free-tier limits on the [Resend pricing page](https://resend.com/pricing) before implementation or deployment.

Typical ATS messages include:

- Interview scheduled, rescheduled, or cancelled
- Candidate application received
- Candidate status updated
- Offer released
- User invitation
- Password reset

## Proposed architecture

Keep ATS workflows independent of Resend by placing the provider behind an application-owned interface.

```text
Controller or ATS workflow
    -> BaseApplication notification service
    -> IEmailSender
    -> ResendEmailSender
    -> Resend HTTP API
```

Suggested layer responsibilities:

| Project | Responsibility |
| --- | --- |
| `BusinessModelLayer` | Provider-independent email message and result models |
| `BusinessService/IService` | `IEmailSender` abstraction |
| `BusinessService/Service` | Resend HTTP API implementation |
| `BaseApplication` | ATS-specific notification workflows and template composition |
| `AtsProject` | Configuration binding and dependency injection registration |

Business workflows should depend on `IEmailSender`, not directly on Resend classes. This keeps a future provider change localized to the infrastructure implementation.

## Proposed contracts

The following examples illustrate the intended design. They are not present in the codebase.

```csharp
public sealed record EmailMessage(
    string ToAddress,
    string? ToName,
    string Subject,
    string HtmlBody,
    string TextBody,
    string? ReplyTo = null,
    string? IdempotencyKey = null);

public sealed record EmailSendResult(
    bool Accepted,
    string? ProviderMessageId,
    string? ErrorCode);

public interface IEmailSender
{
    Task<EmailSendResult> SendAsync(
        EmailMessage message,
        CancellationToken cancellationToken = default);
}
```

Do not expose provider-specific request or response objects outside `ResendEmailSender`.

## Resend account setup

1. Create a Resend account.
2. Add a dedicated sending subdomain, such as `mail.example.com`.
3. Add the SPF and DKIM records supplied by Resend to the domain's DNS configuration.
4. Add a DMARC record appropriate for the organization.
5. Wait for Resend to report the domain as verified.
6. Create an API key restricted to sending email where possible.
7. Select a sender address that can receive replies, for example:

   ```text
   ATS Notifications <notifications@mail.example.com>
   ```

Using a sending subdomain isolates email reputation from the primary domain. See the [Resend domain documentation](https://resend.com/docs/dashboard/domains/introduction) for the current DNS requirements.

## Configuration

Non-secret settings may be represented by an options class:

```csharp
public sealed class EmailOptions
{
    public const string SectionName = "Email";

    public string Provider { get; init; } = "Resend";
    public string FromAddress { get; init; } = string.Empty;
    public string FromName { get; init; } = string.Empty;
}
```

Proposed non-secret configuration:

```json
{
  "Email": {
    "Provider": "Resend",
    "FromAddress": "notifications@mail.example.com",
    "FromName": "ATS Notifications"
  }
}
```

The API key must not be committed to any configuration file. Use:

- `dotnet user-secrets` for local development
- An environment variable for normal deployment
- A managed secret store, such as Azure Key Vault, where available

The environment-variable form of the proposed configuration key is:

```text
Email__ApiKey
```

Never print or log the API key.

## HTTP integration

Use a typed or named `HttpClient` for the Resend API. The implementation should:

- Use the configured base address and bearer API key
- Send requests asynchronously
- propagate `CancellationToken`
- Set a finite timeout
- Include an idempotency key for messages that must not be duplicated
- Distinguish transient failures from permanent validation failures
- Return a provider-independent result
- Avoid logging message bodies, tokens, or unnecessary candidate PII

The Resend send-email endpoint accepts sender, recipients, subject, HTML or plain-text content, attachments, tags, and an idempotency key. Consult the [send-email API documentation](https://resend.com/docs/api-reference/emails/send-email) during implementation.

Do not use `System.Net.Mail.SmtpClient` for new implementation. If SMTP is selected instead of the HTTP API, use a modern maintained client such as MailKit and obtain approval before adding its package.

## Templates

Keep ATS-specific template composition in `BaseApplication`, separate from email transport.

Suggested initial templates:

```text
BaseApplication/Email/Templates/
    InterviewScheduled
    InterviewRescheduled
    InterviewCancelled
    CandidateStatusChanged
    PasswordReset
```

Each message should include a plain-text alternative. Encode all user-provided values before inserting them into HTML. Do not place business decisions inside a template.

## Transaction and failure behavior

The primary ATS operation should not be rolled back merely because the email provider is temporarily unavailable.

For a small initial implementation:

1. Complete and commit the main database operation.
2. Attempt to send the notification asynchronously.
3. Log a safe structured error if sending fails.
4. Return or record the notification outcome according to the approved API contract.

Do not silently report that an email was delivered. An accepted API request means the provider accepted the message; it does not guarantee delivery to the recipient's inbox.

If email becomes business-critical, use an outbox:

```text
Database transaction
    -> save ATS change
    -> save pending email record

Background worker
    -> claim pending record
    -> send email
    -> retry transient failures
    -> record provider message ID and final status
```

An outbox, worker, retry policy, or new database table requires a separate reviewed and approved plan.

## Delivery webhooks

Resend supports events including delivered, delayed, bounced, complained, and failed. Webhooks are optional for the initial version.

If webhooks are added later:

- Verify every webhook signature before processing the payload.
- Make event processing idempotent.
- Store the provider event ID to prevent duplicate processing.
- Return success only after the event is safely accepted.
- Never weaken controller authorization globally to accommodate the webhook.
- Define a retention policy for stored delivery data.

## Testing plan

### Unit tests

- Notification service creates the correct recipient, subject, and template data.
- HTML-unsafe user input is encoded.
- Cancellation tokens propagate to the sender.
- Provider errors are mapped without leaking sensitive data.
- Idempotency keys remain stable for the same business event.

### Integration tests

- Resend request serialization matches the documented API contract.
- Authentication header is configured without exposing its value.
- Success, rate-limit, validation, timeout, and server-error responses are handled.
- No real provider call is made by the normal automated test suite.

### Manual verification

- Verify SPF, DKIM, and DMARC DNS records.
- Send to controlled addresses at multiple mailbox providers.
- Confirm plain-text and HTML rendering.
- Check reply-to behavior.
- Confirm that logs contain no API keys, reset tokens, message bodies, or unnecessary PII.
- Confirm bounce and complaint handling before enabling high-volume sending.

## Security checklist

- Do not commit or print API keys.
- Do not log password-reset links, authentication tokens, or full message bodies.
- Validate recipient addresses at the application boundary.
- HTML-encode all untrusted template values.
- Do not allow clients to supply an unrestricted sender address.
- Restrict attachments by size and approved content type.
- Prevent header injection through validated structured fields.
- Apply authorization before triggering an ATS notification.
- Rate-limit endpoints that can generate email.
- Avoid disclosing whether an account exists in password-reset responses.

## Implementation phases

Any implementation must follow the repository's plan-and-approval workflow.

1. Define provider-independent models and `IEmailSender`.
2. Add approved configuration and secret-loading behavior.
3. Implement `ResendEmailSender` with a typed `HttpClient`.
4. Register the implementation through dependency injection.
5. Add one notification workflow and template, preferably interview scheduling.
6. Add unit and integration tests.
7. Verify domain authentication and delivery manually.
8. Add an outbox and webhooks later only if required.

Package additions, configuration edits, public API changes, webhook endpoints, and database migrations must be called out explicitly in the implementation plan before code is changed.

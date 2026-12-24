# Getting started

_Step 1 of 6 in the [reading order](README.md#reading-order)._

## 1. Install

```sh
dotnet add package MasonLab.DomainVerification
```

## 2. Register

Pick a prefix that names your product. It must be one label starting with an underscore.
If your existing customers already publish the record on the domain itself, use `@` instead.

```csharp
builder.Services.AddDomainVerification(options =>
{
    options.RecordPrefix = "_contoso-app-challenge";
    options.AcceptReservedNames = builder.Environment.IsDevelopment();
});
```

The settings are checked at startup.

## 3. Claim and verify

```csharp
using MasonLab.DomainVerification;

public sealed class DomainClaims(DomainVerifier verifier)
{
    public DomainChallenge? Start(string typed)
    {
        if (!DomainNames.TryNormalize(typed, out var domain) || DomainNames.IsReserved(domain))
        {
            return null;   // tell the customer it isn't a domain they can claim
        }

        return verifier.CreateChallenge(domain!);   // store it with the claim
    }

    public Task<DomainVerificationOutcome> Check(DomainChallenge stored, CancellationToken cancellationToken) =>
        verifier.VerifyAsync(stored, cancellationToken);
}
```

## How a claim works

```mermaid
sequenceDiagram
    autonumber
    actor C as Customer
    participant App as Your app
    participant V as DomainVerifier
    participant DNS as Customer's DNS

    C->>App: Claim fabrikam.com
    App->>V: CreateChallenge("fabrikam.com")
    V-->>App: Record _contoso-app-challenge.fabrikam.com, token, expiry
    App-->>C: Add this TXT record
    C->>DNS: Publish the record
    C->>App: Verify
    App->>V: VerifyAsync(challenge)
    V->>DNS: TXT lookup, no cache
    DNS-->>V: Records at the name
    V-->>App: Verified, NotFound, Mismatch, Expired or LookupFailed
```

---

<!-- nav -->
- [Documentation home](README.md)
- Next: [Claim and verify a domain](flows/claim-and-verify.md)

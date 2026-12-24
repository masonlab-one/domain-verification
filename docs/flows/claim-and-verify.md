# Claim and verify a domain

_Step 2 of 6 in the [reading order](../README.md#reading-order)._

## Normalize what the customer typed

`DomainNames.TryNormalize` trims, drops a trailing dot, turns international names into their ASCII form and lower-cases
the result. Store and compare that form.

```csharp
DomainNames.TryNormalize(" Fabrikam.COM. ", out var a);   // true, "fabrikam.com"
DomainNames.TryNormalize("bücher.example", out var b);   // true, "xn--bcher-kva.example"
DomainNames.TryNormalize("https://fabrikam.com", out _); // false: a URL, not a name
DomainNames.TryNormalize("192.168.1.10", out _);          // false: an address
```

## Create the challenge

```csharp
DomainChallenge challenge = verifier.CreateChallenge("fabrikam.com");
// challenge.RecordName  "_contoso-app-challenge.fabrikam.com"
// challenge.Token       32 characters, a-z and 2-7 (160 random bits)
// challenge.ExpiresAt   now + TokenLifetime (7 days by default)
```

Store the whole challenge with the claim. Show the customer the record name, the type (TXT) and the token. Each claim
gets its own token, so two tenants claiming the same domain can't use each other's record.

`CreateChallenge` throws `ArgumentException` for input that isn't a domain name, and for a reserved name unless
`AcceptReservedNames` is on. Check input with `TryNormalize` first.

## Verify

```csharp
var outcome = await verifier.VerifyAsync(challenge, cancellationToken);
```

| Outcome | What to tell the customer |
| --- | --- |
| `Verified` | Done. Mark the domain verified. |
| `NotFound` | No TXT record at that name yet. DNS changes can take minutes to hours; try again later. |
| `Mismatch` | A record is there but holds another value. Check for a typo or an old token. |
| `Expired` | The challenge is too old. Start again with a new one. |
| `LookupFailed` | DNS didn't answer. Nothing is known; try again later. |

Other TXT records at the same name (from another provider, or an older attempt) don't matter: any record holding the
token verifies.

---

<!-- nav -->
- Previous: [Getting started](../getting-started.md)
- [Documentation home](../README.md)
- Next: [Re-check verified domains](recheck.md)

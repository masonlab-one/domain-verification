# Re-check verified domains

_Step 3 of 6 in the [reading order](../README.md#reading-order)._

A domain can change hands after it was verified. Ask customers to keep the record in place, and re-check it now and
then, for example once a day in a background job.

```csharp
var outcome = await verifier.CheckRecordAsync(storedChallenge, cancellationToken);
```

`CheckRecordAsync` ignores the challenge's expiry, which only limits the first verification.

If a domain can hold more than one live token, for example while a customer moves to a new token, check them together.
The domain passes when any one of them is published:

```csharp
var outcome = await verifier.CheckAnyTokenAsync("contoso.com", [oldToken, newToken], cancellationToken);
```

Treat a single failure gently. `LookupFailed` says nothing about the domain, and `NotFound` can be a short DNS outage or
a migration. A common rule is to warn the customer after the first miss and remove the domain after several misses over
a few days.

---

<!-- nav -->
- Previous: [Claim and verify a domain](claim-and-verify.md)
- [Documentation home](../README.md)
- Next: [Test without DNS](test-without-dns.md)

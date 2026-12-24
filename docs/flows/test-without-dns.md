# Test without DNS

_Step 4 of 6 in the [reading order](../README.md#reading-order)._

## Reserved names

RFC 2606 and RFC 6761 set aside names for examples and tests: `example.com`, `example.net`, `example.org`, and
anything under `.example`, `.test`, `.invalid` or `.localhost`. Nobody can own them, so `CreateChallenge` refuses them
by default.

With `AcceptReservedNames` on, they are accepted and verify at once, without a DNS lookup. Turn it on in development and
in tests, so seed data and local runs can use `acme.test` or `shop.example.com`:

```csharp
options.AcceptReservedNames = builder.Environment.IsDevelopment();
```

## Replace the DNS lookup

Register your own `ITxtRecordLookup` before `AddDomainVerification`, and it is used instead of DnsClient:

```csharp
public sealed class FixedTxtRecords(Dictionary<string, string[]> records) : ITxtRecordLookup
{
    public Task<TxtRecords> LookupAsync(string name, CancellationToken cancellationToken = default) =>
        Task.FromResult(TxtRecords.Found(records.GetValueOrDefault(name, [])));
}

services.AddSingleton<ITxtRecordLookup>(new FixedTxtRecords(new() { ["_contoso-app-challenge.fabrikam.com"] = [token] }));
services.AddDomainVerification(options => options.RecordPrefix = "_contoso-app-challenge");
```

Register a `FakeTimeProvider` (from Microsoft.Extensions.TimeProvider.Testing) the same way to test expiry.

---

<!-- nav -->
- Previous: [Re-check verified domains](recheck.md)
- [Documentation home](../README.md)
- Next: [API reference](../reference.md)

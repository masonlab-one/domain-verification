# API reference

_Step 5 of 6 in the [reading order](README.md#reading-order)._

## Registration

`services.AddDomainVerification(Action<DomainVerificationOptions>)` registers `DomainVerifier`, checks the options at
startup, and adds these unless already registered:

- `ITxtRecordLookup`: `DnsClientTxtRecordLookup` on a DnsClient `LookupClient` with the cache off, a 5-second timeout
  and 2 retries, using the machine's DNS servers.
- `TimeProvider`: `TimeProvider.System`.

## `DomainVerificationOptions`

| Setting | Default | Rule |
| --- | --- | --- |
| `RecordPrefix` | | Required. One label: an underscore, then lower-case letters, digits and hyphens, not ending in a hyphen. Or `@` (`DomainVerificationOptions.DomainItself`) to put the record on the domain itself. |
| `TokenLifetime` | 7 days | Positive. How long `VerifyAsync` accepts a challenge. |
| `AcceptReservedNames` | `false` | Accept reserved names and verify them without DNS. |

## `DomainVerifier`

| Member | Behaviour |
| --- | --- |
| `CreateChallenge(domain)` | Normalizes the domain and returns a `DomainChallenge` with a fresh 160-bit base32 token. Throws `ArgumentException` for a non-domain, or a reserved name when not accepted. |
| `VerifyAsync(challenge)` | `Expired` past `ExpiresAt` (no lookup), otherwise `CheckRecordAsync`. |
| `RecordName(domain)` | The TXT record name for a normalized domain under the current prefix: `_prefix.domain`, or the domain itself for `@`. |
| `CheckRecordAsync(challenge)` | Looks up TXT at `RecordName`. `Verified` if any record, trimmed, equals the token; `NotFound` with no records or no such name; `Mismatch` otherwise; `LookupFailed` when DNS didn't answer. Reserved names verify without a lookup when accepted. |
| `CheckAnyTokenAsync(domain, tokens)` | Same outcomes as `CheckRecordAsync`, at `RecordName(domain)`, `Verified` when any one of the tokens is published. Ignores expiry. Throws `ArgumentException` for a non-domain, no tokens or a blank token. |

## `DomainChallenge`

A record: `Domain` (normalized), `RecordName`, `Token`, `ExpiresAt`. Store it as it is.

## `DomainNames`

| Member | Behaviour |
| --- | --- |
| `TryNormalize(input, out domain)` | Trimmed, no trailing dot, punycode, lower case. False unless at least two labels of letters, digits and inner hyphens, each up to 63 characters, 253 in all, and the last label not all digits. |
| `IsReserved(domain)` | True for `example.com`, `example.net`, `example.org`, `example`, `test`, `invalid`, `localhost` and their subdomains. |

## `ITxtRecordLookup` and `TxtRecords`

`LookupAsync(name)` returns `TxtRecords.Found(values)` (each record's strings joined; empty for no records or a name
that doesn't exist) or `TxtRecords.Failed` (timeout or server error).

---

<!-- nav -->
- Previous: [Test without DNS](flows/test-without-dns.md)
- [Documentation home](README.md)
- Next: [Troubleshooting and FAQ](troubleshooting.md)

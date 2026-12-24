<p align="center"><img src="https://raw.githubusercontent.com/masonlab-one/domain-verification/main/assets/logo.png" alt="MasonLab" width="96"></p>

# MasonLab.DomainVerification

[![CI](https://github.com/masonlab-one/domain-verification/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/masonlab-one/domain-verification/actions/workflows/ci.yml)
[![NuGet](https://img.shields.io/nuget/vpre/MasonLab.DomainVerification?label=NuGet)](https://www.nuget.org/packages/MasonLab.DomainVerification)
[![NuGet downloads](https://img.shields.io/nuget/dt/MasonLab.DomainVerification?label=downloads)](https://www.nuget.org/packages/MasonLab.DomainVerification)
[![.NET](https://img.shields.io/badge/.NET-10.0%20%7C%2011.0-512BD4)](https://dotnet.microsoft.com/)
[![License: MIT OR Apache-2.0](https://img.shields.io/badge/license-MIT%20OR%20Apache--2.0-blue)](https://github.com/masonlab-one/domain-verification#licence)
[![Docs](https://img.shields.io/badge/docs-docs.masonlab.one-2563EB)](https://docs.masonlab.one/packages/domain-verification/)

Prove that a customer controls a domain before you trust it, with a DNS TXT record.

Multi-tenant apps need this for custom domains, for "everyone at contoso.com signs in with Contoso's SSO", and for
sending mail as a customer's domain. The check is simple to describe and easy to get wrong: tokens that are too short or
reused, records at the domain's root that clash with SPF and other providers, a resolver cache that hides the record
the customer just added, and test runs that need real DNS.

`MasonLab.DomainVerification` issues a random token under your own `_name-challenge` label, as the IETF
[domain verification guidance](https://datatracker.ietf.org/doc/draft-ietf-dnsop-domain-verification-techniques/)
recommends, and checks it with a fresh lookup.

```csharp
builder.Services.AddDomainVerification(options => options.RecordPrefix = "_contoso-app-challenge");

// When a customer claims a domain
if (!DomainNames.TryNormalize(input, out var domain)) { return "That isn't a domain name."; }
var challenge = verifier.CreateChallenge(domain!);
// Show: add a TXT record named _contoso-app-challenge.fabrikam.com with the value jbswy3dpehpk3pxp...

// When they click "Verify"
var outcome = await verifier.VerifyAsync(challenge);   // Verified, NotFound, Mismatch, Expired or LookupFailed
```

Targets .NET 10 and 11. Depends on [DnsClient](https://www.nuget.org/packages/DnsClient) and
Microsoft.Extensions.Options.

## Install

```sh
dotnet add package MasonLab.DomainVerification
```

## What's in it

| Type | What it does |
| --- | --- |
| `DomainVerifier` | Creates challenges (160-bit token, expiry) and checks them; re-checks a verified domain later. |
| `DomainNames` | Normalizes typed input (trims, lower-cases, punycode for international names) and spots reserved test names. |
| `DomainVerificationOutcome` | `Verified`, `NotFound`, `Mismatch`, `Expired` or `LookupFailed`, so you can tell the customer what to fix. |
| `ITxtRecordLookup` | The DNS seam. DnsClient with its cache off by default; swap it in tests. |

**Tests and local runs need no DNS.** Turn on `AcceptReservedNames` in development, and the names reserved for
examples and tests (`example.com`, anything under `.test` or `.localhost`) are accepted and count as verified.

## Documentation

The full guide is on [docs.masonlab.one](https://docs.masonlab.one/packages/domain-verification/). Start with
[Getting started](https://github.com/masonlab-one/domain-verification/blob/main/docs/getting-started.md).

## Licence

Licensed under either of [MIT](https://github.com/masonlab-one/domain-verification/blob/main/LICENSE-MIT) or
[Apache-2.0](https://github.com/masonlab-one/domain-verification/blob/main/LICENSE-APACHE), at your option.

## Contributing

See [CONTRIBUTING.md](https://github.com/masonlab-one/domain-verification/blob/main/CONTRIBUTING.md). Security
issues: [SECURITY.md](https://github.com/masonlab-one/domain-verification/blob/main/SECURITY.md).

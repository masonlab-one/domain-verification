# MasonLab.DomainVerification documentation

How the package works, from the first claim to periodic re-checks. The project
[README](https://github.com/masonlab-one/domain-verification#readme) has the short pitch.

## Reading order

New to the package? Read [Getting started](getting-started.md) first. Every page ends with links to the previous and
next page in this order.

| Step | Page | What it covers |
| --- | --- | --- |
| 1 | [Getting started](getting-started.md) | Install, register, and the whole claim in one example. |
| 2 | [Claim and verify a domain](flows/claim-and-verify.md) | From typed input to a verified domain, and what to tell the customer at each outcome. |
| 3 | [Re-check verified domains](flows/recheck.md) | Catching a domain that changed hands. |
| 4 | [Test without DNS](flows/test-without-dns.md) | Reserved names, and replacing the DNS lookup. |
| 5 | [API reference](reference.md) | Every public type and setting. |
| 6 | [Troubleshooting and FAQ](troubleshooting.md) | Records that don't verify, and common questions. |

## Terms

- **Challenge:** a record name and a random token that the customer publishes to prove control.
- **Record prefix:** your own label, starting with an underscore, that every challenge record goes under.
- **Reserved names:** names that RFC 2606 and RFC 6761 set aside for examples and tests, which nobody can own.

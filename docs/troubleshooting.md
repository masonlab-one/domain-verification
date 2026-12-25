# Troubleshooting and FAQ

_Step 6 of 6 in the [reading order](README.md#reading-order)._

## The customer added the record, but the result is `NotFound`

- **The provider added the domain again.** Many DNS panels append the zone, so entering
  `_contoso-app-challenge.fabrikam.com` creates `_contoso-app-challenge.fabrikam.com.fabrikam.com`. Tell customers to
  enter only `_contoso-app-challenge` as the name.
- **It hasn't spread yet.** New records usually appear within minutes, but some providers take hours.
- **Wrong zone.** For `shop.fabrikam.com`, the record goes at `_contoso-app-challenge.shop.fabrikam.com`.

## The result is `Mismatch`

A record exists at the name but holds another value: a typo, quotes copied into the value, or the token from an
earlier attempt. The comparison trims spaces but is otherwise exact, character for character, including non-ASCII ones.

## The result is `LookupFailed`

The DNS servers didn't answer in time or returned an error. It says nothing about the domain; retry later. In a
container, check that the host's DNS servers are reachable.

## Why a prefix instead of a record at the domain's root?

Records at the root are crowded (SPF, other providers' tokens), some providers limit them, and they are visible to
everyone looking at the domain. A record under your own underscore label is clearly yours and can't clash with a host
name.

If your customers already publish their tokens at the root, set `RecordPrefix` to `@` so existing records keep
verifying. New customers then publish at the root too.

## Should a verified domain stay verified forever?

No. Domains expire and change hands. See [Re-check verified domains](flows/recheck.md).

---

<!-- nav -->
- Previous: [API reference](reference.md)
- [Documentation home](README.md)

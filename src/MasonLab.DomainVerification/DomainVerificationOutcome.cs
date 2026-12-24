namespace MasonLab.DomainVerification;

/// <summary>The result of checking a domain's TXT record.</summary>
public enum DomainVerificationOutcome
{
    /// <summary>A TXT record at the challenge name holds the token.</summary>
    Verified,

    /// <summary>The challenge expired before it was verified. Issue a new one.</summary>
    Expired,

    /// <summary>The name has no TXT record yet. DNS changes can take minutes to hours; ask the customer to retry later.</summary>
    NotFound,

    /// <summary>TXT records exist at the name, but none holds the token: a typo, or an old token.</summary>
    Mismatch,

    /// <summary>The DNS lookup failed (timeout or server error), so nothing is known. Retry later.</summary>
    LookupFailed,
}

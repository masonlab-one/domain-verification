namespace MasonLab.DomainVerification;

/// <summary>
/// What a customer must publish to prove they control <see cref="Domain"/>: a TXT record named
/// <see cref="RecordName"/> holding <see cref="Token"/>. Store it with the claim, and show the customer both values.
/// </summary>
/// <param name="Domain">The domain being claimed, normalized (lower case, ASCII, no trailing dot).</param>
/// <param name="RecordName">The full name of the TXT record, such as <c>_example-challenge.contoso.com</c>.</param>
/// <param name="Token">The random value the record must hold.</param>
/// <param name="ExpiresAt">When the challenge can no longer be verified.</param>
public sealed record DomainChallenge(string Domain, string RecordName, string Token, DateTimeOffset ExpiresAt);

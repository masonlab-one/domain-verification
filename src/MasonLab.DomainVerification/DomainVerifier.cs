using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;

namespace MasonLab.DomainVerification;

/// <summary>Issues domain challenges and checks them against DNS.</summary>
public sealed class DomainVerifier(IOptions<DomainVerificationOptions> options, ITxtRecordLookup lookup, TimeProvider timeProvider)
{
    private const int TokenBytes = 20;
    private const string Base32Alphabet = "abcdefghijklmnopqrstuvwxyz234567";

    private readonly DomainVerificationOptions settings = options.Value;

    /// <summary>
    /// A new challenge for <paramref name="domain"/>, with a 160-bit random token. Call
    /// <see cref="DomainNames.TryNormalize"/> on customer input first; this throws for input that isn't a host name, and
    /// for a reserved name unless <see cref="DomainVerificationOptions.AcceptReservedNames"/> is on.
    /// </summary>
    public DomainChallenge CreateChallenge(string domain)
    {
        if (!DomainNames.TryNormalize(domain, out var name))
        {
            throw new ArgumentException($"'{domain}' is not a domain name. Check it with DomainNames.TryNormalize first.", nameof(domain));
        }

        if (DomainNames.IsReserved(name) && !settings.AcceptReservedNames)
        {
            throw new ArgumentException($"'{name}' is reserved for examples and tests and can't be claimed.", nameof(domain));
        }

        var token = Base32(RandomNumberGenerator.GetBytes(TokenBytes));
        return new DomainChallenge(name!, RecordName(name!), token, timeProvider.GetUtcNow() + settings.TokenLifetime);
    }

    /// <summary>
    /// Checks a challenge: <see cref="DomainVerificationOutcome.Expired"/> past its expiry, otherwise the result of
    /// <see cref="CheckRecordAsync(DomainChallenge, CancellationToken)"/>.
    /// </summary>
    public Task<DomainVerificationOutcome> VerifyAsync(DomainChallenge challenge, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(challenge);
        return timeProvider.GetUtcNow() > challenge.ExpiresAt
            ? Task.FromResult(DomainVerificationOutcome.Expired)
            : CheckRecordAsync(challenge, cancellationToken);
    }

    /// <summary>
    /// Checks that the record is still published, whatever the expiry. Use it to re-check verified domains now and
    /// then, since a domain can change hands.
    /// </summary>
    public Task<DomainVerificationOutcome> CheckRecordAsync(DomainChallenge challenge, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(challenge);
        return CheckAsync(challenge.Domain, challenge.RecordName, [challenge.Token], cancellationToken);
    }

    /// <summary>
    /// Checks that the record for <paramref name="domain"/> (named from the current
    /// <see cref="DomainVerificationOptions.RecordPrefix"/>) holds any one of <paramref name="tokens"/>, whatever their
    /// expiry. Use it when a domain may hold more than one live token, such as during a token change.
    /// </summary>
    public Task<DomainVerificationOutcome> CheckAnyTokenAsync(string domain, IReadOnlyCollection<string> tokens, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(tokens);
        if (!DomainNames.TryNormalize(domain, out var name))
        {
            throw new ArgumentException($"'{domain}' is not a domain name. Check it with DomainNames.TryNormalize first.", nameof(domain));
        }

        if (tokens.Count == 0 || tokens.Any(string.IsNullOrWhiteSpace))
        {
            throw new ArgumentException("Give at least one token, and no blank ones.", nameof(tokens));
        }

        return CheckAsync(name!, RecordName(name!), tokens, cancellationToken);
    }

    /// <summary>
    /// The full TXT record name for <paramref name="domain"/> (already normalized): the prefix label in front of it, or
    /// the domain itself when the prefix is <see cref="DomainVerificationOptions.DomainItself"/>.
    /// </summary>
    public string RecordName(string domain)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(domain);
        return settings.RecordPrefix == DomainVerificationOptions.DomainItself ? domain : $"{settings.RecordPrefix}.{domain}";
    }

    private async Task<DomainVerificationOutcome> CheckAsync(string domain, string recordName, IReadOnlyCollection<string> tokens, CancellationToken cancellationToken)
    {
        if (settings.AcceptReservedNames && DomainNames.IsReserved(domain))
        {
            return DomainVerificationOutcome.Verified;
        }

        var records = await lookup.LookupAsync(recordName, cancellationToken).ConfigureAwait(false);
        if (!records.Succeeded)
        {
            return DomainVerificationOutcome.LookupFailed;
        }

        if (records.Values.Count == 0)
        {
            return DomainVerificationOutcome.NotFound;
        }

        // UTF-8 keeps every character distinct; ASCII would turn each non-ASCII one into '?'.
        var expected = tokens.Select(token => Encoding.UTF8.GetBytes(token.Trim())).ToArray();
        return records.Values
            .Select(value => Encoding.UTF8.GetBytes(value.Trim()))
            .Any(actual => expected.Any(token => CryptographicOperations.FixedTimeEquals(actual, token)))
            ? DomainVerificationOutcome.Verified
            : DomainVerificationOutcome.Mismatch;
    }

    private static string Base32(byte[] bytes)
    {
        var text = new StringBuilder((bytes.Length * 8 + 4) / 5);
        int buffer = 0, bits = 0;
        foreach (var b in bytes)
        {
            buffer = (buffer << 8) | b;
            bits += 8;
            while (bits >= 5)
            {
                text.Append(Base32Alphabet[(buffer >> (bits - 5)) & 31]);
                bits -= 5;
            }
        }

        if (bits > 0)
        {
            text.Append(Base32Alphabet[(buffer << (5 - bits)) & 31]);
        }

        return text.ToString();
    }
}

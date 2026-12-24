using Microsoft.Extensions.Options;
using Microsoft.Extensions.Time.Testing;

namespace MasonLab.DomainVerification.Tests;

public sealed class DomainVerifierTests
{
    private readonly FakeTimeProvider clock = new(new DateTimeOffset(2026, 12, 24, 10, 0, 0, TimeSpan.Zero));
    private readonly FakeTxtRecordLookup dns = new();

    private DomainVerifier Verifier(bool acceptReserved = false, string prefix = "_acme-challenge") => new(
        Options.Create(new DomainVerificationOptions { RecordPrefix = prefix, AcceptReservedNames = acceptReserved }),
        dns,
        clock);

    [Fact]
    public void A_challenge_names_the_record_under_the_prefix_and_holds_a_160_bit_token()
    {
        var challenge = Verifier().CreateChallenge("Contoso.com");

        Assert.Equal("contoso.com", challenge.Domain);
        Assert.Equal("_acme-challenge.contoso.com", challenge.RecordName);
        Assert.Matches("^[a-z2-7]{32}$", challenge.Token);
        Assert.Equal(clock.GetUtcNow().AddDays(7), challenge.ExpiresAt);
        Assert.NotEqual(challenge.Token, Verifier().CreateChallenge("contoso.com").Token);
    }

    [Fact]
    public async Task Verifies_when_a_record_holds_the_token_among_others()
    {
        var challenge = Verifier().CreateChallenge("contoso.com");
        dns.Answers[challenge.RecordName] = TxtRecords.Found(["v=spf1 -all", $" {challenge.Token} "]);

        Assert.Equal(DomainVerificationOutcome.Verified, await Verifier().VerifyAsync(challenge, TestContext.Current.CancellationToken));
        Assert.Equal(["_acme-challenge.contoso.com"], dns.Asked);
    }

    [Fact]
    public async Task Tells_a_missing_record_from_a_wrong_one_and_from_a_failed_lookup()
    {
        var verifier = Verifier();
        var challenge = verifier.CreateChallenge("contoso.com");
        var cancellation = TestContext.Current.CancellationToken;

        Assert.Equal(DomainVerificationOutcome.NotFound, await verifier.VerifyAsync(challenge, cancellation));

        dns.Answers[challenge.RecordName] = TxtRecords.Found(["an-old-token"]);
        Assert.Equal(DomainVerificationOutcome.Mismatch, await verifier.VerifyAsync(challenge, cancellation));

        dns.Answers[challenge.RecordName] = TxtRecords.Failed;
        Assert.Equal(DomainVerificationOutcome.LookupFailed, await verifier.VerifyAsync(challenge, cancellation));
    }

    [Fact]
    public async Task An_expired_challenge_is_not_looked_up_but_its_record_can_still_be_rechecked()
    {
        var verifier = Verifier();
        var challenge = verifier.CreateChallenge("contoso.com");
        dns.Answers[challenge.RecordName] = TxtRecords.Found([challenge.Token]);
        clock.Advance(TimeSpan.FromDays(7) + TimeSpan.FromSeconds(1));

        Assert.Equal(DomainVerificationOutcome.Expired, await verifier.VerifyAsync(challenge, TestContext.Current.CancellationToken));
        Assert.Empty(dns.Asked);
        Assert.Equal(DomainVerificationOutcome.Verified, await verifier.CheckRecordAsync(challenge, TestContext.Current.CancellationToken));
    }

    [Fact]
    public void Refuses_input_that_is_not_a_domain_and_reserved_names_unless_accepted()
    {
        Assert.Throws<ArgumentException>(() => Verifier().CreateChallenge("https://contoso.com"));
        var reserved = Assert.Throws<ArgumentException>(() => Verifier().CreateChallenge("acme.test"));
        Assert.Contains("reserved", reserved.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Reserved_names_pass_without_dns_when_accepted()
    {
        var verifier = Verifier(acceptReserved: true);
        var challenge = verifier.CreateChallenge("acme.example.com");

        Assert.Equal(DomainVerificationOutcome.Verified, await verifier.VerifyAsync(challenge, TestContext.Current.CancellationToken));
        Assert.Empty(dns.Asked);
    }

    [Fact]
    public async Task With_the_at_prefix_the_record_sits_on_the_domain_itself()
    {
        var verifier = Verifier(prefix: DomainVerificationOptions.DomainItself);
        var challenge = verifier.CreateChallenge("Contoso.com");
        dns.Answers["contoso.com"] = TxtRecords.Found(["v=spf1 -all", challenge.Token]);

        Assert.Equal("contoso.com", challenge.RecordName);
        Assert.Equal("contoso.com", verifier.RecordName("contoso.com"));
        Assert.Equal(DomainVerificationOutcome.Verified, await verifier.VerifyAsync(challenge, TestContext.Current.CancellationToken));
        Assert.Equal(["contoso.com"], dns.Asked);
    }

    [Fact]
    public async Task A_domain_check_passes_when_any_one_of_several_tokens_is_published()
    {
        var verifier = Verifier();
        var cancellation = TestContext.Current.CancellationToken;
        dns.Answers["_acme-challenge.contoso.com"] = TxtRecords.Found(["new-token"]);

        Assert.Equal(DomainVerificationOutcome.Verified, await verifier.CheckAnyTokenAsync("Contoso.com.", ["old-token", "new-token"], cancellation));
        Assert.Equal(DomainVerificationOutcome.Mismatch, await verifier.CheckAnyTokenAsync("contoso.com", ["old-token"], cancellation));
        Assert.Equal(DomainVerificationOutcome.NotFound, await verifier.CheckAnyTokenAsync("fabrikam.com", ["old-token"], cancellation));
        Assert.Equal(["_acme-challenge.contoso.com", "_acme-challenge.contoso.com", "_acme-challenge.fabrikam.com"], dns.Asked);
    }

    [Fact]
    public async Task Different_non_ascii_tokens_of_the_same_length_do_not_match()
    {
        var verifier = Verifier();
        var cancellation = TestContext.Current.CancellationToken;
        dns.Answers["_acme-challenge.contoso.com"] = TxtRecords.Found(["абвг"]);

        Assert.Equal(DomainVerificationOutcome.Mismatch, await verifier.CheckAnyTokenAsync("contoso.com", ["ключ"], cancellation));
        Assert.Equal(DomainVerificationOutcome.Verified, await verifier.CheckAnyTokenAsync("contoso.com", ["абвг"], cancellation));
    }

    [Fact]
    public async Task A_domain_check_refuses_bad_input_and_passes_reserved_names_when_accepted()
    {
        var cancellation = TestContext.Current.CancellationToken;
        await Assert.ThrowsAsync<ArgumentException>(() => Verifier().CheckAnyTokenAsync("https://contoso.com", ["token"], cancellation));
        await Assert.ThrowsAsync<ArgumentException>(() => Verifier().CheckAnyTokenAsync("contoso.com", [], cancellation));
        await Assert.ThrowsAsync<ArgumentException>(() => Verifier().CheckAnyTokenAsync("contoso.com", [" "], cancellation));

        Assert.Equal(DomainVerificationOutcome.Verified, await Verifier(acceptReserved: true).CheckAnyTokenAsync("acme.test", ["token"], cancellation));
        Assert.Empty(dns.Asked);
    }
}

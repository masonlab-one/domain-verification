using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace MasonLab.DomainVerification.Tests;

public sealed class RegistrationTests
{
    [Fact]
    public void Resolves_the_verifier_with_dnsclient_and_the_system_clock()
    {
        using var provider = new ServiceCollection()
            .AddDomainVerification(options => options.RecordPrefix = "_acme-challenge")
            .BuildServiceProvider();

        Assert.NotNull(provider.GetRequiredService<DomainVerifier>());
        Assert.IsType<DnsClientTxtRecordLookup>(provider.GetRequiredService<ITxtRecordLookup>());
        Assert.Same(TimeProvider.System, provider.GetRequiredService<TimeProvider>());
    }

    [Fact]
    public void Keeps_a_lookup_registered_first()
    {
        var fake = new FakeTxtRecordLookup();
        using var provider = new ServiceCollection()
            .AddSingleton<ITxtRecordLookup>(fake)
            .AddDomainVerification(options => options.RecordPrefix = "_acme-challenge")
            .BuildServiceProvider();

        Assert.Same(fake, provider.GetRequiredService<ITxtRecordLookup>());
    }

    [Theory]
    [InlineData("")]
    [InlineData("acme-challenge")]
    [InlineData("_Acme")]
    [InlineData("_acme.challenge")]
    [InlineData("_acme-")]
    [InlineData("@.")]
    public void Refuses_a_prefix_that_is_not_one_underscore_label(string prefix)
    {
        using var provider = new ServiceCollection()
            .AddDomainVerification(options => options.RecordPrefix = prefix)
            .BuildServiceProvider();

        var failure = Assert.Throws<OptionsValidationException>(() => provider.GetRequiredService<IOptions<DomainVerificationOptions>>().Value);
        Assert.Contains("RecordPrefix", failure.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Refuses_a_lifetime_that_is_not_positive()
    {
        using var provider = new ServiceCollection()
            .AddDomainVerification(options =>
            {
                options.RecordPrefix = "_acme-challenge";
                options.TokenLifetime = TimeSpan.Zero;
            })
            .BuildServiceProvider();

        Assert.Throws<OptionsValidationException>(() => provider.GetRequiredService<IOptions<DomainVerificationOptions>>().Value);
    }
}

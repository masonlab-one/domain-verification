namespace MasonLab.DomainVerification.Tests;

public sealed class DomainNamesTests
{
    [Theory]
    [InlineData(" Contoso.COM. ", "contoso.com")]
    [InlineData("shop.contoso.co.uk", "shop.contoso.co.uk")]
    [InlineData("bücher.example", "xn--bcher-kva.example")]
    [InlineData("xn--bcher-kva.de", "xn--bcher-kva.de")]
    [InlineData("a-b.io", "a-b.io")]
    public void Normalizes_typed_names(string input, string expected)
    {
        Assert.True(DomainNames.TryNormalize(input, out var domain));
        Assert.Equal(expected, domain);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("contoso")]
    [InlineData("https://contoso.com")]
    [InlineData("contoso.com/path")]
    [InlineData("conto so.com")]
    [InlineData("-contoso.com")]
    [InlineData("contoso-.com")]
    [InlineData("contoso..com")]
    [InlineData("192.168.1.10")]
    [InlineData("under_score.com")]
    public void Refuses_what_is_not_a_host_name(string? input)
    {
        Assert.False(DomainNames.TryNormalize(input, out var domain));
        Assert.Null(domain);
    }

    [Fact]
    public void Refuses_a_label_longer_than_63_characters()
    {
        Assert.False(DomainNames.TryNormalize(new string('a', 64) + ".com", out _));
        Assert.True(DomainNames.TryNormalize(new string('a', 63) + ".com", out _));
    }

    [Theory]
    [InlineData("example.com", true)]
    [InlineData("shop.example.org", true)]
    [InlineData("acme.test", true)]
    [InlineData("app.localhost", true)]
    [InlineData("x.invalid", true)]
    [InlineData("Example.NET.", true)]
    [InlineData("myexample.com", false)]
    [InlineData("contoso.com", false)]
    [InlineData("testing.io", false)]
    [InlineData("", false)]
    public void Knows_the_names_reserved_for_examples_and_tests(string domain, bool reserved)
    {
        Assert.Equal(reserved, DomainNames.IsReserved(domain));
    }
}

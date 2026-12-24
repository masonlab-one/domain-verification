using DnsClient;

namespace MasonLab.DomainVerification.Tests;

public sealed class DnsClientTxtRecordLookupTests
{
    [Fact]
    public async Task Joins_the_strings_of_each_record()
    {
        var (client, fake) = FakeLookupClient.Create();
        fake.Respond = _ => new FakeDnsResponse(DnsHeaderResponseCode.NoError, ["abc", "def"], ["v=spf1 -all"]);

        var records = await new DnsClientTxtRecordLookup(client).LookupAsync("_acme-challenge.contoso.com", TestContext.Current.CancellationToken);

        Assert.True(records.Succeeded);
        Assert.Equal(["abcdef", "v=spf1 -all"], records.Values);
    }

    [Fact]
    public async Task A_name_that_does_not_exist_is_an_answer_with_no_records()
    {
        var (client, fake) = FakeLookupClient.Create();
        fake.Respond = _ => new FakeDnsResponse(DnsHeaderResponseCode.NotExistentDomain);

        var records = await new DnsClientTxtRecordLookup(client).LookupAsync("_acme-challenge.contoso.com", TestContext.Current.CancellationToken);

        Assert.True(records.Succeeded);
        Assert.Empty(records.Values);
    }

    [Fact]
    public async Task A_server_failure_or_timeout_is_a_failed_lookup()
    {
        var (client, fake) = FakeLookupClient.Create();
        fake.Respond = _ => new FakeDnsResponse(DnsHeaderResponseCode.ServerFailure);
        var lookup = new DnsClientTxtRecordLookup(client);

        Assert.False((await lookup.LookupAsync("_acme-challenge.contoso.com", TestContext.Current.CancellationToken)).Succeeded);

        fake.Respond = _ => throw new DnsResponseException("timed out");
        Assert.False((await lookup.LookupAsync("_acme-challenge.contoso.com", TestContext.Current.CancellationToken)).Succeeded);
    }
}

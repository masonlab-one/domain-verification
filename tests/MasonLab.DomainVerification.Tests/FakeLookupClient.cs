using System.Reflection;
using DnsClient;

namespace MasonLab.DomainVerification.Tests;

/// <summary>An <see cref="ILookupClient"/> whose QueryAsync answers with a set response or throws a set exception.</summary>
public class FakeLookupClient : DispatchProxy
{
    public Func<string, IDnsQueryResponse> Respond { get; set; } = _ => throw new InvalidOperationException("No response set.");

    public static (ILookupClient Client, FakeLookupClient Fake) Create()
    {
        var client = Create<ILookupClient, FakeLookupClient>();
        return (client, (FakeLookupClient)(object)client);
    }

    protected override object? Invoke(MethodInfo? targetMethod, object?[]? args)
    {
        if (targetMethod?.Name != nameof(ILookupClient.QueryAsync) || args is null || args.Length != 4)
        {
            throw new NotSupportedException(targetMethod?.Name);
        }

        Assert.Equal(QueryType.TXT, args[1]);
        return Task.FromResult(Respond((string)args[0]!));
    }
}

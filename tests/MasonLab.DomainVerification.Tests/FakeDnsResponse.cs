using DnsClient;
using DnsClient.Protocol;

namespace MasonLab.DomainVerification.Tests;

/// <summary>A DNS answer with a response code and TXT records.</summary>
internal sealed class FakeDnsResponse(DnsHeaderResponseCode code, params string[][] txt) : IDnsQueryResponse
{
    public IReadOnlyList<DnsQuestion> Questions => [];

    public IReadOnlyList<DnsResourceRecord> Additionals => [];

    public IEnumerable<DnsResourceRecord> AllRecords => Answers;

    public IReadOnlyList<DnsResourceRecord> Answers { get; } =
        [.. txt.Select(strings => new TxtRecord(new ResourceRecordInfo("name.", ResourceRecordType.TXT, QueryClass.IN, 60, 0), strings, strings))];

    public IReadOnlyList<DnsResourceRecord> Authorities => [];

    public string AuditTrail => string.Empty;

    public string ErrorMessage => code.ToString();

    public bool HasError => code != DnsHeaderResponseCode.NoError;

    public DnsResponseHeader Header { get; } = new(1, (ushort)code, 1, txt.Length, 0, 0);

    public int MessageSize => 0;

    public NameServer NameServer => new(System.Net.IPAddress.Loopback);

    public DnsQuerySettings Settings => new(new LookupClientOptions());
}

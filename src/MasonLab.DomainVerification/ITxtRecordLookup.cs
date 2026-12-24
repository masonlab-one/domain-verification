namespace MasonLab.DomainVerification;

/// <summary>Reads TXT records. The package uses DnsClient; replace it in tests or to use another resolver.</summary>
public interface ITxtRecordLookup
{
    /// <summary>The TXT records at <paramref name="name"/>, read fresh rather than from a cache.</summary>
    Task<TxtRecords> LookupAsync(string name, CancellationToken cancellationToken = default);
}

namespace MasonLab.DomainVerification.Tests;

/// <summary>Answers from a fixed table, and records the names asked for.</summary>
internal sealed class FakeTxtRecordLookup : ITxtRecordLookup
{
    public Dictionary<string, TxtRecords> Answers { get; } = new(StringComparer.Ordinal);

    public List<string> Asked { get; } = [];

    public Task<TxtRecords> LookupAsync(string name, CancellationToken cancellationToken = default)
    {
        Asked.Add(name);
        return Task.FromResult(Answers.TryGetValue(name, out var records) ? records : TxtRecords.Found([]));
    }
}

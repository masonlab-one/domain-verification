namespace MasonLab.DomainVerification;

/// <summary>The TXT records found at a name, or a failed lookup.</summary>
public sealed class TxtRecords
{
    private TxtRecords(bool succeeded, IReadOnlyList<string> values)
    {
        Succeeded = succeeded;
        Values = values;
    }

    /// <summary>A lookup that failed (timeout, server error): nothing is known about the name.</summary>
    public static TxtRecords Failed { get; } = new(false, []);

    /// <summary>False when the lookup failed; true when it answered, even with no records.</summary>
    public bool Succeeded { get; }

    /// <summary>Each record's text, its strings joined. Empty when the name has no TXT record or doesn't exist.</summary>
    public IReadOnlyList<string> Values { get; }

    /// <summary>A lookup that answered with these records (none for a name that doesn't exist).</summary>
    public static TxtRecords Found(IEnumerable<string> values)
    {
        ArgumentNullException.ThrowIfNull(values);
        return new(true, [.. values]);
    }
}

namespace MasonLab.DomainVerification;

/// <summary>How challenges are named and how long they last.</summary>
public sealed class DomainVerificationOptions
{
    /// <summary>The <see cref="RecordPrefix"/> value that puts the record on the domain itself.</summary>
    public const string DomainItself = "@";

    /// <summary>
    /// The label your records go under, such as <c>_example-challenge</c>: it starts with an underscore, so it can't
    /// clash with a host name, and names your product, so a customer can tell your records from others.
    /// Use <c>@</c> to put the record on the domain itself, among its other TXT records, as some older systems do.
    /// </summary>
    public string RecordPrefix { get; set; } = string.Empty;

    /// <summary>How long a new challenge can be verified. Seven days by default.</summary>
    public TimeSpan TokenLifetime { get; set; } = TimeSpan.FromDays(7);

    /// <summary>
    /// Whether the example and test names (<c>example.com</c>, <c>*.test</c>, <c>localhost</c> and the others in
    /// <see cref="DomainNames.IsReserved"/>) are accepted and count as verified without a DNS lookup. Off by default;
    /// turn it on in development and tests only.
    /// </summary>
    public bool AcceptReservedNames { get; set; }
}
